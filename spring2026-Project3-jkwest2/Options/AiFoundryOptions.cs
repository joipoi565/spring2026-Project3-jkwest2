namespace spring2026_Project3_jkwest2.Options;

public class AiFoundryOptions
{
    public const string SectionName = "AiFoundry";

    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = "gpt-4.1-mini";
}
