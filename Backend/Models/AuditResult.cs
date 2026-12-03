
namespace Backend.Models;

public class AuditResult
{
    public string TargetUrl { get; set; } = "";
    public DateTime ScanDate { get; set; }
    public string ScanStatus { get; set; } = "";
    public int PagesScanned { get; set; }
    public int? HttpStatusCode { get; set; }
    public long ResponseTimeMs { get; set; }

    public List<AuditIssue> Issues { get; set; } = new();

    public int TotalIssues => Issues.Count;

    public int HighIssues =>
        Issues.Count(i => i.Severity == "High");

    public int MediumIssues =>
        Issues.Count(i => i.Severity == "Medium");

    public int LowIssues =>
        Issues.Count(i => i.Severity == "Low");
}
