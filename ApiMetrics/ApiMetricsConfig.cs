namespace ApiCore.Metrics;

public class ApiMetricsConfig
{
    public string ServiceName { get; set; } = "service";
    public string Version { get; set; } = "";
    public string Commit { get; set; } = "";
    public string BuildTime { get; set; } = "";
    public string BasePath { get; set; } = "/aem";
    public bool Queryable { get; set; } = false;

    public int MaxRows { get; set; } = 200;
}
