using WebApp.Consts;
using WebApp.Exceptions.ApiClient;

namespace WebApp.Middlewares
{
    /// <summary>
    /// Redirect to appropriate status code page on custom exception thrown.
    /// </summary>
    public class RedirectOnCustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public RedirectOnCustomExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (ApiNotFoundException)
            {
                httpContext.Response.Clear();
                httpContext.Response.Redirect("/StatusCodes/404");
            }
            catch (ApiForbiddenException)
            {
                httpContext.Response.Clear();
                httpContext.Response.Redirect("/StatusCodes/403");
            }
            catch (ApiUnauthorizedException ex)
            {
                httpContext.Response.Clear();
                httpContext.Response.Cookies.Delete(AuthConsts.IdentityCookieName);

                string returnUrl = Uri.EscapeDataString(httpContext.Request.Path + httpContext.Request.QueryString);
                string message = Uri.EscapeDataString(ex.Message);
                httpContext.Response.Redirect($"/Auth/Login?returnUrl={returnUrl}&msg={message}");
            }
        }
    }

    public static class RedirectOnCustomExceptionMiddlewareExtensions
    {
        /// <summary>
        /// Add middleware to redirect to appropriate status code page on custom exception thrown.
        /// </summary>
        public static IApplicationBuilder UseRedirectOnCustomException(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RedirectOnCustomExceptionMiddleware>();
        }
    }
}
