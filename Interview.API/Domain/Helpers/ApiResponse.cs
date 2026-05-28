namespace Domain.Helpers.V1_0
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public int StatusCode { get; set; }

        public ApiResponse(bool success, int statusCode, string? message = null, T? data = default)
        {
            Success = success;
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }
    }

    public class ApiResponse : ApiResponse<object>
    {
        public ApiResponse(bool success, int statusCode, string? message = null, object? data = null) 
            : base(success, statusCode, message, data)
        {
        }

        public ApiResponse(bool success, int statusCode, object? data = null) 
            : base(success, statusCode,"", data)
        {
        }

        public ApiResponse(bool success, int statusCode) 
            : base(success, statusCode,"", null)
        {
        }
    }
}
