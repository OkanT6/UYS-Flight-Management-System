using System.Text.Json;
using FlightService.Application.Interfaces.Services;
using FlightService.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Confluent.Kafka;

namespace FlightService.Infrastructure.Kafka;

public class FlightEventPublisher : IFlightEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topicName;
    private readonly ILogger<FlightEventPublisher> _logger;

    public FlightEventPublisher(IConfiguration configuration, ILogger<FlightEventPublisher> logger)
    {
        _logger = logger;
        _topicName = configuration["Kafka:FlightEventsTopic"] ?? "flight.events";

        var config = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            Acks = Acks.All,
            EnableIdempotence = true
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishFlightCreatedAsync(Flight flight)
    {
        await PublishAsync(flight.Id.ToString(), "FLIGHT_CREATED", CreatePayload(flight));
        _logger.LogInformation("FLIGHT_CREATED: {FlightCode}", flight.FullFlightCode);
    }

    public async Task PublishFlightUpdatedAsync(Flight flight, string? changeDescription = null)
    {
        var payload = CreatePayload(flight);
        payload["changeDescription"] = changeDescription;
        await PublishAsync(flight.Id.ToString(), "FLIGHT_UPDATED", payload);
        _logger.LogInformation("FLIGHT_UPDATED: {FlightCode}", flight.FullFlightCode);
    }

    public async Task PublishFlightStatusChangedAsync(Flight flight, string previousStatus, string newStatus)
    {
        var payload = CreatePayload(flight);
        payload["previousStatus"] = previousStatus;
        await PublishAsync(flight.Id.ToString(), "FLIGHT_STATUS_CHANGED", payload);
        _logger.LogInformation("FLIGHT_STATUS_CHANGED: {FlightCode} {Old}->{New}", flight.FullFlightCode, previousStatus, newStatus);
    }

    public async Task PublishFlightCancelledAsync(Flight flight, string? reason = null)
    {
        var payload = CreatePayload(flight);
        payload["cancellationReason"] = reason;
        await PublishAsync(flight.Id.ToString(), "FLIGHT_CANCELLED", payload);
        _logger.LogInformation("FLIGHT_CANCELLED: {FlightCode}", flight.FullFlightCode);
    }

    public async Task PublishFlightDeletedAsync(Guid flightId)
    {
        await PublishAsync(flightId.ToString(), "FLIGHT_DELETED", new Dictionary<string, object?> { ["flightId"] = flightId });
        _logger.LogInformation("FLIGHT_DELETED: {FlightId}", flightId);
    }

    private Dictionary<string, object?> CreatePayload(Flight flight) => new()
    {
        ["flightId"] = flight.Id,
        ["flightNumber"] = flight.FullFlightCode,
        ["airlineId"] = flight.AirlineId,
        ["airlineIataCode"] = flight.AirlineIataCode,
        ["aircraftTypeId"] = flight.AircraftTypeId,
        ["aircraftTypeCode"] = flight.AircraftTypeCode,
        ["originStationId"] = flight.OriginStationId,
        ["originIcaoCode"] = flight.OriginIcaoCode,
        ["destinationStationId"] = flight.DestinationStationId,
        ["destinationIcaoCode"] = flight.DestinationIcaoCode,
        ["flightDate"] = flight.FlightDate.ToString("yyyy-MM-dd"),
        ["scheduledDepartureTime"] = flight.ScheduledDepartureTime.ToString("HH:mm"),
        ["scheduledArrivalTime"] = flight.ScheduledArrivalTime.ToString("HH:mm"),
        ["flightStatus"] = flight.FlightStatus.ToString(),
        ["flightTypeId"] = flight.FlightTypeId,
        ["flightTypeCode"] = flight.FlightTypeCode,
        ["actualDepartureTime"] = flight.ActualDepartureTime?.ToString("o"),
        ["actualArrivalTime"] = flight.ActualArrivalTime?.ToString("o"),
        ["version"] = flight.Version
    };

    private async Task PublishAsync(string key, string eventType, Dictionary<string, object?> payload)
    {
        try
        {
            var eventData = new
            {
                eventId = Guid.NewGuid(),
                eventType,
                payload,
                createdAt = DateTime.UtcNow,
                producer = "FlightService"
            };

            var message = new Message<string, string>
            {
                Key = key,
                Value = JsonSerializer.Serialize(eventData, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })
            };

            await _producer.ProduceAsync(_topicName, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish {EventType}", eventType);
        }
    }

    public void Dispose() => _producer?.Dispose();
}
