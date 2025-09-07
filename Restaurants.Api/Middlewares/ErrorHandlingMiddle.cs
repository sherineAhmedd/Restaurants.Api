
using Restaurants.Domain.Exceptions;

namespace Restaurants.Api.Middlewares
{
    public class ErrorHandlingMiddle : IMiddleware
    {
        private readonly ILogger<ErrorHandlingMiddle> logger;

        public ErrorHandlingMiddle(ILogger<ErrorHandlingMiddle> _logger)
        {
            logger = _logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next.Invoke(context);
            }
            catch (NotFoundException notFound)
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync(notFound.Message);

                logger.LogWarning(notFound.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Something went Wrong" );
            }
        }
    }
}
