using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Common
{
    /// <summary>
    /// Validation hata yanıtı
    /// </summary>
    public record ValidationErrorResponse(
        string Message,
        IEnumerable<ErrorDetail> Errors
    );
}
