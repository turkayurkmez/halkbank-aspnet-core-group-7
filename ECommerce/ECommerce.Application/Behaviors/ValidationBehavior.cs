using System;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace ECommerce.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
         if (!validators.Any())
         {
            return await next();
         }

         var context = new ValidationContext<TRequest>(request);

         var failures = new List<ValidationFailure>();
         
         foreach (var validator in validators)
         {
            var result = await validator.ValidateAsync(context,cancellationToken);
            failures.AddRange(result.Errors.Where(f => f is not null));

         }

         if (failures.Any())
         {
            throw new ValidationException(failures);
         }

         return await next();
    }
}
