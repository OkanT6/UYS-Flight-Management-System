using FlightService.Application.DTOs.Common;
using FlightService.Application.DTOs.Flights;
using FlightService.Domain.Enums;

namespace FlightService.Application.Interfaces.Services;

/// <summary>
/// Uçuş servisi interface
/// Tüm uçuş operasyonlarını tanımlar
/// </summary>
public interface IFlightService
{
    #region Sorgulama (Query) Operasyonları

    /// <summary>
    /// ID ile uçuş getir
    /// </summary>
    Task<FlightDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Uçuş numarası ile getir
    /// </summary>
    Task<FlightDto?> GetByFlightNumberAsync(string airlineIataCode, string flightNumber, DateOnly flightDate);

    /// <summary>
    /// Belirli tarihteki uçuşları getir
    /// </summary>
    Task<IEnumerable<FlightListDto>> GetByDateAsync(DateOnly date);

    /// <summary>
    /// Filtrelenmiş ve sayfalanmış uçuş listesi
    /// </summary>
    Task<PagedResult<FlightListDto>> GetFilteredAsync(FlightFilterDto filter);

    /// <summary>
    /// Geciken uçuşları getir
    /// </summary>
    Task<IEnumerable<FlightListDto>> GetDelayedFlightsAsync();

    /// <summary>
    /// Havayoluna göre uçuşları getir
    /// </summary>
    Task<IEnumerable<FlightListDto>> GetByAirlineAsync(Guid airlineId, DateOnly? date = null);

    /// <summary>
    /// İstasyon kalkış uçuşlarını getir
    /// </summary>
    Task<IEnumerable<FlightListDto>> GetDeparturesAsync(Guid stationId, DateOnly date);

    /// <summary>
    /// İstasyon varış uçuşlarını getir
    /// </summary>
    Task<IEnumerable<FlightListDto>> GetArrivalsAsync(Guid stationId, DateOnly date);

    #endregion

    #region Komut (Command) Operasyonları

    /// <summary>
    /// Yeni uçuş oluştur
    /// </summary>
    Task<FlightDto> CreateAsync(CreateFlightDto dto, Guid? userId);

    /// <summary>
    /// Uçuş bilgilerini güncelle
    /// </summary>
    Task<FlightDto> UpdateAsync(Guid id, UpdateFlightDto dto, Guid? userId);

    /// <summary>
    /// Uçuş durumunu güncelle
    /// </summary>
    Task<FlightDto> UpdateStatusAsync(Guid id, UpdateFlightStatusDto dto, Guid? userId);

    /// <summary>
    /// Uçuşu iptal et
    /// </summary>
    Task<FlightDto> CancelAsync(Guid id, string? reason, Guid? userId);

    /// <summary>
    /// Uçuşu sil (soft delete)
    /// </summary>
    Task DeleteAsync(Guid id, Guid? userId);

    /// <summary>
    /// Toplu uçuş import (CSV/XLSX)
    /// </summary>
    Task<BulkImportResultDto> BulkImportAsync(IEnumerable<BulkImportFlightDto> flights, Guid? userId);

    /// <summary>
    /// Toplu durum güncelleme
    /// </summary>
    Task<int> BulkUpdateStatusAsync(IEnumerable<Guid> flightIds, FlightStatus newStatus, Guid? userId);

    #endregion

    #region Doğrulama

    /// <summary>
    /// Referans verilerini doğrula (Redis'ten)
    /// </summary>
    Task ValidateReferenceDataAsync(CreateFlightDto dto);

    #endregion
}
