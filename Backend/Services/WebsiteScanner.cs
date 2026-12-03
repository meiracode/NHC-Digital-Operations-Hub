using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Backend.Models;
using System.Diagnostics;

namespace Backend.Services;

public class WebsiteScanner
{
    private readonly HttpClient _httpClient;

    public WebsiteScanner(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuditResult> ScanAsync(
        string url,
        CancellationToken cancellationToken)
    {
        var result = new AuditResult
        {
            TargetUrl = url,
            ScanDate = DateTime.UtcNow,
            ScanStatus = "Incomplete"
        };

        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var response = await _httpClient.GetAsync(
                url,
                cancellationToken
            );

            stopwatch.Stop();

            result.HttpStatusCode = (int)response.StatusCode;
            result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;

            if (!response.IsSuccessStatusCode)
            {
                int status = (int)response.StatusCode;

                string category = status switch
                {
                    401 or 403 => "Access Restricted",
                    429 => "Rate Limited",
                    404 or 410 => "Missing Page",
                    >= 300 and < 400 => "Redirect",
                    _ => "Availability"
                };

                result.Issues.Add(new AuditIssue
                {
                    Category = category,
                    Severity = status is 404 or 410
                        ? "High" : "Medium",
                    PageUrl = url,
                    AffectedElement = url,
                    Message = $"HTTP status {status} observed.",
                    Recommendation =
                        "Review the HTTP response before retrying."
                });

                return result;
            }

            string html = await response.Content
                .ReadAsStringAsync(cancellationToken);

            var parser = new HtmlParser();

            var document = await parser.ParseDocumentAsync(
                html,
                cancellationToken
            );

            result.PagesScanned = 1;

            // CHECK 1: Missing page title
            if (string.IsNullOrWhiteSpace(document.Title))
            {
                result.Issues.Add(new AuditIssue
                {
                    Category = "SEO",
                    Severity = "Medium",
                    PageUrl = url,
                    AffectedElement = "<title>",
                    Message = "Page is missing a title.",
                    Recommendation =
                        "Add a descriptive and unique page title."
                });
            }

            // CHECK 2: Missing meta description
            var metaDescription = document.QuerySelector(
                "meta[name='description']"
            );

            if (string.IsNullOrWhiteSpace(
                metaDescription?.GetAttribute("content")))
            {
                result.Issues.Add(new AuditIssue
                {
                    Category = "SEO",
                    Severity = "Medium",
                    PageUrl = url,
                    AffectedElement = "Meta description",
                    Message = "Page is missing a meta description.",
                    Recommendation =
                        "Add a relevant summary of the page."
                });
            }

            // CHECK 3: Missing image alt attributes
            var images = document.QuerySelectorAll("img");

            foreach (var image in images)
            {
                if (!image.HasAttribute("alt"))
                {
                    result.Issues.Add(new AuditIssue
                    {
                        Category = "Accessibility",
                        Severity = "Medium",
                        PageUrl = url,
                        AffectedElement =
                            image.GetAttribute("src") ?? "Image",
                        Message = "Image is missing an alt attribute.",
                        Recommendation =
                            "Add descriptive alt text, or empty alt " +
                            "text if the image is decorative."
                    });
                }
            }

            // CHECK 4: Heading structure
CheckHeadings(document, url, result);

// CHECK 5: Potential spelling errors
CheckSpelling(document, url, result);

// CHECK 6: Broken internal links
result.ScanStatus = "Completed";

await CheckLinksAsync(
    document,
    url,
    result,
    cancellationToken
);
        }
        catch (HttpRequestException ex)
        {
            result.Issues.Add(new AuditIssue
            {
                Category = "Availability",
                Severity = "Medium",
                PageUrl = url,
                Message = ex.Message,
                Recommendation =
                    "Verify connectivity and retry when appropriate."
            });
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            result.Issues.Add(new AuditIssue
            {
                Category = "Availability",
                Severity = "Medium",
                PageUrl = url,
                Message = "The request timed out.",
                Recommendation =
                    "Review response time and network connectivity."
            });
        }
        finally
        {
            stopwatch.Stop();

            if (result.ResponseTimeMs == 0)
            {
                result.ResponseTimeMs =
                    stopwatch.ElapsedMilliseconds;
            }
        }

        return result;
    }

private async Task CheckLinksAsync(
    IDocument document,
    string pageUrl,
    AuditResult result,
    CancellationToken cancellationToken)
{
    var baseUri = new Uri(pageUrl);
    var checkedLinks = new HashSet<string>();

    var links = document.QuerySelectorAll("a[href]");

    foreach (var link in links)
    {
        string? href = link.GetAttribute("href");

        if (string.IsNullOrWhiteSpace(href))
            continue;

        if (href.StartsWith("#"))
            continue;

        if (!Uri.TryCreate(baseUri, href, out var linkUri))
            continue;

        // Only check links on the same approved origin
        if (linkUri.Scheme != baseUri.Scheme ||
            linkUri.Host != baseUri.Host ||
            linkUri.Port != baseUri.Port)
            continue;

        // Remove URL fragments
        linkUri = new UriBuilder(linkUri)
        {
            Fragment = ""
        }.Uri;

        // Avoid checking the same link twice
        if (!checkedLinks.Add(linkUri.AbsoluteUri))
            continue;

        // Limit the number of requests
        if (checkedLinks.Count > 10)
        {
            result.ScanStatus = "Incomplete";
            return;
        }

        try
        {
            // Space requests apart
            await Task.Delay(3000, cancellationToken);

            using var response = await _httpClient.GetAsync(
                linkUri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );

            int status = (int)response.StatusCode;

            if (status is 404 or 410)
            {
                result.Issues.Add(new AuditIssue
                {
                    Category = "Broken Link",
                    Severity = "High",
                    PageUrl = pageUrl,
                    AffectedElement = linkUri.AbsoluteUri,
                    Message = $"Link returned HTTP {status}.",
                    Recommendation =
                        "Update or remove the broken link."
                });
            }
            else if (!response.IsSuccessStatusCode)
            {
                string category = status switch
                {
                    401 or 403 => "Access Restricted",
                    429 => "Rate Limited",
                    >= 300 and < 400 => "Redirect Review",
                    _ => "Availability"
                };

                result.Issues.Add(new AuditIssue
                {
                    Category = category,
                    Severity = "Medium",
                    PageUrl = pageUrl,
                    AffectedElement = linkUri.AbsoluteUri,
                    Message = $"Link returned HTTP {status}.",
                    Recommendation =
                        "Review this response before retrying."
                });

                result.ScanStatus = "Incomplete";

                // Stop when access is denied or rate limited
                if (status is 401 or 403 or 429)
                    return;
            }
        }
        catch (HttpRequestException)
        {
            result.ScanStatus = "Incomplete";

            result.Issues.Add(new AuditIssue
            {
                Category = "Availability",
                Severity = "Medium",
                PageUrl = pageUrl,
                AffectedElement = linkUri.AbsoluteUri,
                Message = "Unable to verify link.",
                Recommendation =
                    "Verify the link manually."
            });
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            result.ScanStatus = "Incomplete";

            result.Issues.Add(new AuditIssue
            {
                Category = "Availability",
                Severity = "Medium",
                PageUrl = pageUrl,
                AffectedElement = linkUri.AbsoluteUri,
                Message = "Link request timed out.",
                Recommendation =
                    "Verify the link manually."
            });
        }
    }
}

private void CheckSpelling(
    IDocument document,
    string pageUrl,
    AuditResult result)
{
    var commonMisspellings =
        new Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase)
        {
            { "Aromatherpy", "Aromatherapy" },
            { "Testostrone", "Testosterone" },
            { "Suppliment", "Supplement" },
            { "Recieve", "Receive" },
            { "Seperate", "Separate" },
            { "Definately", "Definitely" },
            { "Nutriton", "Nutrition" },
            { "Ingrediants", "Ingredients" },
            { "Benifits", "Benefits" },
            { "Availabe", "Available" },
            { "Recomended", "Recommended" },
            { "Imune", "Immune" },
            { "Wellnes", "Wellness" },
            { "Magnesuim", "Magnesium" },
            { "Vitiamin", "Vitamin" },
            { "Maintanance", "Maintenance" },
            { "Helath", "Health" },
            { "Protien", "Protein" },
            { "Occassion", "Occasion" },
            { "Gaurantee", "Guarantee" }
        };

    var body = document.Body;

    if (body == null)
        return;

    // Exclude scripts and styles from the text
    foreach (var element in body.QuerySelectorAll(
        "script, style, noscript, template"))
    {
        element.Remove();
    }

    var text = body.TextContent;

    foreach (var entry in commonMisspellings)
    {
        string pattern =
            @"\b" +
            System.Text.RegularExpressions.Regex.Escape(
                entry.Key) +
            @"\b";

        bool found =
            System.Text.RegularExpressions.Regex.IsMatch(
                text,
                pattern,
                System.Text.RegularExpressions
                    .RegexOptions.IgnoreCase
            );

        if (found)
        {
            result.Issues.Add(new AuditIssue
            {
                Category = "Spelling",
                Severity = "Low",
                PageUrl = pageUrl,
                AffectedElement = entry.Key,
                Message =
                    $"Potential misspelling: '{entry.Key}'.",
                Recommendation =
                    $"Review suggested correction: '{entry.Value}'."
            });
        }
    }
}

private void CheckHeadings(
    IDocument document,
    string pageUrl,
    AuditResult result)
{
    var headings = document.QuerySelectorAll(
        "h1, h2, h3, h4, h5, h6"
    );

    var h1Elements = document.QuerySelectorAll("h1");

    if (h1Elements.Length == 0)
    {
        result.Issues.Add(new AuditIssue
        {
            Category = "Accessibility",
            Severity = "Low",
            PageUrl = pageUrl,
            AffectedElement = "H1",
            Message =
                "No H1 heading found. Manual review suggested.",
            Recommendation =
                "Consider adding a descriptive main heading."
        });
    }

    int previousLevel = 0;

    foreach (var heading in headings)
    {
        int currentLevel =
            int.Parse(heading.TagName.Substring(1));

        if (currentLevel > previousLevel + 1)
        {
            result.Issues.Add(new AuditIssue
            {
                Category = "Accessibility",
                Severity = "Low",
                PageUrl = pageUrl,
                AffectedElement = heading.TextContent.Trim(),
                Message =
                    $"Potential heading hierarchy issue: " +
                    $"H{currentLevel} follows " +
                    (previousLevel == 0
                        ? "the start of the page."
                        : $"H{previousLevel}."),
                Recommendation =
                    "Review the logical heading structure."
            });
        }

        previousLevel = currentLevel;
    }
}


}
