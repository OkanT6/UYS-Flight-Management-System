using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Infrastructure.Caching
{
    /// <summary>
    /// Cache ayarları
    /// </summary>
    public class CacheSettings
    {
        /// <summary>
        /// Redis bağlantı string'i
        /// </summary>
        public string ConnectionString { get; set; } = "localhost:6379,defaultDatabase=0";

        /// <summary>
        /// Varsayılan cache süresi (saat)
        /// </summary>
        public int DefaultExpirationHours { get; set; } = 24;

        /// <summary>
        /// Liste cache süresi (saat) - Listeler daha kısa süre tutulur
        /// </summary>
        public int ListExpirationHours { get; set; } = 1;
    }
}
