namespace deloitte_top_portal.Infrastructure.Controllers;

[Route("v1/[controller]")]
[AzureAuthorize]
public class PolicyController : ControllerBase
{
    private const string ReportFolder = "OSSAttributionReport";
    private const string ReportSubFolder = "FE";
    private const string ReportContentType = "application/pdf";
    private const string ReportNotFoundMessage = "Report file not found.";
    private const string FileNotFoundMessage = "File not found";

    private readonly ILogger<PolicyController> _logger;

    public PolicyController(ILogger<PolicyController> logger)
    {
        _logger = logger;
    }

    [Route("NoticeReport")]
    [HttpGet]
    public async Task<IActionResult> NoticeReport()
    {
        try
        {
            var folderPath = Path.Combine(ReportFolder, ReportSubFolder);
            var directoryInfo = new DirectoryInfo(folderPath);

            var latestFile = directoryInfo.GetFiles()
                .OrderByDescending(f => f.CreationTime)
                .FirstOrDefault();

            if (latestFile is null)
            {
                _logger.LogWarning("No report file found in path: {FolderPath}", folderPath);
                return NotFound(ReportNotFoundMessage);
            }

            var pdfPath = latestFile.FullName;

            if (!System.IO.File.Exists(pdfPath))
            {
                _logger.LogWarning("WhiteSource report file not found at path: {PdfPath}", pdfPath);
                return NotFound(ReportNotFoundMessage);
            }
            var pdfBytes = await System.IO.File.ReadAllBytesAsync(pdfPath);
            return File(pdfBytes, ReportContentType, latestFile.Name);
        }
        catch (FileNotFoundException ex)
        {
            _logger.LogWarning(ex, FileNotFoundMessage);
        }
        return Ok();
    }
}
