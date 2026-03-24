using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Exceptions
{
    /// <summary>
    /// Cache işlem hatalarında fırlatılır (500)
    /// </summary>
    public class CacheException : Exception
    {
        public string Operation { get; }
        public string Key { get; }

        public CacheException(string operation, string key, Exception innerException)
            : base($"Cache işlemi başarısız. İşlem: {operation}, Anahtar: {key}", innerException)
        {
            Operation = operation;
            Key = key;
        }
    }

}
