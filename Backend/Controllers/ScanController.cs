
using Microsoft.AspNetCore.Mvc;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScanController : ControllerBase
{
    private readonly WebsiteScanner _scanner;

    public ScanController(WebsiteScanner scanner)
    {
        _scanner = scanner;
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            status = "Online",
            application = "NHC Digital Operations Hub",
            timestamp = DateTime.UtcNow
        });
    }

    [HttpGet("test")]
    public async Task<IActionResult> TestScan(
        CancellationToken cancellationToken)
    {
        string url =
            "http://localhost:5031/test-page.html";

        var result = await _scanner.ScanAsync(
            url,
            cancellationToken
        );

        return Ok(result);
    }
}
