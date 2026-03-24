using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Exceptions
{
    /// <summary>
    /// Kayıt bulunamadığında fırlatılır (404)
    /// </summary>
    public class NotFoundException : Exception
    {
        public string EntityName { get; }
        public object Key { get; }

        public NotFoundException(string entityName, object key)
            : base($"{entityName} bulunamadı. Anahtar: {key}")
        {
            EntityName = entityName;
            Key = key;
        }

        public NotFoundException(string message) : base(message)
        {
            EntityName = string.Empty;
            Key = string.Empty;
        }
    }
}
