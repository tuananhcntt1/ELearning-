using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ELearningAPI.WebAPI.Filters
{
    public class ValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context
                    .ModelState.Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                throw new Application.Exceptions.ValidationException(errors);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }

    public class AsyncValidationFilter : IAsyncActionFilter
    {
        private readonly IServiceProvider _provider;

        public AsyncValidationFilter(IServiceProvider provider) => _provider = provider;

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next
        )
        {
            var allErrors = new Dictionary<string, string[]>();

            foreach (var kvp in context.ActionArguments)
            {
                var argValue = kvp.Value;
                if (argValue == null)
                    continue;

                // look for IValidator<ArgType>
                var validatorType = typeof(IValidator<>).MakeGenericType(argValue.GetType());
                var validator = _provider.GetService(validatorType) as IValidator;
                if (validator == null)
                    continue;

                // actually run async validation
                var validationContext = new ValidationContext<object>(argValue);
                var result = await validator.ValidateAsync(validationContext);

                if (!result.IsValid)
                {
                    // group failures by property name
                    var failures = result
                        .Errors.GroupBy(f => f.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());

                    // merge into overall error dictionary
                    foreach (var err in failures)
                    {
                        if (allErrors.TryGetValue(err.Key, out var existing))
                        {
                            allErrors[err.Key] = existing.Concat(err.Value).Distinct().ToArray();
                        }
                        else
                        {
                            allErrors[err.Key] = err.Value;
                        }
                    }
                }
            }
            if (allErrors.Any())
            {
                // Create a detailed message if there are specific error messages
                var detailedMessage = allErrors
                    .Values.SelectMany(messages => messages)
                    .FirstOrDefault(msg => msg.Contains("correct answer"));

                if (!string.IsNullOrEmpty(detailedMessage))
                {
                    throw new Application.Exceptions.ValidationException(
                        detailedMessage,
                        allErrors
                    );
                }

                throw new Application.Exceptions.ValidationException(allErrors);
            }

            await next();
        }
    }
}
