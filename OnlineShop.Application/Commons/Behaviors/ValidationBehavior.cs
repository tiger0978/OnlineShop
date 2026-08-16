using FluentValidation;
using MediatR;
using OnlineShop.Application.Commons.Models;
using System.Reflection;

namespace OnlineShop.Application.Commons.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result // 限制必須回傳我們定義的 Result
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);

            // 執行所有 Validator
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count != 0)
            {
                // 將所有錯誤訊息串接起來
                var errorMessage = string.Join("; ", failures.Select(f => f.ErrorMessage));
                var error = new Error("ValidationError", errorMessage);

                // 判斷 TResponse 是 Result 還是 Result<T>，並回傳對應的失敗結果
                if (typeof(TResponse).IsGenericType &&
                    typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
                {
                    var resultType = typeof(TResponse).GetGenericArguments()[0];
                    var failureMethod = typeof(Result)
                        .GetMethods(BindingFlags.Public | BindingFlags.Static)
                        .First(m => m.Name == "Failure" && m.IsGenericMethod)
                        .MakeGenericMethod(resultType);

                    return (TResponse)failureMethod.Invoke(null, new object[] { error })!;
                }

                return (TResponse)(object)Result.Failure(error);
            }
            return await next();
        }
    }
}
