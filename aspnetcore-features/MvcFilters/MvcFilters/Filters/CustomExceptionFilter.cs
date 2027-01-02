using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MvcFilters.Filters;

public class CustomExceptionFilter : IExceptionFilter
{
    private readonly IModelMetadataProvider _modelMetadataProvider;
    private readonly ILogger<CustomExceptionFilter> _logger;

    public CustomExceptionFilter(
        IModelMetadataProvider modelMetadataProvider,
        ILogger<CustomExceptionFilter> logger)
    {
        _modelMetadataProvider = modelMetadataProvider;
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "An unhandled exception occurred");

        var result = new ViewResult
        {
            ViewName = "CustomError",
            StatusCode = StatusCodes.Status500InternalServerError
        };
        result.ViewData = new ViewDataDictionary(_modelMetadataProvider, context.ModelState);
        result.ViewData.Add("Exception", context.Exception);

        // Here we can pass additional detailed data via ViewData
        context.ExceptionHandled = true; // mark exception as handled
        context.Result = result;
    }
}
