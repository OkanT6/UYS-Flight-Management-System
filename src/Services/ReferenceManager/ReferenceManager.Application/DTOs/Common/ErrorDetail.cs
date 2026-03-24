using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Common
{
    /// <summary>
    /// Hata detay DTO'su
    /// </summary>
    public record ErrorDetail(
        string Field,
        string Message
    );
}
