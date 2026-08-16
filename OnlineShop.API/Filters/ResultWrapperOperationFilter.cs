using Microsoft.OpenApi.Models;
using OnlineShop.API.Models;
using OnlineShop.Application.Commons.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlineShop.API.Filters
{
    public class ResultWrapperOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // 1. 取得 API Action 的實際回傳型別 (剝開 Task)
            var returnType = context.MethodInfo.ReturnType;
            if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
            {
                returnType = returnType.GetGenericArguments()[0];
            }

            // 2. 如果回傳的不是我們定義的 Result 或 Result<T>，就跳過不管
            if (!typeof(Result).IsAssignableFrom(returnType))
            {
                return;
            }

            // 3. 判斷要包裝成 ResponseData<T> 還是 ResponseData<object>
            Type responseDataType;
            if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                // 如果是 Result<UserDto>，就包裝成 ResponseData<UserDto>
                var innerType = returnType.GetGenericArguments()[0];
                responseDataType = typeof(ResponseData<>).MakeGenericType(innerType);
            }
            else
            {
                // 如果是基礎的 Result，就包裝成 ResponseData<object>
                responseDataType = typeof(ResponseData<object>);
            }

            // 4. 請 Swagger 幫我們產生這個 ResponseData<T> 的 Schema
            var schema = context.SchemaGenerator.GenerateSchema(responseDataType, context.SchemaRepository);

            // 5. 自動補上 HTTP 200 (成功) 的文件定義
            operation.Responses["200"] = new OpenApiResponse
            {
                Description = "Success",
                Content = { ["application/json"] = new OpenApiMediaType { Schema = schema } }
            };

            // 6. 自動補上 HTTP 400 (失敗) 的文件定義
            operation.Responses["400"] = new OpenApiResponse
            {
                Description = "Bad Request (Validation Error, etc.)",
                Content = { ["application/json"] = new OpenApiMediaType { Schema = schema } }
            };

            // 如果你希望，也可以在這裡繼續補上 401, 404 等等的定義...
        }
    }
}
