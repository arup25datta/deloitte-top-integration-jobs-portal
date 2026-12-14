using deloitte_top_portal.Infrastructure.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_portal_tests.Infrastructure.Controllers;

public class PolicyControllerTests
{
    private readonly ILogger<PolicyController> _logger;
    private readonly PolicyController _controller;
    
    public PolicyControllerTests()
    {
        _logger = Substitute.For<ILogger<PolicyController>>();
        _controller = new PolicyController(_logger);
    }

    [Fact]
    public async Task NoticeReport_WhenFileExists_ReturnsFileResult()
    {
        // Arrange
        var testFolderPath = Path.Combine("OSSAttributionReport", "FE");
        var testFileName = "test-report.pdf";
        var testFilePath = Path.Combine(testFolderPath, testFileName);

        Directory.CreateDirectory(testFolderPath);
        await File.WriteAllBytesAsync(testFilePath, new byte[] { 1, 2, 3, 4, 5 });

        try
        {
            // Act
            var result = await _controller.NoticeReport();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<FileContentResult>();

            var fileResult = result.Should().BeOfType<FileContentResult>().Which;
            fileResult.ContentType.Should().Be("application/pdf");
            fileResult.FileDownloadName.Should().Be(testFileName);
        }
        finally
        {
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
            if (Directory.Exists(testFolderPath))
                Directory.Delete(testFolderPath, true);
        }
    }

    [Fact]
    public async Task NoticeReport_WhenFileExists_ReturnsCorrectFileContent()
    {
        // Arrange
        var testFolderPath = Path.Combine("OSSAttributionReport", "FE");
        var testFileName = "test-report.pdf";
        var testFilePath = Path.Combine(testFolderPath, testFileName);
        var expectedBytes = new byte[] { 1, 2, 3, 4, 5 };

        Directory.CreateDirectory(testFolderPath);
        await File.WriteAllBytesAsync(testFilePath, expectedBytes);

        try
        {
            // Act
            var result = await _controller.NoticeReport();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<FileContentResult>();

           var  fileResult = result.Should().BeOfType<FileContentResult>().Which;
            fileResult.FileContents.Should().Equal(expectedBytes);
        }
        finally
        {
            if (File.Exists(testFilePath))
                File.Delete(testFilePath);
            if (Directory.Exists(testFolderPath))
                Directory.Delete(testFolderPath, true);
        }
    }

    [Fact]
    public async Task NoticeReport_WhenDirectoryNotExists_ThrowsDirectoryNotFoundException()
    {
        // Arrange
        var testFolderPath = Path.Combine("OSSAttributionReport", "FE");
        if (Directory.Exists(testFolderPath))
        {
            Directory.Delete(testFolderPath, true);
        }

        // Act
        var act = async () => await _controller.NoticeReport();

        // Assert
        await act.Should().ThrowAsync<DirectoryNotFoundException>();
    }

    [Fact]
    public async Task NoticeReport_WhenMultipleFilesExist_ReturnsLatestFile()
    {
        // Arrange
        var testFolderPath = Path.Combine("OSSAttributionReport", "FE");
        var olderFileName = "older-report.pdf";
        var newerFileName = "newer-report.pdf";
        var olderFilePath = Path.Combine(testFolderPath, olderFileName);
        var newerFilePath = Path.Combine(testFolderPath, newerFileName);

        Directory.CreateDirectory(testFolderPath);

        await File.WriteAllBytesAsync(olderFilePath, new byte[] { 1, 2, 3 });
        await Task.Delay(100);
        await File.WriteAllBytesAsync(newerFilePath, new byte[] { 4, 5, 6 });

        try
        {
            // Act
            var result = await _controller.NoticeReport();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<FileContentResult>();

            var fileResult = result.Should().BeOfType<FileContentResult>().Which;
            fileResult.FileDownloadName.Should().Be(newerFileName);
        }
        finally
        {
            if (File.Exists(olderFilePath))
                File.Delete(olderFilePath);
            if (File.Exists(newerFilePath))
                File.Delete(newerFilePath);
            if (Directory.Exists(testFolderPath))
                Directory.Delete(testFolderPath, true);
        }
    }

    [Fact]
    public async Task NoticeReport_WhenDirectoryExistsButNoFiles_ReturnsNotFound()
    {
        // Arrange
        var testFolderPath = Path.Combine("OSSAttributionReport", "FE");
        if (Directory.Exists(testFolderPath))
            Directory.Delete(testFolderPath, true);
        Directory.CreateDirectory(testFolderPath);

        try
        {
            // Act
            var result = await _controller.NoticeReport();

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }
        finally
        {
            if (Directory.Exists(testFolderPath))
                Directory.Delete(testFolderPath, true);
        }
    }
}
