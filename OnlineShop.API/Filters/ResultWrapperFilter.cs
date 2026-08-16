using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.API.Models;
using OnlineShop.Application.Commons.Models;

namespace OnlineShop.API.Filters
{
    public class ResultWrapperFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            // 1. 檢查回傳的結果是不是 ObjectResult，且裡面裝的是我們定義的 Result
            if (context.Result is ObjectResult objectResult && objectResult.Value is Result baseResult)
            {
                // 2. 判斷 HTTP 狀態碼
                int statusCode = baseResult.IsSuccess ? 200 : MapErrorToStatusCode(baseResult.Error.Code);

                // 3. 嘗試取得 Result<T> 裡面的 Value 資料 (使用反射)
                object? data = null;
                if (baseResult.IsSuccess && baseResult.GetType().IsGenericType)
                {
                    data = baseResult.GetType().GetProperty("Value")?.GetValue(baseResult);
                }

                // 4. 包裝成前端需要的 ResponseData
                var responseData = baseResult.IsSuccess
                    ? ResponseData<object>.Success(data)
                    : ResponseData<object>.Failure(baseResult.Error.Message);

                // 5. 替換掉原本的 Result
                context.Result = new ObjectResult(responseData)
                {
                    StatusCode = statusCode
                };
            }

            // 繼續執行後續管線
            await next();
        }

        // 統一的錯誤碼對應邏輯
        private int MapErrorToStatusCode(string errorCode)
        {
            return errorCode switch
            {
                "UserNotFound" => 404,
                "ValidationError" => 400,
                "Unauthorized" => 401,
                "Conflict" => 409,
                _ => 400
            };
        }
    }
}
