using AutoMapper;
using Microsoft.Extensions.Logging;
using ReferenceManager.Application.DTOs.FlightTypes;
using ReferenceManager.Application.Interfaces.Caching;
using ReferenceManager.Application.Interfaces.Services;
using ReferenceManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Services
{
    /// <summary>
    /// Uçuş tipi service implementasyonu
    /// FlightType genelde seed data olarak gelir, CRUD işlemleri sınırlıdır
    /// </summary>
    public class FlightTypeService : IFlightTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        private readonly ILogger<FlightTypeService> _logger;

        public FlightTypeService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ICacheService cacheService,
            ILogger<FlightTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
            _logger = logger;
        }

        #region Query Operations

        public async Task<FlightTypeDto?> GetByIdAsync(Guid id)
        {
            var flightType = await _unitOfWork.FlightTypes.GetByIdAsync(id);
            return flightType == null ? null : _mapper.Map<FlightTypeDto>(flightType);
        }

        public async Task<FlightTypeDto?> GetByCodeAsync(string code)
        {
            var flightType = await _unitOfWork.FlightTypes.GetByCodeAsync(code.ToUpperInvariant());
            return flightType == null ? null : _mapper.Map<FlightTypeDto>(flightType);
        }

        public async Task<IEnumerable<FlightTypeListDto>> GetAllActiveAsync()
        {
            // 1. Önce cache'e bak
            var cached = await _cacheService.GetFlightTypeListAsync();
            if (cached != null)
            {
                _logger.LogDebug("FlightType listesi cache'den alındı");
                return cached;
            }

            // 2. Cache miss - veritabanından al
            var flightTypes = await _unitOfWork.FlightTypes.GetAllOrderedAsync();
            var dtos = _mapper.Map<IEnumerable<FlightTypeListDto>>(flightTypes);

            // 3. Cache'e yaz
            await _cacheService.SetFlightTypeListAsync(dtos);
            _logger.LogDebug("FlightType listesi veritabanından alındı ve cache'e yazıldı");

            return dtos;
        }

        #endregion

        #region Cache Operations

        public async Task RefreshCacheAsync()
        {
            _logger.LogInformation("FlightType cache yenileniyor...");

            await _cacheService.InvalidateAllFlightTypesAsync();

            var flightTypes = await _unitOfWork.FlightTypes.GetAllOrderedAsync();
            var listDtos = _mapper.Map<IEnumerable<FlightTypeListDto>>(flightTypes);
            await _cacheService.SetFlightTypeListAsync(listDtos);

            _logger.LogInformation("FlightType cache yenilendi. {Count} uçuş tipi cache'e yazıldı", flightTypes.Count());
        }

        #endregion
    }

}
