using AutoMapper;
using Microsoft.Extensions.Logging;
using ReferenceManager.Application.DTOs.AircraftTypes;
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
    /// Uçak tipi service implementasyonu
    /// </summary>
    public class AircraftTypeService : IAircraftTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AircraftTypeService> _logger;

        public AircraftTypeService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ILogger<AircraftTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region Query Operations

        public async Task<AircraftTypeDto?> GetByIdAsync(Guid id)
        {
            var aircraftType = await _unitOfWork.AircraftTypes.GetByIdAsync(id);
            return aircraftType == null ? null : _mapper.Map<AircraftTypeDto>(aircraftType);
        }

        public async Task<AircraftTypeDto?> GetByTypeCodeAsync(string typeCode)
        {
            var normalizedCode = typeCode.ToUpperInvariant();

            // 1. Önce cache'e bak
            var cached = await _cacheService.GetAircraftTypeAsync(normalizedCode);
            if (cached != null)
            {
                _logger.LogDebug("AircraftType {TypeCode} cache'den alındı", normalizedCode);
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var aircraftType = await _unitOfWork.AircraftTypes.GetByTypeCodeAsync(normalizedCode);
            if (aircraftType == null) return null;

            // 3. Cache'e yaz
            var dto = _mapper.Map<AircraftTypeDto>(aircraftType);
            await _cacheService.SetAircraftTypeAsync(dto);
            _logger.LogDebug("AircraftType {TypeCode} veritabanından alındı ve cache'e yazıldı", normalizedCode);

            return dto;
        }

        public async Task<IEnumerable<AircraftTypeListDto>> GetAllActiveAsync()
        {
            // 1. Önce cache'e bak
            var cached = await _cacheService.GetAircraftTypeListAsync();
            if (cached != null)
            {
                _logger.LogDebug("AircraftType listesi cache'den alındı");
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var aircraftTypes = await _unitOfWork.AircraftTypes.GetActiveAsync();
            var dtos = _mapper.Map<IEnumerable<AircraftTypeListDto>>(aircraftTypes);

            // 3. Cache'e yaz
            await _cacheService.SetAircraftTypeListAsync(dtos);
            _logger.LogDebug("AircraftType listesi veritabanından alındı ve cache'e yazıldı");

            return dtos;
        }

        public async Task<IEnumerable<AircraftTypeListDto>> GetByManufacturerAsync(string manufacturer)
        {
            var aircraftTypes = await _unitOfWork.AircraftTypes.GetByManufacturerAsync(manufacturer);
            return _mapper.Map<IEnumerable<AircraftTypeListDto>>(aircraftTypes);
        }

        public async Task<PagedResultDto<AircraftTypeDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null)
        {
            var (items, totalCount) = await _unitOfWork.AircraftTypes.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate: string.IsNullOrEmpty(searchTerm)
                    ? null
                    : x => x.TypeCode.Contains(searchTerm) ||
                           x.Model.Contains(searchTerm) ||
                           x.Manufacturer.Contains(searchTerm),
                orderBy: x => x.TypeCode,
                ascending: true);

            return new PagedResultDto<AircraftTypeDto>(
                _mapper.Map<IEnumerable<AircraftTypeDto>>(items),
                totalCount,
                pageNumber,
                pageSize);
        }

        public async Task<IEnumerable<AircraftTypeListDto>> SearchAsync(string searchTerm)
        {
            var aircraftTypes = await _unitOfWork.AircraftTypes.SearchByModelAsync(searchTerm);
            return _mapper.Map<IEnumerable<AircraftTypeListDto>>(aircraftTypes);
        }

        #endregion

        #region Command Operations

        public async Task<AircraftTypeDto> CreateAsync(CreateAircraftTypeDto dto, Guid? userId = null)
        {
            // 1. Duplicate kontrolü
            if (await _unitOfWork.AircraftTypes.TypeCodeExistsAsync(dto.TypeCode))
            {
                throw new DuplicateException("AircraftType", "TypeCode", dto.TypeCode);
            }

            // 2. Entity oluştur
            var aircraftType = _mapper.Map<AircraftType>(dto);
            aircraftType.CreatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.AircraftTypes.AddAsync(aircraftType);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("AircraftType oluşturuldu: {TypeCode} - {Model}", aircraftType.TypeCode, aircraftType.Model);

            // 4. Cache güncelle (best effort)
            try
            {
                var aircraftTypeDto = _mapper.Map<AircraftTypeDto>(aircraftType);
                await _cacheService.SetAircraftTypeAsync(aircraftTypeDto);
                await _cacheService.InvalidateAllAircraftTypesAsync();
                _logger.LogDebug("AircraftType cache güncellendi: {TypeCode}", aircraftType.TypeCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AircraftType cache güncellenemedi: {TypeCode}", aircraftType.TypeCode);
            }

            return _mapper.Map<AircraftTypeDto>(aircraftType);
        }

        public async Task<AircraftTypeDto> UpdateAsync(Guid id, UpdateAircraftTypeDto dto, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var aircraftType = await _unitOfWork.AircraftTypes.GetByIdAsync(id);
            if (aircraftType == null)
            {
                throw new NotFoundException("AircraftType", id);
            }

            // 2. Güncelle
            if (dto.IcaoCode != null)
                aircraftType.IcaoCode = dto.IcaoCode.ToUpperInvariant();

            if (!string.IsNullOrEmpty(dto.Model))
                aircraftType.Model = dto.Model;

            if (dto.SeatCapacity.HasValue)
                aircraftType.SeatCapacity = dto.SeatCapacity;

            if (dto.MaxRange.HasValue)
                aircraftType.MaxRange = dto.MaxRange;

            if (dto.CruiseSpeed.HasValue)
                aircraftType.CruiseSpeed = dto.CruiseSpeed;

            if (dto.Category != null)
                aircraftType.Category = dto.Category;

            if (dto.IsActive.HasValue)
                aircraftType.Status = dto.IsActive.Value ? EntityStatus.Active : EntityStatus.Passive;

            aircraftType.UpdatedAt = DateTime.UtcNow;
            aircraftType.UpdatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.AircraftTypes.UpdateAsync(aircraftType);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("AircraftType güncellendi: {TypeCode}", aircraftType.TypeCode);

            // 4. Cache güncelle (best effort)
            try
            {
                var aircraftTypeDto = _mapper.Map<AircraftTypeDto>(aircraftType);
                await _cacheService.SetAircraftTypeAsync(aircraftTypeDto);
                await _cacheService.InvalidateAllAircraftTypesAsync();
                _logger.LogDebug("AircraftType cache güncellendi: {TypeCode}", aircraftType.TypeCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AircraftType cache güncellenemedi: {TypeCode}", aircraftType.TypeCode);
            }

            return _mapper.Map<AircraftTypeDto>(aircraftType);
        }

        public async Task DeleteAsync(Guid id, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var aircraftType = await _unitOfWork.AircraftTypes.GetByIdAsync(id);
            if (aircraftType == null)
            {
                throw new NotFoundException("AircraftType", id);
            }

            var typeCode = aircraftType.TypeCode;

            // 2. Soft delete
            await _unitOfWork.AircraftTypes.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("AircraftType silindi (soft): {TypeCode}", typeCode);

            // 3. Cache temizle (best effort)
            try
            {
                await _cacheService.InvalidateAircraftTypeAsync(typeCode);
                await _cacheService.InvalidateAllAircraftTypesAsync();
                _logger.LogDebug("AircraftType cache temizlendi: {TypeCode}", typeCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AircraftType cache temizlenemedi: {TypeCode}", typeCode);
            }
        }

        #endregion

        #region Cache Operations

        public async Task RefreshCacheAsync()
        {
            _logger.LogInformation("AircraftType cache yenileniyor...");

            await _cacheService.InvalidateAllAircraftTypesAsync();

            var aircraftTypes = await _unitOfWork.AircraftTypes.GetActiveAsync();
            var listDtos = _mapper.Map<IEnumerable<AircraftTypeListDto>>(aircraftTypes);
            await _cacheService.SetAircraftTypeListAsync(listDtos);

            foreach (var aircraftType in aircraftTypes)
            {
                var dto = _mapper.Map<AircraftTypeDto>(aircraftType);
                await _cacheService.SetAircraftTypeAsync(dto);
            }

            _logger.LogInformation("AircraftType cache yenilendi. {Count} uçak tipi cache'e yazıldı", aircraftTypes.Count());
        }

        #endregion
    }

}
