
namespace Backend.Models;

public class AuditIssue
{
    public string Category { get; set; } = "";
    public string Severity { get; set; } = "";
    public string PageUrl { get; set; } = "";
    public string AffectedElement { get; set; } = "";
    public string Message { get; set; } = "";
    public string Recommendation { get; set; } = "";
}
