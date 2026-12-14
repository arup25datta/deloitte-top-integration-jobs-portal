using deloitte_top_core_framework.HttpClients.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Services;

namespace TopAzureFunctions.Tests.BL.Services
{
    public class TimerFunctionServiceTest
    {
        private readonly Mock<IJobServices> jobServicesMock = new();
        private readonly Mock<ILogger<TimerFunctionService>> loggerMock = new();

        private TimerFunctionService GetService() =>
            new TimerFunctionService(jobServicesMock.Object, loggerMock.Object);

        [Fact]
        public async Task FormAPDueDateAlert_CallsJobService()
        {
            // Arrange
            jobServicesMock.Setup(x => x.FormAPDueDateAlert())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();

            // Act
            await service.FormAPDueDateAlert();

            // Assert
            jobServicesMock.Verify(x => x.FormAPDueDateAlert(), Times.Once);
        }

        [Fact]
        public async Task SendReminderForDraft_CallsJobService()
        {
            jobServicesMock.Setup(x => x.SendDraftReminder())
                .Returns(Task.CompletedTask)
                .Verifiable();
            var service = GetService();

            await service.SendReminderForDraft();

            jobServicesMock.Verify(x => x.SendDraftReminder(), Times.Once);
        }

        [Fact]
        public async Task OPMSyncupLEFAH_CallsJobService()
        {
            jobServicesMock.Setup(x => x.OPMSyncupLEFAH())
                .Returns(Task.FromResult(string.Empty))
                .Verifiable();
            var service = GetService();

            await service.OPMSyncupLEFAH();

            jobServicesMock.Verify(x => x.OPMSyncupLEFAH(), Times.Once);
        }

        [Fact]
        public async Task ReviewPeriodCreationTask_Success_LogsInfo()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.ReviewPeriodCreation_ep))
                .ReturnsAsync(HttpStatusCode.OK);

            var service = GetService();

            await service.ReviewPeriodCreationTask();

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Review period created successfully.")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task ReviewPeriodCreationTask_Failure_LogsError_Throws()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.ReviewPeriodCreation_ep))
                .ReturnsAsync(HttpStatusCode.InternalServerError);

            var service = GetService();

            var ex = await Assert.ThrowsAsync<Exception>(() => service.ReviewPeriodCreationTask());

            Assert.Contains("ReviewPeriodCreationJob failed", ex.Message);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Review period creation failed.")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task AdjustDocumentationReminderTask_Success_LogsInfo()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.AdjustDocumentation_ep))
                .ReturnsAsync(HttpStatusCode.OK);

            var service = GetService();

            await service.AdjustDocumentationReminderTask();

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v.ToString().Contains("LE Adjust Documentation Reminder email created successfully")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task AdjustDocumentationReminderTask_Failure_LogsError_Throws()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.AdjustDocumentation_ep))
                .ReturnsAsync(HttpStatusCode.InternalServerError);

            var service = GetService();

            var ex = await Assert.ThrowsAsync<Exception>(() => service.AdjustDocumentationReminderTask());

            Assert.Contains("AdjustDocumentationReminderJob failed", ex.Message);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v.ToString().Contains("LE Adjust Documentation Reminder email creation failed.")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task ChangeRequestDraftReminderTask_Success_LogsInfo()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.CRDraftReminder_ep))
                .ReturnsAsync(HttpStatusCode.OK);

            var service = GetService();

            await service.ChangeRequestDraftReminderTask();

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v.ToString().Contains("Change Requst - ADD LE in Draft more than 30 days Reminder email created successfully")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task ChangeRequestDraftReminderTask_Failure_LogsError_Throws()
        {
            jobServicesMock
                .Setup(x => x.LEAppServiceAPI(InternalAPI.CRDraftReminder_ep))
                .ReturnsAsync(HttpStatusCode.InternalServerError);

            var service = GetService();

            var ex = await Assert.ThrowsAsync<Exception>(() => service.ChangeRequestDraftReminderTask());

            Assert.Contains("ChangeRequestDraftReminderJob failed", ex.Message);

            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) =>
                        v.ToString().Contains("Change Requst - ADD LE in Draft Reminder email creation failed.")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }


    }
}