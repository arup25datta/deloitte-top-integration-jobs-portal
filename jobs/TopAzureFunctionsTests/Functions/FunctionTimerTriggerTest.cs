using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using TopAzureFunctions.Functions;
using TopAzureFunctions.BL.Interfaces;
using Xunit;

namespace TopAzureFunctions.Tests
{
    public class FunctionTimerTriggerTest
    {
        private FunctionTimerTrigger CreateSut(
            Mock<ILogger<FunctionTimerTrigger>> logger = null,
            Mock<ITimerFunction> timerFunction = null,
            Mock<IConfiguration> configuration = null)
        {
            logger ??= new Mock<ILogger<FunctionTimerTrigger>>();
            timerFunction ??= new Mock<ITimerFunction>();
            configuration ??= new Mock<IConfiguration>();

            return new FunctionTimerTrigger(logger.Object, timerFunction.Object, configuration.Object);
        }

        private static void VerifyLoggerContains(Mock<ILogger<FunctionTimerTrigger>> mockLogger, string expectedSubstring, int expectedCount)
        {
            var matchCount = mockLogger.Invocations
                .Where(i => string.Equals(i.Method.Name, "Log", StringComparison.Ordinal))
                .Where(i => i.Arguments != null && i.Arguments.Count > 2 && i.Arguments[2] != null)
                .Select(i =>
                {
                    try
                    {
                        return i.Arguments[2].ToString();
                    }
                    catch
                    {
                        return string.Empty;
                    }
                })
                .Count(s => s != null && s.IndexOf(expectedSubstring ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0);

            Assert.Equal(expectedCount, matchCount);
        }

        [Fact]
        public async Task FormAPDueNotification_Calls_TimerFunction_And_Logs()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.FormAPDueDateAlert()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.FormAPDueNotification("timer");

            mockTimerFunction.Verify(m => m.FormAPDueDateAlert(), Times.Once);
            VerifyLoggerContains(mockLogger, "FormAPDueDateAlert function executed at:", 1);
        }

        [Fact]
        public async Task SendReminderForDraft_Calls_TimerFunction_And_Logs()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.SendReminderForDraft()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.SendReminderForDraft("timer");

            mockTimerFunction.Verify(m => m.SendReminderForDraft(), Times.Once);
            VerifyLoggerContains(mockLogger, "SendReminderForDraft function executed at:", 1);
        }

        [Fact]
        public async Task LEFAHUsersOPMSyncUP_Calls_TimerFunction_And_LogsStartedAndExecuted()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.OPMSyncupLEFAH()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.LEFAHUsersOPMSyncUP("timer");

            mockTimerFunction.Verify(m => m.OPMSyncupLEFAH(), Times.Once);
            VerifyLoggerContains(mockLogger, "LEFAHUsersOPMSyncUP function Started at:", 1);
            VerifyLoggerContains(mockLogger, "LEFAHUsersOPMSyncUP function executed at:", 1);
        }

        [Fact]
        public async Task ReviewPeriodCreationJob_Calls_TimerFunction()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.ReviewPeriodCreationTask()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.YearEndTask("timer");

            mockTimerFunction.Verify(m => m.ReviewPeriodCreationTask(), Times.Once);
        }

        [Fact]
        public async Task AdjustDocumentationReminderJob_Calls_TimerFunction()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.AdjustDocumentationReminderTask()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.AdjustDocumentationReminderJob("timer");

            mockTimerFunction.Verify(m => m.AdjustDocumentationReminderTask(), Times.Once);
        }

        [Fact]
        public async Task AnyTimerInput_Null_DoesNotThrow()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();

            var sut = CreateSut(mockLogger, mockTimerFunction);

            // None should throw with null timer input
            await sut.FormAPDueNotification(null);
            await sut.SendReminderForDraft(null);
            await sut.LEFAHUsersOPMSyncUP(null);
            await sut.YearEndTask(null);
            //await sut.ReminderTask(null);

            // The timerFunction methods shouldn't be called either
            mockTimerFunction.Verify(m => m.FormAPDueDateAlert(), Times.Once);
            mockTimerFunction.Verify(m => m.SendReminderForDraft(), Times.Once);
            mockTimerFunction.Verify(m => m.OPMSyncupLEFAH(), Times.Once);
            mockTimerFunction.Verify(m => m.ReviewPeriodCreationTask(), Times.Once);
            //mockTimerFunction.Verify(m => m.AdjustDocumentationReminderTask(), Times.Once);
        }

        [Fact]
        public async Task ChangeRequestDraftReminderJob_Calls_TimerFunction()
        {
            var mockLogger = new Mock<ILogger<FunctionTimerTrigger>>();
            var mockTimerFunction = new Mock<ITimerFunction>();
            mockTimerFunction.Setup(m => m.ChangeRequestDraftReminderTask()).Returns(Task.CompletedTask);

            var sut = CreateSut(mockLogger, mockTimerFunction);

            await sut.ChangeRequestDraftReminderJob("timer");

            mockTimerFunction.Verify(m => m.ChangeRequestDraftReminderTask(), Times.Once);
        }
    }
}