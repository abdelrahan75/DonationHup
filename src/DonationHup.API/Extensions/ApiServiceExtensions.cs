using Asp.Versioning;
using DonationHup.API.ErrorHandling;
using DonationHup.API.OpenApi;
using DonationHup.Application.Common.Results;
using DonationHup.Application.Optians;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using ApiVersion = Asp.Versioning.ApiVersion;

namespace DonationHup.API.Extensions
{
    public static class ApiServiceExtensions
    {
        private static readonly string[] SupportedCultures = { "en", "ar" };

        public static IServiceCollection AddApiLocalization(this IServiceCollection services)
        {
            services.AddLocalization(options => options.ResourcesPath = "Resources");

            services.Configure<RequestLocalizationOptions>(options =>
            {
                var cultures = SupportedCultures.Select(c => new CultureInfo(c)).ToList();
                options.DefaultRequestCulture = new RequestCulture("en");
                options.SupportedCultures = cultures;
                options.SupportedUICultures = cultures;
                options.RequestCultureProviders = new List<IRequestCultureProvider>
                {
                    new AcceptLanguageHeaderRequestCultureProvider()
                };
            });

            return services;
        }

        public static IServiceCollection AddApiVersioningWithDocs(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true;
                options.ApiVersionReader = new Asp.Versioning.UrlSegmentApiVersionReader();
            })
                .AddMvc()
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });

            services.AddOpenApi("v1", options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

            return services;
        }

        public static IServiceCollection AddRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
                {
                    if (http.GetEndpoint()?.Metadata.GetMetadata<DisableRateLimitingAttribute>() is not null)
                        return RateLimitPartition.GetNoLimiter("unlimited");

                    return Window(ClientIp(http), Limits(http).GlobalPerMinute);
                });

                options.AddPolicy("auth", http => Window(ClientIp(http), Limits(http).AuthPerMinute));

                options.AddPolicy("donations", http =>
                    Window(http.User.FindFirst("sub")?.Value ?? ClientIp(http), Limits(http).DonationsPerMinute));

                options.OnRejected = async (context, cancellationToken) =>
                {
                    var http = context.HttpContext;

                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        http.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

                    var problem = ProblemFactory.Create(http, CommonErrors.RateLimited);
                    http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await http.Response.WriteAsJsonAsync(problem.Value, options: null, contentType: "application/problem+json", cancellationToken);
                };
            });

            return services;
        }

        public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors();

            services.AddOptions<Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions>()
                .Configure<IOptions<DonationHup.Application.Optians.CorsOptions>>((cors, settings) =>
                    cors.AddPolicy(DonationHup.Application.Optians.CorsOptions.PolicyName, policy => policy
                        .WithOrigins(settings.Value.AllowedOrigins)
                        .WithMethods("GET", "POST", "PUT", "DELETE")
                        .WithHeaders("Authorization", "Content-Type", "Accept-Language")));

            return services;
        }

        private static RateLimitPartition<string> Window(string key, int permitLimit) =>
            RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });

        private static RateLimitOptions Limits(HttpContext http) =>
            http.RequestServices.GetRequiredService<IOptions<RateLimitOptions>>().Value;

        private static string ClientIp(HttpContext http) =>
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
