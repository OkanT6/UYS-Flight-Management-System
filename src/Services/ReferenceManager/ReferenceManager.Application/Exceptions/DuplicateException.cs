using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Exceptions
{
    /// <summary>
    /// Duplicate kayıt oluşturulmaya çalışıldığında fırlatılır (409)
    /// </summary>
    public class DuplicateException : Exception
    {
        public string EntityName { get; }
        public string PropertyName { get; }
        public object Value { get; }

        public DuplicateException(string entityName, string propertyName, object value)
            : base($"{entityName} zaten mevcut. {propertyName}: {value}")
        {
            EntityName = entityName;
            PropertyName = propertyName;
            Value = value;
        }
    }
}
