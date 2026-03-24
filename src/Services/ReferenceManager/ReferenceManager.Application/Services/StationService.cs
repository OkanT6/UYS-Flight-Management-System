using AutoMapper;
using Microsoft.Extensions.Logging;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Stations;
using ReferenceManager.Application.Exceptions;
using ReferenceManager.Application.Interfaces.Caching;
using ReferenceManager.Application.Interfaces.Services;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Services
{
    /// <summary>
    /// İstasyon service implementasyonu
    /// </summary>
    public class StationService : IStationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<StationService> _logger;

        public StationService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ILogger<StationService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region Query Operations

        public async Task<StationDto?> GetByIdAsync(Guid id)
        {
            var station = await _unitOfWork.Stations.GetByIdAsync(id);
            return station == null ? null : _mapper.Map<StationDto>(station);
        }

        public async Task<StationDto?> GetByIcaoCodeAsync(string icaoCode)
        {
            var normalizedCode = icaoCode.ToUpperInvariant();

            // 1. Önce cache'e bak
            var cached = await _cacheService.GetStationAsync(normalizedCode);
            if (cached != null)
            {
                _logger.LogDebug("Station {IcaoCode} cache'den alındı", normalizedCode);
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var station = await _unitOfWork.Stations.GetByIcaoCodeAsync(normalizedCode);
            if (station == null) return null;

            // 3. Cache'e yaz
            var dto = _mapper.Map<StationDto>(station);
            await _cacheService.SetStationAsync(dto);
            _logger.LogDebug("Station {IcaoCode} veritabanından alındı ve cache'e yazıldı", normalizedCode);

            return dto;
        }

        public async Task<StationDto?> GetByIataCodeAsync(string iataCode)
        {
            var station = await _unitOfWork.Stations.GetByIataCodeAsync(iataCode.ToUpperInvariant());
            return station == null ? null : _mapper.Map<StationDto>(station);
        }

        public async Task<IEnumerable<StationListDto>> GetAllActiveAsync()
        {
            // 1. Önce cache'e bak
            var cached = await _cacheService.GetStationListAsync();
            if (cached != null)
            {
                _logger.LogDebug("Station listesi cache'den alındı");
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var stations = await _unitOfWork.Stations.GetActiveAsync();
            var dtos = _mapper.Map<IEnumerable<StationListDto>>(stations);

            // 3. Cache'e yaz
            await _cacheService.SetStationListAsync(dtos);
            _logger.LogDebug("Station listesi veritabanından alındı ve cache'e yazıldı");

            return dtos;
        }

        public async Task<IEnumerable<StationListDto>> GetByCountryAsync(string country)
        {
            var stations = await _unitOfWork.Stations.GetByCountryAsync(country);
            return _mapper.Map<IEnumerable<StationListDto>>(stations);
        }

        public async Task<PagedResultDto<StationDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? country = null)
        {
            var (items, totalCount) = await _unitOfWork.Stations.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate: x =>
                    (string.IsNullOrEmpty(searchTerm) ||
                        x.Name.Contains(searchTerm) ||
                        x.IataCode.Contains(searchTerm) ||
                        x.IcaoCode.Contains(searchTerm) ||
                        (x.City != null && x.City.Contains(searchTerm))) &&
                    (string.IsNullOrEmpty(country) || x.Country == country),
                orderBy: x => x.Name,
                ascending: true);

            return new PagedResultDto<StationDto>(
                _mapper.Map<IEnumerable<StationDto>>(items),
                totalCount,
                pageNumber,
                pageSize);
        }

        public async Task<IEnumerable<StationListDto>> SearchAsync(string searchTerm)
        {
            var stations = await _unitOfWork.Stations.SearchByNameAsync(searchTerm);
            return _mapper.Map<IEnumerable<StationListDto>>(stations);
        }

        #endregion

        #region Command Operations

        public async Task<StationDto> CreateAsync(CreateStationDto dto, Guid? userId = null)
        {
            // 1. Duplicate kontrolü
            if (await _unitOfWork.Stations.IataCodeExistsAsync(dto.IataCode))
            {
                throw new DuplicateException("Station", "IataCode", dto.IataCode);
            }

            if (await _unitOfWork.Stations.IcaoCodeExistsAsync(dto.IcaoCode))
            {
                throw new DuplicateException("Station", "IcaoCode", dto.IcaoCode);
            }

            // 2. Entity oluştur
            var station = _mapper.Map<Station>(dto);
            station.CreatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.Stations.AddAsync(station);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Station oluşturuldu: {IcaoCode} - {Name}", station.IcaoCode, station.Name);

            // 4. Cache güncelle (best effort)
            try
            {
                var stationDto = _mapper.Map<StationDto>(station);
                await _cacheService.SetStationAsync(stationDto);
                await _cacheService.InvalidateAllStationsAsync();
                _logger.LogDebug("Station cache güncellendi: {IcaoCode}", station.IcaoCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Station cache güncellenemedi: {IcaoCode}", station.IcaoCode);
            }

            return _mapper.Map<StationDto>(station);
        }

        public async Task<StationDto> UpdateAsync(Guid id, UpdateStationDto dto, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var station = await _unitOfWork.Stations.GetByIdAsync(id);
            if (station == null)
            {
                throw new NotFoundException("Station", id);
            }

            // 2. Güncelle
            if (!string.IsNullOrEmpty(dto.Name))
                station.Name = dto.Name;

            if (dto.City != null)
                station.City = dto.City;

            if (!string.IsNullOrEmpty(dto.Country))
                station.Country = dto.Country;

            if (dto.CountryCode != null)
                station.CountryCode = dto.CountryCode.ToUpperInvariant();

            if (dto.Timezone != null)
                station.Timezone = dto.Timezone;

            if (dto.Latitude.HasValue)
                station.Latitude = dto.Latitude;

            if (dto.Longitude.HasValue)
                station.Longitude = dto.Longitude;

            if (dto.IsActive.HasValue)
                station.Status = dto.IsActive.Value ? EntityStatus.Active : EntityStatus.Passive;

            station.UpdatedAt = DateTime.UtcNow;
            station.UpdatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.Stations.UpdateAsync(station);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Station güncellendi: {IcaoCode}", station.IcaoCode);

            // 4. Cache güncelle (best effort)
            try
            {
                var stationDto = _mapper.Map<StationDto>(station);
                await _cacheService.SetStationAsync(stationDto);
                await _cacheService.InvalidateAllStationsAsync();
                _logger.LogDebug("Station cache güncellendi: {IcaoCode}", station.IcaoCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Station cache güncellenemedi: {IcaoCode}", station.IcaoCode);
            }

            return _mapper.Map<StationDto>(station);
        }

        public async Task DeleteAsync(Guid id, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var station = await _unitOfWork.Stations.GetByIdAsync(id);
            if (station == null)
            {
                throw new NotFoundException("Station", id);
            }

            var icaoCode = station.IcaoCode;

            // 2. Soft delete
            await _unitOfWork.Stations.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Station silindi (soft): {IcaoCode}", icaoCode);

            // 3. Cache temizle (best effort)
            try
            {
                await _cacheService.InvalidateStationAsync(icaoCode);
                await _cacheService.InvalidateAllStationsAsync();
                _logger.LogDebug("Station cache temizlendi: {IcaoCode}", icaoCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Station cache temizlenemedi: {IcaoCode}", icaoCode);
            }
        }

        #endregion

        #region Cache Operations

        public async Task RefreshCacheAsync()
        {
            _logger.LogInformation("Station cache yenileniyor...");

            await _cacheService.InvalidateAllStationsAsync();

            var stations = await _unitOfWork.Stations.GetActiveAsync();
            var listDtos = _mapper.Map<IEnumerable<StationListDto>>(stations);
            await _cacheService.SetStationListAsync(listDtos);

            foreach (var station in stations)
            {
                var dto = _mapper.Map<StationDto>(station);
                await _cacheService.SetStationAsync(dto);
            }

            _logger.LogInformation("Station cache yenilendi. {Count} istasyon cache'e yazıldı", stations.Count());
        }

        #endregion
    }

}
