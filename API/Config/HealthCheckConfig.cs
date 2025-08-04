namespace API.Config
{
    public static class HealthCheckConfig
    {
        public static void AddHealthCheckConfig(this IServiceCollection services,IConfiguration configuration)
        {



            services.AddHealthChecks()
         .AddSqlServer(
             connectionString: configuration.GetConnectionString("DefaultConnection"),
             name: "sqlserver",
             failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy
         )
         .AddRedis(
             redisConnectionString: configuration.GetConnectionString("Redis"),
             name: "redis",
             failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy
         )
     ;



           services.AddHealthChecksUI(setupSettings: setup =>
            {
                setup.SetEvaluationTimeInSeconds(60 * 60); // كل ساعة
                setup.MaximumHistoryEntriesPerEndpoint(50); // حفظ آخر 50 نتيجة
                setup.AddHealthCheckEndpoint("Basic Health", "/health");
            }).AddSqlServerStorage(configuration.GetConnectionString("DefaultConnection"));
            ;

        }
    }
}
