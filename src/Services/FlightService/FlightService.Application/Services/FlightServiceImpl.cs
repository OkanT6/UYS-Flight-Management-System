using AutoMapper;
using FlightService.Application.DTOs.Common;
using FlightService.Application.DTOs.Flights;
using FlightService.Application.Exceptions;
using FlightService.Application.Interfaces.Caching;
using FlightService.Application.Interfaces.Services;
using FlightService.Domain.Entities;
using FlightService.Domain.Enums;
using FlightService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace FlightService.Application.Services;

/// <summary>
/// Uçuş servisi implementasyonu
/// Tüm uçuş iş mantığı burada
/// </summary>
public class FlightServiceImpl : IFlightService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReferenceCacheService _referenceCache;
    private readonly IFlightEventPublisher _eventPublisher;
    private readonly IMapper _mapper;
    private readonly ILogger<FlightServiceImpl> _logger;

    public FlightServiceImpl(
        IUnitOfWork unitOfWork,
        IReferenceCacheService referenceCache,
        IFlightEventPublisher eventPublisher,
        IMapper mapper,
        ILogger<FlightServiceImpl> logger)
    {
        _unitOfWork = unitOfWork;
        _referenceCache = referenceCache;
        _eventPublisher = eventPublisher;
        _mapper = mapper;
        _logger = logger;
    }

    #region Sorgulama Operasyonları

    public async Task<FlightDto?> GetByIdAsync(Guid id)
    {
        var flight = await _unitOfWork.Flights.GetByIdAsync(id);
        if (flight == null || flight.Status == EntityStatus.Passive)
            return null;

        var dto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(dto);
        return dto;
    }

    public async Task<FlightDto?> GetByFlightNumberAsync(string airlineIataCode, string flightNumber, DateOnly flightDate)
    {
        var flight = await _unitOfWork.Flights.GetByFlightNumberAsync(airlineIataCode, flightNumber, flightDate);
        if (flight == null || flight.Status == EntityStatus.Passive)
            return null;

        var dto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(dto);
        return dto;
    }

    public async Task<IEnumerable<FlightListDto>> GetByDateAsync(DateOnly date)
    {
        var flights = await _unitOfWork.Flights.GetByDateAsync(date);
        return _mapper.Map<IEnumerable<FlightListDto>>(flights);
    }

    public async Task<PagedResult<FlightListDto>> GetFilteredAsync(FlightFilterDto filter)
    {
        if (filter.PageSize > 100) filter.PageSize = 100;
        if (filter.PageSize < 1) filter.PageSize = 20;
        if (filter.PageNumber < 1) filter.PageNumber = 1;

        var (items, totalCount) = await _unitOfWork.Flights.GetPagedAsync(
            filter.PageNumber,
            filter.PageSize,
            filter.StartDate,
            filter.EndDate,
            filter.AirlineId,
            filter.OriginStationId,
            filter.DestinationStationId,
            filter.Status,
            filter.FlightTypeId,
            filter.SearchTerm);

        return new PagedResult<FlightListDto>
        {
            Items = _mapper.Map<IEnumerable<FlightListDto>>(items),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<IEnumerable<FlightListDto>> GetDelayedFlightsAsync()
    {
        var flights = await _unitOfWork.Flights.GetDelayedFlightsAsync();
        return _mapper.Map<IEnumerable<FlightListDto>>(flights);
    }

    public async Task<IEnumerable<FlightListDto>> GetByAirlineAsync(Guid airlineId, DateOnly? date = null)
    {
        var flights = await _unitOfWork.Flights.GetByAirlineAsync(airlineId, date);
        return _mapper.Map<IEnumerable<FlightListDto>>(flights);
    }

    public async Task<IEnumerable<FlightListDto>> GetDeparturesAsync(Guid stationId, DateOnly date)
    {
        var flights = await _unitOfWork.Flights.GetDeparturesByStationAsync(stationId, date);
        return _mapper.Map<IEnumerable<FlightListDto>>(flights);
    }

    public async Task<IEnumerable<FlightListDto>> GetArrivalsAsync(Guid stationId, DateOnly date)
    {
        var flights = await _unitOfWork.Flights.GetArrivalsByStationAsync(stationId, date);
        return _mapper.Map<IEnumerable<FlightListDto>>(flights);
    }

    #endregion

    #region Komut Operasyonları

    public async Task<FlightDto> CreateAsync(CreateFlightDto dto, Guid? userId)
    {
        await ValidateReferenceDataAsync(dto);

        var airline = await _referenceCache.GetAirlineByIdAsync(dto.AirlineId);
        var aircraftType = await _referenceCache.GetAircraftTypeByIdAsync(dto.AircraftTypeId);
        var originStation = await _referenceCache.GetStationByIdAsync(dto.OriginStationId);
        var destinationStation = await _referenceCache.GetStationByIdAsync(dto.DestinationStationId);
        var flightType = await _referenceCache.GetFlightTypeByIdAsync(dto.FlightTypeId);

        var existingFlight = await _unitOfWork.Flights.GetByFlightNumberAsync(
            airline!.IataCode, dto.FlightNumber, dto.FlightDate);

        if (existingFlight != null)
            throw new DuplicateException($"Bu uçuş zaten mevcut: {airline.IataCode}{dto.FlightNumber} - {dto.FlightDate}");

        var flight = _mapper.Map<Flight>(dto);
        flight.AirlineIataCode = airline.IataCode;
        flight.AircraftTypeCode = aircraftType!.TypeCode;
        flight.OriginIcaoCode = originStation!.IcaoCode;
        flight.DestinationIcaoCode = destinationStation!.IcaoCode;
        flight.FlightTypeCode = flightType!.Code;
        flight.CreatedBy = userId;

        await _unitOfWork.Flights.AddAsync(flight);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Uçuş oluşturuldu: {FlightCode} - {Date}", flight.FullFlightCode, flight.FlightDate);
        await _eventPublisher.PublishFlightCreatedAsync(flight);

        var resultDto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(resultDto);
        return resultDto;
    }

    public async Task<FlightDto> UpdateAsync(Guid id, UpdateFlightDto dto, Guid? userId)
    {
        var flight = await _unitOfWork.Flights.GetByIdAsync(id);
        if (flight == null || flight.Status == EntityStatus.Passive)
            throw new NotFoundException("Uçuş", id);

        if (dto.AircraftTypeId.HasValue)
        {
            var aircraftType = await _referenceCache.GetAircraftTypeByIdAsync(dto.AircraftTypeId.Value);
            if (aircraftType == null)
                throw new ReferenceDataException("Uçak Tipi", dto.AircraftTypeId.Value.ToString());
            flight.AircraftTypeId = dto.AircraftTypeId.Value;
            flight.AircraftTypeCode = aircraftType.TypeCode;
        }

        if (dto.FlightTypeId.HasValue)
        {
            var flightType = await _referenceCache.GetFlightTypeByIdAsync(dto.FlightTypeId.Value);
            if (flightType == null)
                throw new ReferenceDataException("Uçuş Tipi", dto.FlightTypeId.Value.ToString());
            flight.FlightTypeId = dto.FlightTypeId.Value;
            flight.FlightTypeCode = flightType.Code;
        }

        if (dto.ScheduledDepartureTime.HasValue) flight.ScheduledDepartureTime = dto.ScheduledDepartureTime.Value;
        if (dto.ScheduledArrivalTime.HasValue) flight.ScheduledArrivalTime = dto.ScheduledArrivalTime.Value;
        if (dto.EstimatedDepartureTime.HasValue) flight.EstimatedDepartureTime = dto.EstimatedDepartureTime;
        if (dto.EstimatedArrivalTime.HasValue) flight.EstimatedArrivalTime = dto.EstimatedArrivalTime;
        if (dto.Remarks != null) flight.Remarks = dto.Remarks;

        flight.UpdatedAt = DateTime.UtcNow;
        flight.UpdatedBy = userId;
        flight.Version++;

        _unitOfWork.Flights.Update(flight);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Uçuş güncellendi: {FlightCode}", flight.FullFlightCode);
        await _eventPublisher.PublishFlightUpdatedAsync(flight);

        var resultDto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(resultDto);
        return resultDto;
    }

    public async Task<FlightDto> UpdateStatusAsync(Guid id, UpdateFlightStatusDto dto, Guid? userId)
    {
        var flight = await _unitOfWork.Flights.GetByIdAsync(id);
        if (flight == null || flight.Status == EntityStatus.Passive)
            throw new NotFoundException("Uçuş", id);

        var previousStatus = flight.FlightStatus.ToString();
        ValidateStatusTransition(flight.FlightStatus, dto.NewStatus);

        flight.FlightStatus = dto.NewStatus;
        if (dto.ActualDepartureTime.HasValue) flight.ActualDepartureTime = dto.ActualDepartureTime;
        if (dto.ActualArrivalTime.HasValue) flight.ActualArrivalTime = dto.ActualArrivalTime;
        if (dto.Remarks != null) flight.Remarks = dto.Remarks;

        flight.UpdatedAt = DateTime.UtcNow;
        flight.UpdatedBy = userId;
        flight.Version++;

        _unitOfWork.Flights.Update(flight);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Uçuş durumu değişti: {FlightCode} {Old} -> {New}",
            flight.FullFlightCode, previousStatus, dto.NewStatus);
        await _eventPublisher.PublishFlightStatusChangedAsync(flight, previousStatus, dto.NewStatus.ToString());

        var resultDto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(resultDto);
        return resultDto;
    }

    public async Task<FlightDto> CancelAsync(Guid id, string? reason, Guid? userId)
    {
        var flight = await _unitOfWork.Flights.GetByIdAsync(id);
        if (flight == null || flight.Status == EntityStatus.Passive)
            throw new NotFoundException("Uçuş", id);

        if (flight.FlightStatus == FlightStatus.Completed || flight.FlightStatus == FlightStatus.Cancelled)
            throw new BusinessRuleException("Tamamlanmış veya iptal edilmiş uçuş tekrar iptal edilemez");

        flight.FlightStatus = FlightStatus.Cancelled;
        flight.Remarks = reason ?? flight.Remarks;
        flight.UpdatedAt = DateTime.UtcNow;
        flight.UpdatedBy = userId;
        flight.Version++;

        _unitOfWork.Flights.Update(flight);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Uçuş iptal edildi: {FlightCode} - Neden: {Reason}", flight.FullFlightCode, reason);
        await _eventPublisher.PublishFlightCancelledAsync(flight, reason);

        var resultDto = _mapper.Map<FlightDto>(flight);
        await EnrichFlightDtoAsync(resultDto);
        return resultDto;
    }

    public async Task DeleteAsync(Guid id, Guid? userId)
    {
        var flight = await _unitOfWork.Flights.GetByIdAsync(id);
        if (flight == null)
            throw new NotFoundException("Uçuş", id);

        flight.Status = EntityStatus.Passive;
        flight.UpdatedAt = DateTime.UtcNow;
        flight.UpdatedBy = userId;

        _unitOfWork.Flights.Update(flight);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Uçuş silindi: {FlightCode}", flight.FullFlightCode);
        await _eventPublisher.PublishFlightDeletedAsync(id);
    }

    public async Task<BulkImportResultDto> BulkImportAsync(IEnumerable<BulkImportFlightDto> flights, Guid? userId)
    {
        var result = new BulkImportResultDto();
        var flightList = flights.ToList();
        result.TotalRows = flightList.Count;

        var validFlights = new List<Flight>();

        foreach (var importDto in flightList)
        {
            try
            {
                var airline = await _referenceCache.GetAirlineByIataCodeAsync(importDto.AirlineIataCode);
                if (airline == null)
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "AirlineIataCode", Error = "Havayolu bulunamadı", Value = importDto.AirlineIataCode });
                    continue;
                }

                var aircraftType = await _referenceCache.GetAircraftTypeByCodeAsync(importDto.AircraftTypeCode);
                if (aircraftType == null)
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "AircraftTypeCode", Error = "Uçak tipi bulunamadı", Value = importDto.AircraftTypeCode });
                    continue;
                }

                var originStation = await _referenceCache.GetStationByIcaoCodeAsync(importDto.OriginIcaoCode);
                if (originStation == null)
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "OriginIcaoCode", Error = "Kalkış istasyonu bulunamadı", Value = importDto.OriginIcaoCode });
                    continue;
                }

                var destinationStation = await _referenceCache.GetStationByIcaoCodeAsync(importDto.DestinationIcaoCode);
                if (destinationStation == null)
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "DestinationIcaoCode", Error = "Varış istasyonu bulunamadı", Value = importDto.DestinationIcaoCode });
                    continue;
                }

                var flightType = await _referenceCache.GetFlightTypeByCodeAsync(importDto.FlightTypeCode);
                if (flightType == null)
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "FlightTypeCode", Error = "Uçuş tipi bulunamadı", Value = importDto.FlightTypeCode });
                    continue;
                }

                if (!DateOnly.TryParse(importDto.FlightDate, out var flightDate))
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "FlightDate", Error = "Geçersiz tarih (yyyy-MM-dd)", Value = importDto.FlightDate });
                    continue;
                }

                if (!TimeOnly.TryParse(importDto.ScheduledDepartureTime, out var std))
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "STD", Error = "Geçersiz saat (HH:mm)", Value = importDto.ScheduledDepartureTime });
                    continue;
                }

                if (!TimeOnly.TryParse(importDto.ScheduledArrivalTime, out var sta))
                {
                    result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "STA", Error = "Geçersiz saat (HH:mm)", Value = importDto.ScheduledArrivalTime });
                    continue;
                }

                var flight = new Flight
                {
                    FlightNumber = importDto.FlightNumber,
                    AirlineId = airline.Id,
                    AirlineIataCode = airline.IataCode,
                    AircraftTypeId = aircraftType.Id,
                    AircraftTypeCode = aircraftType.TypeCode,
                    OriginStationId = originStation.Id,
                    OriginIcaoCode = originStation.IcaoCode,
                    DestinationStationId = destinationStation.Id,
                    DestinationIcaoCode = destinationStation.IcaoCode,
                    FlightDate = flightDate,
                    ScheduledDepartureTime = std,
                    ScheduledArrivalTime = sta,
                    FlightTypeId = flightType.Id,
                    FlightTypeCode = flightType.Code,
                    Remarks = importDto.Remarks,
                    CreatedBy = userId
                };

                validFlights.Add(flight);
            }
            catch (Exception ex)
            {
                // HATAYI LOGLA Kİ GÖREBİLELİM!
                _logger.LogError(ex, "Row {RowNumber} hazırlanırken hata: {Message}", importDto.RowNumber, ex.Message);
                result.Errors.Add(new BulkImportErrorDto { RowNumber = importDto.RowNumber, Field = "General", Error = ex.Message });
            }
        }

        if (validFlights.Any())
        {
            try
            {
                await _unitOfWork.Flights.AddRangeAsync(validFlights);
                await _unitOfWork.SaveChangesAsync();

                result.SuccessCount = validFlights.Count;

                foreach (var flight in validFlights)
                    await _eventPublisher.PublishFlightCreatedAsync(flight);
            }
            catch (Exception ex)
            {
                // VERİTABANINA YAZARKEN PATLARSA BURAYA DÜŞECEK VE BİZE SÖYLEYECEK
                _logger.LogError(ex, "Veritabanına toplu kayıt sırasında büyük bir hata oluştu!");
                result.Errors.Add(new BulkImportErrorDto { RowNumber = -1, Field = "Database", Error = $"Toplu kayıt hatası: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        result.FailedCount = result.TotalRows - result.SuccessCount;
        _logger.LogInformation("Toplu import: {Success}/{Total} başarılı", result.SuccessCount, result.TotalRows);

        return result;
    }
    public async Task<int> BulkUpdateStatusAsync(IEnumerable<Guid> flightIds, FlightStatus newStatus, Guid? userId)
    {
        var count = await _unitOfWork.Flights.BulkUpdateStatusAsync(flightIds, newStatus, userId);
        _logger.LogInformation("Toplu durum güncelleme: {Count} uçuş {Status} durumuna güncellendi", count, newStatus);
        return count;
    }

    #endregion

    #region Doğrulama

    public async Task ValidateReferenceDataAsync(CreateFlightDto dto)
    {
        var errors = new List<string>();

        var airline = await _referenceCache.GetAirlineByIdAsync(dto.AirlineId);
        if (airline == null || !airline.IsActive)
            errors.Add($"Havayolu bulunamadı veya aktif değil: {dto.AirlineId}");

        var aircraftType = await _referenceCache.GetAircraftTypeByIdAsync(dto.AircraftTypeId);
        if (aircraftType == null || !aircraftType.IsActive)
            errors.Add($"Uçak tipi bulunamadı veya aktif değil: {dto.AircraftTypeId}");

        var originStation = await _referenceCache.GetStationByIdAsync(dto.OriginStationId);
        if (originStation == null || !originStation.IsActive)
            errors.Add($"Kalkış istasyonu bulunamadı veya aktif değil: {dto.OriginStationId}");

        var destinationStation = await _referenceCache.GetStationByIdAsync(dto.DestinationStationId);
        if (destinationStation == null || !destinationStation.IsActive)
            errors.Add($"Varış istasyonu bulunamadı veya aktif değil: {dto.DestinationStationId}");

        var flightType = await _referenceCache.GetFlightTypeByIdAsync(dto.FlightTypeId);
        if (flightType == null || !flightType.IsActive)
            errors.Add($"Uçuş tipi bulunamadı veya aktif değil: {dto.FlightTypeId}");

        if (errors.Any())
            throw new ReferenceDataException("Referans Verileri", string.Join(", ", errors));
    }

    #endregion

    #region Private Methods

    private void ValidateStatusTransition(FlightStatus currentStatus, FlightStatus newStatus)
    {
        var validTransitions = new Dictionary<FlightStatus, FlightStatus[]>
        {
            { FlightStatus.Scheduled, new[] { FlightStatus.Confirmed, FlightStatus.Delayed, FlightStatus.Cancelled } },
            { FlightStatus.Confirmed, new[] { FlightStatus.Delayed, FlightStatus.Departed, FlightStatus.Cancelled } },
            { FlightStatus.Delayed, new[] { FlightStatus.Departed, FlightStatus.Cancelled } },
            { FlightStatus.Departed, new[] { FlightStatus.InFlight, FlightStatus.Landed } },
            { FlightStatus.InFlight, new[] { FlightStatus.Landed } },
            { FlightStatus.Landed, new[] { FlightStatus.Completed } },
            { FlightStatus.Completed, Array.Empty<FlightStatus>() },
            { FlightStatus.Cancelled, Array.Empty<FlightStatus>() }
        };

        if (!validTransitions.TryGetValue(currentStatus, out var allowed) || !allowed.Contains(newStatus))
            throw new BusinessRuleException($"Geçersiz durum geçişi: {currentStatus} → {newStatus}");
    }

    private async Task EnrichFlightDtoAsync(FlightDto dto)
    {
        var airline = await _referenceCache.GetAirlineByIdAsync(dto.AirlineId);
        if (airline != null) dto.AirlineName = airline.Name;

        var aircraftType = await _referenceCache.GetAircraftTypeByIdAsync(dto.AircraftTypeId);
        if (aircraftType != null) dto.AircraftModel = aircraftType.Model;

        var originStation = await _referenceCache.GetStationByIdAsync(dto.OriginStationId);
        if (originStation != null)
        {
            dto.OriginIataCode = originStation.IataCode;
            dto.OriginName = originStation.Name;
        }

        var destinationStation = await _referenceCache.GetStationByIdAsync(dto.DestinationStationId);
        if (destinationStation != null)
        {
            dto.DestinationIataCode = destinationStation.IataCode;
            dto.DestinationName = destinationStation.Name;
        }

        var flightType = await _referenceCache.GetFlightTypeByIdAsync(dto.FlightTypeId);
        if (flightType != null) dto.FlightTypeName = flightType.Name;
    }

    #endregion
}
