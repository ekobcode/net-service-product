using Elastic.Apm.NetCoreAll;
using Serilog;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog.Context;
using ProductService.API.HealthChecks;
using ProductService.Application.Interfaces;
using ProductService.Infrastructure.Repositories;
using ProductAppService = ProductService.Application.Services.ProductService;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("service.name", "product-service-api")
        .Enrich.WithProperty("service.version", "1.0.0")
        .Enrich.WithProperty("deployment.environment", context.HostingEnvironment.EnvironmentName);
});

builder.Services.AddAllElasticApm();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductAppService>();

builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgres");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    var requestTransactionId = context.Request.Headers["X-Transaction-Id"].FirstOrDefault();
    var transactionId = string.IsNullOrWhiteSpace(requestTransactionId)
        ? Random.Shared.Next(1000000, 10000000).ToString()
        : requestTransactionId;

    context.Items["TransactionId"] = transactionId;
    context.Request.Headers["X-Transaction-Id"] = transactionId;
    context.Response.Headers["X-Transaction-Id"] = transactionId;

    using (LogContext.PushProperty("TransactionId", transactionId))
    {
        await next();
    }
});

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        var activity = Activity.Current;

        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("RequestProtocol", httpContext.Request.Protocol);
        diagnosticContext.Set("TransactionId", httpContext.Items["TransactionId"]?.ToString());
        diagnosticContext.Set("TraceId", activity?.TraceId.ToString() ?? httpContext.TraceIdentifier);
        diagnosticContext.Set("SpanId", activity?.SpanId.ToString());
        diagnosticContext.Set("EndpointName", httpContext.GetEndpoint()?.DisplayName);
    };
});
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    var diagnosticContext = context.RequestServices.GetRequiredService<IDiagnosticContext>();

    await next();

    stopwatch.Stop();
    diagnosticContext.Set("ApiResponseTimeMs", stopwatch.Elapsed.TotalMilliseconds);
});
app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var payload = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description
            })
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
});

app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
