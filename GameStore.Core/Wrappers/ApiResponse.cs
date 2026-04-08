using GameStore.Data.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Core.Wrappers
{
    public class ApiResponse<T>
    {
        public string Status { get; set; } = null!;
        public string Message { get; set; } = null!;
        public T? Data { get; set; }
        public object? Errors { get; set; }

        public static ApiResponse<T> Success(T data, string message = "OK")
            => new() { Status = "success", Message = message, Data = data };

        public static ApiResponse<T> Fail(string message, object? errors = null)
            => new() { Status = "error", Message = message, Errors = errors };

        public static object? Success(PaginatedResult<GameDto> result)
        {
            throw new NotImplementedException();
        }
    }

}
