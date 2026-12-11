using GuiaSimRacing.Communication.Responses;
using GuiaSimRacing.Exceptions;
using GuiaSimRacing.Exceptions.ExceptionsBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GuiaSimRacing.Api.Filters;

public class ExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter> _logger;

    public ExceptionFilter(ILogger<ExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is GuiaSimRacingException guiaSimRacingException)
        {
            context.HttpContext.Response.StatusCode = (int)guiaSimRacingException.GetStatusCode();

            context.Result = new ObjectResult(new ResponseErrorJson(guiaSimRacingException.GetErrorMessages()));
        }
        else
        {
            _logger.LogError(context.Exception, "Erro não tratado ao processar {Method} {Path}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path);

            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            context.Result = new ObjectResult(new ResponseErrorJson(ResourceMessagesException.UNKNOWN_ERROR));
        }
    }
}
