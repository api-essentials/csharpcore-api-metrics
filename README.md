# csharpcore-api-metrics

ASP.NET Core middleware library providing:

- Prometheus metrics under `/aem/metrics`
- Health endpoints under `/aem/health`
- Build info under `/aem/buildinfo`
- Secure DB endpoint `/aem/db`

## Security Model

- Queries must start with `aem:`
- Only read-only queries allowed
- Mutating SQL returns 404
- If `Queryable=false` and payload supplied → 404

## Usage (ASP.NET Core)

```csharp
builder.Services.AddApiMetrics();

var app = builder.Build();

app.UseRouting();
app.UseApiMetrics(new ApiMetricsConfig
{
    ServiceName = "service-name",
    Version = "2.1.3",
    Queryable = false
});

app.Run();
```
