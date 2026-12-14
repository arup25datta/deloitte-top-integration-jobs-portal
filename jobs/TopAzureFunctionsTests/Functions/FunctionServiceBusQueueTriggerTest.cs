using Microsoft.Extensions.Logging;
using Moq;
using TopAzureFunctions.Functions;
using TopAzureFunctions.BL.Interfaces;

namespace TopAzureFunctions.Tests
{
    public class FunctionServiceBusQueueTriggerTest
    {
        [Fact]
        public async Task PCAOBNotification_CallsEventAndLogsInformation()
        {
            // Arrange
            var message = "sample-pcaob-message";
            var mockEventSent = new Mock<IEventSent>();
            mockEventSent
                .Setup(m => m.CallEvent(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var mockLogger = new Mock<ILogger<FunctionServiceBusQueueTrigger>>();

            var function = new FunctionServiceBusQueueTrigger(mockEventSent.Object, mockLogger.Object);

            // Act
            await function.PCAOBNotification(message);

            // Assert
            mockEventSent.Verify(m => m.CallEvent(message), Times.Once);

            VerifyLog(mockLogger, LogLevel.Information, "pcaobtop-cloud-client-notification called" + message);
        }

        [Fact]
        public async Task TopEventQueue_CallsEventAndLogsInformation()
        {
            // Arrange
            var message = "sample-top-event-message";
            var mockEventSent = new Mock<IEventSent>();
            mockEventSent
                .Setup(m => m.CallEvent(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var mockLogger = new Mock<ILogger<FunctionServiceBusQueueTrigger>>();

            var function = new FunctionServiceBusQueueTrigger(mockEventSent.Object, mockLogger.Object);

            // Act
            await function.TopEventQueue(message);

            // Assert
            mockEventSent.Verify(m => m.CallEvent(message), Times.Once);

            VerifyLog(mockLogger, LogLevel.Information, "RollForward first step" + message);
        }

        private static void VerifyLog<T>(Mock<ILogger<T>> mockLogger, LogLevel level, string expectedMessageSubstring)
        {
            mockLogger.Verify(
                x => x.Log(
                    level,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(expectedMessageSubstring)),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}