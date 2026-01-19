namespace Globomantics.Api
{

    // Using api keys approach
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string API_KEY_NAME = "XApiKey";

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsyn(HttpContext context, IConfiguration configuration)
        {
            var apiKeyPresentInHeader = context.Request.Headers.TryGetValue(API_KEY_NAME, out var extractedApiKey);
            var apiKey = configuration[API_KEY_NAME];

            if ((apiKeyPresentInHeader && apiKey == extractedApiKey) || context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }
             
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API KEY");
        }
    }
}
