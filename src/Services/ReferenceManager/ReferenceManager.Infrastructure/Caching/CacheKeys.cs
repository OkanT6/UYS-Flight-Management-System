using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Infrastructure.Caching
{
    /// <summary>
    /// Redis cache key'leri - Tüm key'ler burada merkezi tanımlanır
    /// </summary>
    public static class CacheKeys
    {
        private const string Prefix = "ref";

        // ========== AIRLINE KEYS ==========

        /// <summary>
        /// Tekil havayolu key'i
        /// Format: ref:airline:TK
        /// </summary>
        public static string Airline(string iataCode) => $"{Prefix}:airline:{iataCode.ToUpperInvariant()}";

        /// <summary>
        /// Tüm aktif havayolları listesi
        /// Format: ref:airlines:active
        /// </summary>
        public static string AirlineList => $"{Prefix}:airlines:active";

        /// <summary>
        /// Havayolu pattern (temizlik için)
        /// Format: ref:airline:*
        /// </summary>
        public static string AirlinePattern => $"{Prefix}:airline:*";

        // ========== STATION KEYS ==========

        /// <summary>
        /// Tekil istasyon key'i
        /// Format: ref:station:LTFM
        /// </summary>
        public static string Station(string icaoCode) => $"{Prefix}:station:{icaoCode.ToUpperInvariant()}";

        /// <summary>
        /// Tüm aktif istasyonlar listesi
        /// Format: ref:stations:active
        /// </summary>
        public static string StationList => $"{Prefix}:stations:active";

        /// <summary>
        /// İstasyon pattern (temizlik için)
        /// Format: ref:station:*
        /// </summary>
        public static string StationPattern => $"{Prefix}:station:*";

        // ========== AIRCRAFT TYPE KEYS ==========

        /// <summary>
        /// Tekil uçak tipi key'i
        /// Format: ref:aircraft:A320
        /// </summary>
        public static string AircraftType(string typeCode) => $"{Prefix}:aircraft:{typeCode.ToUpperInvariant()}";

        /// <summary>
        /// Tüm aktif uçak tipleri listesi
        /// Format: ref:aircraft:active
        /// </summary>
        public static string AircraftTypeList => $"{Prefix}:aircraft:active";

        /// <summary>
        /// Uçak tipi pattern (temizlik için)
        /// Format: ref:aircraft:*
        /// </summary>
        public static string AircraftTypePattern => $"{Prefix}:aircraft:*";

        // ========== ROUTE KEYS ==========

        /// <summary>
        /// Tekil rota key'i
        /// Format: ref:route:IST-ESB
        /// </summary>
        public static string Route(string routeCode) => $"{Prefix}:route:{routeCode.ToUpperInvariant()}";

        /// <summary>
        /// Tüm aktif rotalar listesi
        /// Format: ref:routes:active
        /// </summary>
        public static string RouteList => $"{Prefix}:routes:active";

        /// <summary>
        /// Rota pattern (temizlik için)
        /// Format: ref:route:*
        /// </summary>
        public static string RoutePattern => $"{Prefix}:route:*";

        // ========== FLIGHT TYPE KEYS ==========

        /// <summary>
        /// Tüm aktif uçuş tipleri listesi
        /// Format: ref:flighttypes:active
        /// </summary>
        public static string FlightTypeList => $"{Prefix}:flighttypes:active";
    }
}
