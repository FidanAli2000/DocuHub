using FluentValidation;
using MediatR;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GovBridge.Application.PipelineBehaviors;

public class ValidationPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    static ValidationPipelineBehavior()
    {
        // Xətalar Azərbaycan dilində çıxsın deyə (Müəllimin məntiqi)
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("az");
    }

    public ValidationPipelineBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

        if (failures.Any())
        {
            // Əgər bir daxiletmə xətası varsa, Handler-ə keçmə, birbaşa xəta at!
            throw new ValidationException(failures);
        }

        return await next();
    }
}