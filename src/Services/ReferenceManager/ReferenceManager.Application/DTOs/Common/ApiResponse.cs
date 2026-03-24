using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Common
{
    /// <summary>
    /// Genel API yanıt DTO'su (veri ile)
    /// </summary>
    public record ApiResponse<T>
    {
        public bool Success { get; init; }
        public string? Message { get; init; }
        public T? Data { get; init; }

        public static ApiResponse<T> Ok(T data, string? message = null)
            => new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message)
            => new() { Success = false, Message = message, Data = default };
    }

    /// <summary>
    /// Genel API yanıt DTO'su (veri olmadan)
    /// </summary>
    public record ApiResponse
    {
        public bool Success { get; init; }
        public string? Message { get; init; }

        public static ApiResponse Ok(string? message = null)
            => new() { Success = true, Message = message };

        public static ApiResponse Fail(string message)
            => new() { Success = false, Message = message };
    }
}
