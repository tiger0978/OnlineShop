namespace OnlineShop.API.Models
{
    public class ResponseData<T>
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }

        public static ResponseData<T> Success(T? data) => new() { IsSuccess = true, Data = data };
        public static ResponseData<T> Failure(string errorMessage) => new() { IsSuccess = false, ErrorMessage = errorMessage };
    }
}
