using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TopAzureFunctions.Functions;
using deloitte_top_core_framework.HttpClients.Interfaces;

namespace TopAzureFunctions.Tests.Functions
{
    public class FunctionBlobTriggerTest
    {
        private static FunctionBlobTrigger CreateSut(
            Mock<IPCAOBUpload> fileUploadMock = null,           
            Mock<ILogger<FunctionBlobTrigger>> loggerMock = null)
        {
            fileUploadMock ??= new Mock<IPCAOBUpload>();          
            loggerMock ??= new Mock<ILogger<FunctionBlobTrigger>>();
            return new FunctionBlobTrigger(fileUploadMock.Object, loggerMock.Object);
        }

        private static Mock<FunctionContext> CreateContextMock()
        {
            var mockLoggerFactory = new Mock<ILoggerFactory>();
            mockLoggerFactory
                .Setup(f => f.CreateLogger(It.IsAny<string>()))
                .Returns(NullLogger.Instance);

            var mockServiceProvider = new Mock<IServiceProvider>();
            mockServiceProvider
                .Setup(sp => sp.GetService(typeof(ILoggerFactory)))
                .Returns(mockLoggerFactory.Object);

            var contextMock = new Mock<FunctionContext>();
            contextMock.Setup(c => c.InstanceServices).Returns(mockServiceProvider.Object);
            return contextMock;
        }

        [Fact]
        public async Task Run_Calls_ProcessPCAOBFile_With_FileName()
        {
            // Arrange
            var fileName = "sample.csv";
            var fileUploadMock = new Mock<IPCAOBUpload>(MockBehavior.Strict);
            fileUploadMock
                .Setup(f => f.ProcessPCAOBFile(fileName))
                .ReturnsAsync("processed");

            var sut = CreateSut(fileUploadMock);
            var contextMock = CreateContextMock();

            // Act
            await sut.Run("column1,column2\nval1,val2", fileName, contextMock.Object);

            // Assert
            fileUploadMock.Verify(f => f.ProcessPCAOBFile(fileName), Times.Once);
        }

        [Fact]
        public async Task Run_DoesNotThrow_When_ContentAndContextProvided()
        {
            // Arrange
            var fileUploadMock = new Mock<IPCAOBUpload>();
            fileUploadMock
                .Setup(f => f.ProcessPCAOBFile("empty.csv"))
                .ReturnsAsync(string.Empty);

            var sut = CreateSut(fileUploadMock);
            var contextMock = CreateContextMock();

            // Act
            await sut.Run("", "empty.csv", contextMock.Object);

            // Assert
            fileUploadMock.Verify(f => f.ProcessPCAOBFile("empty.csv"), Times.Once);
        }
    }
}