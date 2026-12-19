using FluentValidation;
using MediatR;

namespace Restaurant.Application.Common.Behaviors;

// Izvršava se pre svakog handlera. Ako za zahtev postoje validatori,
// pokreće ih sve; ako ima grešaka, handler se uopšte ne poziva.
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        if (failures.Count > 0)
        {
            // Middleware ovo pretvara u 400 sa listom grešaka po polju.
            throw new ValidationException(failures);
        }

        return await next();
    }
}
