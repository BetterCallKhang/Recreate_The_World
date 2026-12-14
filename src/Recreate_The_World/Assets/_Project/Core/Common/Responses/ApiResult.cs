using System;

namespace Game.Core.Common.Responses
{
    [Serializable]
    public sealed class ApiProblemDetailsDto
    {
        public string title;
        public string detail;
        public int status;
    }

    public sealed class ApiResult<T>
    {
        public bool IsSuccess { get; private set; }
        public long StatusCode { get; private set; }
        public T Data { get; private set; }
        public string ErrorMessage { get; private set; }

        public static ApiResult<T> Success(long statusCode, T data)
        {
            return new ApiResult<T>
            {
                IsSuccess = true,
                StatusCode = statusCode,
                Data = data,
                ErrorMessage = string.Empty,
            };
        }

        public static ApiResult<T> Failure(long statusCode, string errorMessage)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                StatusCode = statusCode,
                Data = default(T),
                ErrorMessage = errorMessage,
            };
        }
    }
}
