using AutoMapper;
using Microsoft.Extensions.Logging;
using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.Common;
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
    /// Havayolu service implementasyonu
    /// </summary>
    public class AirlineService : IAirlineService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AirlineService> _logger;

        public AirlineService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ILogger<AirlineService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region Query Operations

        public async Task<AirlineDto?> GetByIdAsync(Guid id)
        {
            var airline = await _unitOfWork.Airlines.GetByIdAsync(id);
            return airline == null ? null : _mapper.Map<AirlineDto>(airline);
        }

        public async Task<AirlineDto?> GetByIataCodeAsync(string iataCode)
        {
            var normalizedCode = iataCode.ToUpperInvariant();

            // 1. Önce cache'e bak
            var cached = await _cacheService.GetAirlineAsync(normalizedCode);
            if (cached != null)
            {
                _logger.LogDebug("Airline {IataCode} cache'den alındı", normalizedCode);
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var airline = await _unitOfWork.Airlines.GetByIataCodeAsync(normalizedCode);
            if (airline == null) return null;

            // 3. Cache'e yaz
            var dto = _mapper.Map<AirlineDto>(airline);
            await _cacheService.SetAirlineAsync(dto);
            _logger.LogDebug("Airline {IataCode} veritabanından alındı ve cache'e yazıldı", normalizedCode);

            return dto;
        }

        public async Task<AirlineDto?> GetByIcaoCodeAsync(string icaoCode)
        {
            var airline = await _unitOfWork.Airlines.GetByIcaoCodeAsync(icaoCode.ToUpperInvariant());
            return airline == null ? null : _mapper.Map<AirlineDto>(airline);
        }

        public async Task<IEnumerable<AirlineListDto>> GetAllActiveAsync()
        {
            // 1. Önce cache'e bak
            var cached = await _cacheService.GetAirlineListAsync();
            if (cached != null)
            {
                _logger.LogDebug("Airline listesi cache'den alındı");
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var airlines = await _unitOfWork.Airlines.GetActiveAsync();
            var dtos = _mapper.Map<IEnumerable<AirlineListDto>>(airlines);

            // 3. Cache'e yaz
            await _cacheService.SetAirlineListAsync(dtos);
            _logger.LogDebug("Airline listesi veritabanından alındı ve cache'e yazıldı");

            return dtos;
        }

        public async Task<PagedResultDto<AirlineDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null)
        {
            var (items, totalCount) = await _unitOfWork.Airlines.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate: string.IsNullOrEmpty(searchTerm)
                    ? null
                    : x => x.Name.Contains(searchTerm) || x.IataCode.Contains(searchTerm) || x.IcaoCode.Contains(searchTerm),
                orderBy: x => x.Name,
                ascending: true);

            return new PagedResultDto<AirlineDto>(
                _mapper.Map<IEnumerable<AirlineDto>>(items),
                totalCount,
                pageNumber,
                pageSize);
        }

        public async Task<IEnumerable<AirlineListDto>> SearchAsync(string searchTerm)
        {
            var airlines = await _unitOfWork.Airlines.SearchByNameAsync(searchTerm);
            return _mapper.Map<IEnumerable<AirlineListDto>>(airlines);
        }

        #endregion

        #region Command Operations

        public async Task<AirlineDto> CreateAsync(CreateAirlineDto dto, Guid? userId = null)
        {
            // 1. Duplicate kontrolü
            if (await _unitOfWork.Airlines.IataCodeExistsAsync(dto.IataCode))
            {
                throw new DuplicateException("Airline", "IataCode", dto.IataCode);
            }

            if (await _unitOfWork.Airlines.IcaoCodeExistsAsync(dto.IcaoCode))
            {
                throw new DuplicateException("Airline", "IcaoCode", dto.IcaoCode);
            }

            // 2. Entity oluştur
            var airline = _mapper.Map<Airline>(dto);
            airline.CreatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.Airlines.AddAsync(airline);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Airline oluşturuldu: {IataCode} - {Name}", airline.IataCode, airline.Name);

            // 4. Cache güncelle (best effort - hata olursa devam et)
            try
            {
                var airlineDto = _mapper.Map<AirlineDto>(airline);
                await _cacheService.SetAirlineAsync(airlineDto);
                await _cacheService.InvalidateAllAirlinesAsync(); // Liste cache'ini temizle
                _logger.LogDebug("Airline cache güncellendi: {IataCode}", airline.IataCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Airline cache güncellenemedi: {IataCode}", airline.IataCode);
                // Cache hatası işlemi durdurmamalı
            }

            return _mapper.Map<AirlineDto>(airline);
        }

        public async Task<AirlineDto> UpdateAsync(Guid id, UpdateAirlineDto dto, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var airline = await _unitOfWork.Airlines.GetByIdAsync(id);
            if (airline == null)
            {
                throw new NotFoundException("Airline", id);
            }

            // 2. Güncelle
            if (!string.IsNullOrEmpty(dto.Name))
                airline.Name = dto.Name;

            if (dto.Country != null)
                airline.Country = dto.Country;

            if (dto.LogoUrl != null)
                airline.LogoUrl = dto.LogoUrl;

            if (dto.IsActive.HasValue)
                airline.Status = dto.IsActive.Value ? EntityStatus.Active : EntityStatus.Passive;

            airline.UpdatedAt = DateTime.UtcNow;
            airline.UpdatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.Airlines.UpdateAsync(airline);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Airline güncellendi: {IataCode}", airline.IataCode);

            // 4. Cache güncelle (best effort)
            try
            {
                var airlineDto = _mapper.Map<AirlineDto>(airline);
                await _cacheService.SetAirlineAsync(airlineDto);
                await _cacheService.InvalidateAllAirlinesAsync();
                _logger.LogDebug("Airline cache güncellendi: {IataCode}", airline.IataCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Airline cache güncellenemedi: {IataCode}", airline.IataCode);
            }

            return _mapper.Map<AirlineDto>(airline);
        }

        public async Task DeleteAsync(Guid id, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var airline = await _unitOfWork.Airlines.GetByIdAsync(id);
            if (airline == null)
            {
                throw new NotFoundException("Airline", id);
            }

            var iataCode = airline.IataCode;

            // 2. Soft delete
            await _unitOfWork.Airlines.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Airline silindi (soft): {IataCode}", iataCode);

            // 3. Cache temizle (best effort)
            try
            {
                await _cacheService.InvalidateAirlineAsync(iataCode);
                await _cacheService.InvalidateAllAirlinesAsync();
                _logger.LogDebug("Airline cache temizlendi: {IataCode}", iataCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Airline cache temizlenemedi: {IataCode}", iataCode);
            }
        }

        #endregion

        #region Cache Operations

        public async Task RefreshCacheAsync()
        {
            _logger.LogInformation("Airline cache yenileniyor...");

            // Tüm cache'leri temizle
            await _cacheService.InvalidateAllAirlinesAsync();

            // Aktif havayollarını al ve cache'e yaz
            var airlines = await _unitOfWork.Airlines.GetActiveAsync();
            var listDtos = _mapper.Map<IEnumerable<AirlineListDto>>(airlines);
            await _cacheService.SetAirlineListAsync(listDtos);

            // Her havayolunu ayrı ayrı cache'e yaz
            foreach (var airline in airlines)
            {
                var dto = _mapper.Map<AirlineDto>(airline);
                await _cacheService.SetAirlineAsync(dto);
            }

            _logger.LogInformation("Airline cache yenilendi. {Count} havayolu cache'e yazıldı", airlines.Count());
        }

        #endregion
    }
}
