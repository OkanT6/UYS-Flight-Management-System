using AutoMapper;
using Microsoft.Extensions.Logging;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Routes;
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
    /// Rota service implementasyonu
    /// </summary>
    public class RouteService : IRouteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<RouteService> _logger;

        public RouteService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ILogger<RouteService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region Query Operations

        public async Task<RouteDto?> GetByIdAsync(Guid id)
        {
            var route = await _unitOfWork.Routes.GetWithStationsAsync(id);
            return route == null ? null : _mapper.Map<RouteDto>(route);
        }

        public async Task<RouteDto?> GetByRouteCodeAsync(string routeCode)
        {
            var normalizedCode = routeCode.ToUpperInvariant();

            // 1. Önce cache'e bak
            var cached = await _cacheService.GetRouteAsync(normalizedCode);
            if (cached != null)
            {
                _logger.LogDebug("Route {RouteCode} cache'den alındı", normalizedCode);
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var route = await _unitOfWork.Routes.GetByRouteCodeAsync(normalizedCode);
            if (route == null) return null;

            // Include için tekrar al
            route = await _unitOfWork.Routes.GetWithStationsAsync(route.Id);
            if (route == null) return null;

            // 3. Cache'e yaz
            var dto = _mapper.Map<RouteDto>(route);
            await _cacheService.SetRouteAsync(dto);
            _logger.LogDebug("Route {RouteCode} veritabanından alındı ve cache'e yazıldı", normalizedCode);

            return dto;
        }

        public async Task<RouteDto?> GetByStationsAsync(Guid originId, Guid destinationId)
        {
            var route = await _unitOfWork.Routes.GetByStationsAsync(originId, destinationId);
            if (route == null) return null;

            // Include için tekrar al
            route = await _unitOfWork.Routes.GetWithStationsAsync(route.Id);
            return route == null ? null : _mapper.Map<RouteDto>(route);
        }

        public async Task<IEnumerable<RouteListDto>> GetAllActiveAsync()
        {
            // 1. Önce cache'e bak
            var cached = await _cacheService.GetRouteListAsync();
            if (cached != null)
            {
                _logger.LogDebug("Route listesi cache'den alındı");
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var routes = await _unitOfWork.Routes.GetAllWithStationsAsync();
            routes = routes.Where(r => r.Status == EntityStatus.Active);
            var dtos = _mapper.Map<IEnumerable<RouteListDto>>(routes);

            // 3. Cache'e yaz
            await _cacheService.SetRouteListAsync(dtos);
            _logger.LogDebug("Route listesi veritabanından alındı ve cache'e yazıldı");

            return dtos;
        }

        public async Task<IEnumerable<RouteListDto>> GetByOriginAsync(Guid originStationId)
        {
            var routes = await _unitOfWork.Routes.GetByOriginAsync(originStationId);
            return _mapper.Map<IEnumerable<RouteListDto>>(routes);
        }

        public async Task<IEnumerable<RouteListDto>> GetByDestinationAsync(Guid destinationStationId)
        {
            var routes = await _unitOfWork.Routes.GetByDestinationAsync(destinationStationId);
            return _mapper.Map<IEnumerable<RouteListDto>>(routes);
        }

        public async Task<PagedResultDto<RouteDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var routes = await _unitOfWork.Routes.GetAllWithStationsAsync();
            var totalCount = routes.Count();

            var pagedRoutes = routes
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResultDto<RouteDto>(
                _mapper.Map<IEnumerable<RouteDto>>(pagedRoutes),
                totalCount,
                pageNumber,
                pageSize);
        }

        #endregion

        #region Command Operations

        public async Task<RouteDto> CreateAsync(CreateRouteDto dto, Guid? userId = null)
        {
            // 1. İstasyonların varlığını kontrol et
            var originStation = await _unitOfWork.Stations.GetByIdAsync(dto.OriginStationId);
            if (originStation == null)
            {
                throw new NotFoundException("Station (Origin)", dto.OriginStationId);
            }

            var destinationStation = await _unitOfWork.Stations.GetByIdAsync(dto.DestinationStationId);
            if (destinationStation == null)
            {
                throw new NotFoundException("Station (Destination)", dto.DestinationStationId);
            }

            // 2. Duplicate kontrolü
            if (await _unitOfWork.Routes.RouteExistsAsync(dto.OriginStationId, dto.DestinationStationId))
            {
                throw new DuplicateException("Route", "Origin-Destination",
                    $"{originStation.IataCode}-{destinationStation.IataCode}");
            }

            // 3. Entity oluştur
            var route = _mapper.Map<Route>(dto);
            route.RouteCode = $"{originStation.IataCode}-{destinationStation.IataCode}";
            route.CreatedBy = userId;

            // 4. Veritabanına kaydet
            await _unitOfWork.Routes.AddAsync(route);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Route oluşturuldu: {RouteCode}", route.RouteCode);

            // 5. İstasyon bilgileriyle birlikte al
            route = await _unitOfWork.Routes.GetWithStationsAsync(route.Id);

            // 6. Cache güncelle (best effort)
            try
            {
                var routeDto = _mapper.Map<RouteDto>(route);
                await _cacheService.SetRouteAsync(routeDto);
                await _cacheService.InvalidateAllRoutesAsync();
                _logger.LogDebug("Route cache güncellendi: {RouteCode}", route!.RouteCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Route cache güncellenemedi: {RouteCode}", route!.RouteCode);
            }

            return _mapper.Map<RouteDto>(route);
        }

        public async Task<RouteDto> UpdateAsync(Guid id, UpdateRouteDto dto, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var route = await _unitOfWork.Routes.GetWithStationsAsync(id);
            if (route == null)
            {
                throw new NotFoundException("Route", id);
            }

            // 2. Güncelle
            if (dto.Distance.HasValue)
                route.Distance = dto.Distance;

            if (dto.FlightDuration.HasValue)
                route.FlightDuration = dto.FlightDuration;

            if (dto.IsActive.HasValue)
                route.Status = dto.IsActive.Value ? EntityStatus.Active : EntityStatus.Passive;

            route.UpdatedAt = DateTime.UtcNow;
            route.UpdatedBy = userId;

            // 3. Veritabanına kaydet
            await _unitOfWork.Routes.UpdateAsync(route);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Route güncellendi: {RouteCode}", route.RouteCode);

            // 4. Cache güncelle (best effort)
            try
            {
                var routeDto = _mapper.Map<RouteDto>(route);
                await _cacheService.SetRouteAsync(routeDto);
                await _cacheService.InvalidateAllRoutesAsync();
                _logger.LogDebug("Route cache güncellendi: {RouteCode}", route.RouteCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Route cache güncellenemedi: {RouteCode}", route.RouteCode);
            }

            return _mapper.Map<RouteDto>(route);
        }

        public async Task DeleteAsync(Guid id, Guid? userId = null)
        {
            // 1. Entity'yi bul
            var route = await _unitOfWork.Routes.GetByIdAsync(id);
            if (route == null)
            {
                throw new NotFoundException("Route", id);
            }

            var routeCode = route.RouteCode;

            // 2. Soft delete
            await _unitOfWork.Routes.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Route silindi (soft): {RouteCode}", routeCode);

            // 3. Cache temizle (best effort)
            try
            {
                await _cacheService.InvalidateRouteAsync(routeCode);
                await _cacheService.InvalidateAllRoutesAsync();
                _logger.LogDebug("Route cache temizlendi: {RouteCode}", routeCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Route cache temizlenemedi: {RouteCode}", routeCode);
            }
        }

        #endregion

        #region Cache Operations

        public async Task RefreshCacheAsync()
        {
            _logger.LogInformation("Route cache yenileniyor...");

            await _cacheService.InvalidateAllRoutesAsync();

            var routes = await _unitOfWork.Routes.GetAllWithStationsAsync();
            routes = routes.Where(r => r.Status == EntityStatus.Active);

            var listDtos = _mapper.Map<IEnumerable<RouteListDto>>(routes);
            await _cacheService.SetRouteListAsync(listDtos);

            foreach (var route in routes)
            {
                var dto = _mapper.Map<RouteDto>(route);
                await _cacheService.SetRouteAsync(dto);
            }

            _logger.LogInformation("Route cache yenilendi. {Count} rota cache'e yazıldı", routes.Count());
        }

        #endregion
    }
}
