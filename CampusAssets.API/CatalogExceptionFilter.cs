using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CampusAssets.Domain.Contracts;

namespace CampusAssets.API;

public sealed class CatalogExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        context.Result = context.Exception switch
        {
            CatalogConflictException conflict => new ConflictObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Конфликт данных",
                Detail = conflict.Message
            }),
            InvalidReferenceException invalid => new BadRequestObjectResult(new ValidationProblemDetails(
                new Dictionary<string, string[]> { [invalid.Field] = [invalid.Message] })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Проверьте данные формы."
            }),
            _ => null
        };
        context.ExceptionHandled = context.Result is not null;
    }
}
