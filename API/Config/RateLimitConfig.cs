using System.Threading.RateLimiting;
using Application.Common.Exceptions;

namespace API.Config
{
    public static class RateLimitConfig
    {
        public static void AddRateLimit(this IServiceCollection services)
        {

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // Global limiter - more resilient implementation
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    // More robust partition key generation
                    var partitionKey = httpContext.User.Identity?.IsAuthenticated == true
                        ? $"user-{httpContext.User.Identity.Name}"
                        : $"ip-{httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: partitionKey,
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(2),
                            QueueLimit = 0 // Optional: allow 2 requests to queue
                        });
                });



                // Add diagnostic logging
                options.OnRejected = (context, _) =>
                {
                    throw new TooManyRequestsException("tomanyRequests");
                };
            });
        }
    }
}
