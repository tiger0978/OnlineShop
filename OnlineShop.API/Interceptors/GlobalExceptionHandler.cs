using Microsoft.AspNetCore.Diagnostics;
using OnlineShop.API.Models;

namespace OnlineShop.API.Interceptors
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // 1. 記錄詳細的錯誤 Log 到伺服器端 (包含 StackTrace)
            _logger.LogError(exception, "系統發生未處理的例外: {Message}", exception.Message);

            // 2. 根據例外類型，決定對應的 HTTP 狀態碼與錯誤訊息
            var (statusCode, errorMessage) = exception switch
            {
                // 如果你有自訂的 NotFoundException 或 KeyNotFoundException
                KeyNotFoundException or InvalidOperationException => (StatusCodes.Status404NotFound, exception.Message),
                // 參數錯誤
                ArgumentException => (StatusCodes.Status400BadRequest, exception.Message),

                // 其他未預期的系統崩潰 (如 DB 連線失敗、NullReferenceException 等)
                _ => (StatusCodes.Status500InternalServerError, "系統發生非預期錯誤，請稍後再試或聯繫系統管理員。")
            };

            // 如果在開發環境 (Development)，可以考慮把真正的錯誤資訊印給前端看，方便 Debug
            if (_env.IsDevelopment() && statusCode == StatusCodes.Status500InternalServerError)
            {
                errorMessage = $"[Dev Only] {exception.Message}";
            }

            // 3. 設定 HTTP 回應標頭
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            // 4. 包裝成統一的 ResponseData
            var responseData = ResponseData<object>.Failure(errorMessage);

            // 5. 寫回 HTTP Response Stream
            await httpContext.Response.WriteAsJsonAsync(responseData, cancellationToken);

            // 回傳 true 代表這個 Exception 已經被我們成功攔截並處理完畢，不需要再往外丟
            return true;
        }
    }
}
