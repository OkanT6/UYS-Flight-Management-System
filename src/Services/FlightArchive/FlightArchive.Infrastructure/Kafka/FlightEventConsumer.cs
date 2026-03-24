using System.Text.Json;
using Confluent.Kafka;
using FlightArchive.Domain.Entities;
using FlightArchive.Domain.Enums;
using FlightArchive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FlightArchive.Infrastructure.Kafka;

/// <summary>
/// Kafka'dan flight.events topic'ini dinleyen BackgroundService
/// </summary>
public class FlightEventConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<FlightEventConsumer> _logger;
    private readonly IConsumer<string, string> _consumer;
    private readonly string _topicName;

    public FlightEventConsumer(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<FlightEventConsumer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _topicName = configuration["Kafka:Topic"] ?? "flight.events";

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = configuration["Kafka:GroupId"] ?? "flight-archive-consumer",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnablePartitionEof = true
        };

        _consumer = new ConsumerBuilder<string, string>(consumerConfig)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka error: {Error}", e.Reason))
            .SetPartitionsAssignedHandler((c, partitions) =>
            {
                _logger.LogInformation("Partitions assigned: {Partitions}", string.Join(", ", partitions));
            })
            .Build();

        _logger.LogInformation("FlightEventConsumer initialized. Topic: {Topic}", _topicName);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("FlightEventConsumer starting...");

        // Kafka bağlantısını bekle
        await Task.Delay(5000, stoppingToken);

        try
        {
            _consumer.Subscribe(_topicName);
            _logger.LogInformation("Subscribed to topic: {Topic}", _topicName);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(TimeSpan.FromSeconds(5));

                    if (consumeResult == null)
                        continue;

                    if (consumeResult.IsPartitionEOF)
                    {
                        _logger.LogDebug("Reached end of partition {Partition}", consumeResult.Partition);
                        continue;
                    }

                    _logger.LogDebug("Received message: Key={Key}, Partition={Partition}, Offset={Offset}",
                        consumeResult.Message.Key, consumeResult.Partition, consumeResult.Offset);

                    await ProcessMessageAsync(consumeResult, stoppingToken);

                    _consumer.Commit(consumeResult);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Consume error");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("FlightEventConsumer stopping...");
        }
        finally
        {
            _consumer.Close();
        }
    }

    private async Task ProcessMessageAsync(ConsumeResult<string, string> consumeResult, CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ArchiveDbContext>();

            var messageJson = consumeResult.Message.Value;
            var eventData = JsonSerializer.Deserialize<FlightEventMessage>(messageJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (eventData?.Payload == null)
            {
                _logger.LogWarning("Invalid message format: {Message}", messageJson);
                return;
            }

            var archivedEvent = MapToArchivedEvent(eventData, consumeResult, messageJson);

            await dbContext.ArchivedFlightEvents.AddAsync(archivedEvent, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Archived event: {EventType} - {FlightCode} (ID: {Id})",
                archivedEvent.EventType, archivedEvent.FlightCode, archivedEvent.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message: {Message}", consumeResult.Message.Value);
        }
    }

    private ArchivedFlightEvent MapToArchivedEvent(FlightEventMessage eventData, ConsumeResult<string, string> consumeResult, string payloadJson)
    {
        var payload = eventData.Payload;

        return new ArchivedFlightEvent
        {
            Id = Guid.NewGuid(),
            FlightId = payload.FlightId,
            EventId = eventData.EventId,
            EventType = ParseEventType(eventData.EventType),
            FlightCode = payload.FlightNumber ?? "",
            AirlineIataCode = payload.AirlineIataCode ?? "",
            FlightNumber = ExtractFlightNumber(payload.FlightNumber),
            AircraftTypeCode = payload.AircraftTypeCode,
            OriginIcaoCode = payload.OriginIcaoCode ?? "",
            DestinationIcaoCode = payload.DestinationIcaoCode ?? "",
            FlightDate = ParseDate(payload.FlightDate),
            ScheduledDepartureTime = ParseTime(payload.ScheduledDepartureTime),
            ScheduledArrivalTime = ParseTime(payload.ScheduledArrivalTime),
            ActualDepartureTime = ParseDateTime(payload.ActualDepartureTime),
            ActualArrivalTime = ParseDateTime(payload.ActualArrivalTime),
            FlightStatus = payload.FlightStatus ?? "Unknown",
            PreviousStatus = payload.PreviousStatus,
            ChangeDescription = payload.ChangeDescription,
            CancellationReason = payload.CancellationReason,
            FlightTypeCode = payload.FlightTypeCode,
            Version = payload.Version,
            EventTime = eventData.CreatedAt,
            ArchivedAt = DateTime.UtcNow,
            PayloadJson = payloadJson,
            KafkaPartition = consumeResult.Partition.Value,
            KafkaOffset = consumeResult.Offset.Value
        };
    }

    private static FlightEventType ParseEventType(string eventType)
    {
        return eventType?.ToUpperInvariant() switch
        {
            "FLIGHT_CREATED" => FlightEventType.Created,
            "FLIGHT_UPDATED" => FlightEventType.Updated,
            "FLIGHT_STATUS_CHANGED" => FlightEventType.StatusChanged,
            "FLIGHT_CANCELLED" => FlightEventType.Cancelled,
            "FLIGHT_DELETED" => FlightEventType.Deleted,
            _ => FlightEventType.Updated
        };
    }

    private static string ExtractFlightNumber(string? flightCode)
    {
        if (string.IsNullOrEmpty(flightCode)) return "";
        // TK1234 -> 1234
        return flightCode.Length > 2 ? flightCode[2..] : flightCode;
    }

    private static DateOnly ParseDate(string? dateStr)
    {
        if (string.IsNullOrEmpty(dateStr)) return DateOnly.FromDateTime(DateTime.UtcNow);
        return DateOnly.TryParse(dateStr, out var date) ? date : DateOnly.FromDateTime(DateTime.UtcNow);
    }

    private static TimeOnly ParseTime(string? timeStr)
    {
        if (string.IsNullOrEmpty(timeStr)) return TimeOnly.MinValue;
        return TimeOnly.TryParse(timeStr, out var time) ? time : TimeOnly.MinValue;
    }

    private static DateTime? ParseDateTime(string? dateTimeStr)
    {
        if (string.IsNullOrEmpty(dateTimeStr)) return null;
        return DateTime.TryParse(dateTimeStr, out var dt) ? dt : null;
    }

    public override void Dispose()
    {
        _consumer?.Dispose();
        base.Dispose();
    }
}

#region Kafka Message DTOs

/// <summary>
/// Kafka'dan gelen event message yapısı
/// </summary>
public class FlightEventMessage
{
    public Guid EventId { get; set; }
    public string EventType { get; set; } = null!;
    public FlightEventPayload Payload { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string Producer { get; set; } = null!;
}

/// <summary>
/// Event payload
/// </summary>
public class FlightEventPayload
{
    public Guid FlightId { get; set; }
    public string? FlightNumber { get; set; }
    public Guid? AirlineId { get; set; }
    public string? AirlineIataCode { get; set; }
    public Guid? AircraftTypeId { get; set; }
    public string? AircraftTypeCode { get; set; }
    public Guid? OriginStationId { get; set; }
    public string? OriginIcaoCode { get; set; }
    public Guid? DestinationStationId { get; set; }
    public string? DestinationIcaoCode { get; set; }
    public string? FlightDate { get; set; }
    public string? ScheduledDepartureTime { get; set; }
    public string? ScheduledArrivalTime { get; set; }
    public string? ActualDepartureTime { get; set; }
    public string? ActualArrivalTime { get; set; }
    public string? FlightStatus { get; set; }
    public string? PreviousStatus { get; set; }
    public string? ChangeDescription { get; set; }
    public string? CancellationReason { get; set; }
    public Guid? FlightTypeId { get; set; }
    public string? FlightTypeCode { get; set; }
    public int Version { get; set; }
}

#endregion
