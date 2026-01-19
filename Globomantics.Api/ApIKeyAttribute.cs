using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Globomantics.Api
{
    // Attribute approach for using APIKey Authentication
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class ApIKeyAttribute : Attribute, IAuthorizationFilter
    {
        private const string API_KEY_NAME = "XApiKey";
        private readonly IConfiguration _configuration;

        public ApIKeyAttribute(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var apiKeyPresentInHeader = httpContext.Request.Headers.TryGetValue(API_KEY_NAME, out var extractedApiKey);
            var apiKey = _configuration[API_KEY_NAME];

            if ((apiKeyPresentInHeader && apiKey == extractedApiKey) || httpContext.Request.Path.StartsWithSegments("/swagger"))
                return;

            context.Result = new UnauthorizedResult();
        }
    }
}
