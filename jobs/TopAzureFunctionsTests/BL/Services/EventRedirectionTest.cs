using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.servicebus.Models;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.BL.Models;
using TopAzureFunctions.BL.Services;
using Xunit;
using System;
using System.Threading.Tasks;

namespace TopAzureFunctions.Tests.BL.Services
{
    public class EventRedirectionTest
    {
        private readonly Mock<IProcessExternalUsers> processExtMock = new();
        private readonly Mock<IRollForwardService> rollForwardMock = new();
        private readonly Mock<IDataSyncUpService> dataSyncMock = new();
        private readonly Mock<IAnnualRequest> annualRequestMock = new();
        private readonly Mock<IJobServices> jobServicesMock = new();
        private readonly Mock<ILogger<EventRedirection>> loggerMock = new();

        private EventRedirection GetService() =>
            new EventRedirection(
                processExtMock.Object,
                rollForwardMock.Object,
                dataSyncMock.Object,
                annualRequestMock.Object,
                loggerMock.Object,
                jobServicesMock.Object
            );

        // Existing covered tests...

        [Fact]
        public async Task CallEvent_CIAM_CallsProcessExternalUsers()
        {
            var ciamModel = new CIAMModel();
            ciamModel.InviteUser = "temp";
            ciamModel.ExternalUsers = new List<ExternalUser>();
            ExternalUser externalUser = new ExternalUser();
            externalUser.Email = "temp";
            externalUser.Name = "temp";
            ciamModel.ExternalUsers.Add(externalUser);
            var evMsg = new EventMessage
            {
                EventType = "CIAM",
                Data = JsonConvert.SerializeObject(ciamModel)
            };

            string message = JsonConvert.SerializeObject(evMsg);
            processExtMock.Setup(x => x.ProcessExternalUsersInCIAM(It.IsAny<CIAMModel>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            processExtMock.Verify(x => x.ProcessExternalUsersInCIAM(It.IsAny<CIAMModel>()), Times.Once);
        }

        [Fact]
        public async Task CallEvent_RollForward_CallsRollForwardService()
        {
            var rfReq = new RollforwardTopRecordRequest();
            var evMsg = new EventMessage
            {
                EventType = "RollForward",
                Data = JsonConvert.SerializeObject(rfReq)
            };
            string message = JsonConvert.SerializeObject(evMsg);
            rollForwardMock.Setup(x => x.RollForwardTopRecord(It.IsAny<RollforwardTopRecordRequest>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            rollForwardMock.Verify(x => x.RollForwardTopRecord(It.IsAny<RollforwardTopRecordRequest>()), Times.Once);
        }

        [Fact]
        public async Task CallEvent_LEDataSync_CallsDataSyncUpService()
        {
            var evMsg = new EventMessage
            {
                EventType = "LEDataSync",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            dataSyncMock.Setup(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.LEDataSync))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            dataSyncMock.Verify(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.LEDataSync), Times.Once);
        }

        // ---- NEW & UNCOVERED CASES ----

        [Fact]
        public async Task CallEvent_UserDataSync_CallsDataSyncUpService()
        {
            var evMsg = new EventMessage
            {
                EventType = "UserDataSync",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            dataSyncMock.Setup(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.UserDataSync))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            dataSyncMock.Verify(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.UserDataSync), Times.Once);
        }

        [Fact]
        public async Task CallEvent_DCDataSync_CallsDataSyncUpService()
        {
            var evMsg = new EventMessage
            {
                EventType = "DCDataSync",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            dataSyncMock.Setup(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.DCDataSync))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            dataSyncMock.Verify(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.DCDataSync), Times.Once);
        }

        [Fact]
        public async Task CallEvent_AnnualRequestQueueJob_CallsAnnualRequestService()
        {
            var evMsg = new EventMessage
            {
                EventType = "AnnualRequestQueueJob",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            annualRequestMock.Setup(x => x.ProcessMFReviewWorflowDetails(message))
                .Returns(Task.FromResult(string.Empty))
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);
            annualRequestMock.Verify(x => x.ProcessMFReviewWorflowDetails(message), Times.Once);
        }

        [Fact]
        public async Task CallEvent_FAHEmailTrigger_CallsProcessHoursCollectionEmail_And_Logs()
        {
            var evMsg = new EventMessage
            {
                EventType = "FAHEmailTrigger",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            jobServicesMock.Setup(x => x.ProcessHoursCollectionEmail())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);

            jobServicesMock.Verify(x => x.ProcessHoursCollectionEmail(), Times.Once);
            loggerMock.Verify(x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((_, __) => true),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()), Times.Exactly(2));
        }

        [Fact]
        public async Task CallEvent_LEDEmailTrigger_CallsProcessLEDEmail_And_Logs()
        {
            var evMsg = new EventMessage
            {
                EventType = "LEDEmailTrigger",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            jobServicesMock.Setup(x => x.ProcessLEDEmail())
                .Returns(Task.CompletedTask)
                .Verifiable();

            var service = GetService();
            await service.CallEvent(message);

            jobServicesMock.Verify(x => x.ProcessLEDEmail(), Times.Once);
            loggerMock.Verify(x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((_, __) => true),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()), Times.Exactly(2));
        }

        [Fact]
        public async Task CallEvent_UnknownEventType_DoesNothing()
        {
            var evMsg = new EventMessage
            {
                EventType = "NonExistingEvent",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            var service = GetService();
            // Should not throw, just does nothing
            await service.CallEvent(message);

            // No verifiable mocks should have been hit
            processExtMock.VerifyNoOtherCalls();
            rollForwardMock.VerifyNoOtherCalls();
            dataSyncMock.VerifyNoOtherCalls();
            annualRequestMock.VerifyNoOtherCalls();
            jobServicesMock.VerifyNoOtherCalls();
        }

        // Exception bubbling test cases...
        [Fact]
        public async Task CallEvent_CIAM_DependencyThrows_ExceptionBubblesUp()
        {
            var ciamModel = new CIAMModel();
            var evMsg = new EventMessage
            {
                EventType = "CIAM",
                Data = JsonConvert.SerializeObject(ciamModel)
            };
            string message = JsonConvert.SerializeObject(evMsg);

            processExtMock.Setup(x => x.ProcessExternalUsersInCIAM(It.IsAny<CIAMModel>()))
                .ThrowsAsync(new InvalidOperationException("Test dependency exception"));

            var service = GetService();
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CallEvent(message));
        }

        [Fact]
        public async Task CallEvent_RollForward_DependencyThrows_ExceptionBubblesUp()
        {
            var rfReq = new RollforwardTopRecordRequest();
            var evMsg = new EventMessage
            {
                EventType = "RollForward",
                Data = JsonConvert.SerializeObject(rfReq)
            };
            string message = JsonConvert.SerializeObject(evMsg);
            rollForwardMock.Setup(x => x.RollForwardTopRecord(It.IsAny<RollforwardTopRecordRequest>()))
                .ThrowsAsync(new ApplicationException("Dependency failure"));

            var service = GetService();
            await Assert.ThrowsAsync<ApplicationException>(() => service.CallEvent(message));
        }

        [Fact]
        public async Task CallEvent_LEDataSync_DependencyThrows_ExceptionBubblesUp()
        {
            var evMsg = new EventMessage
            {
                EventType = "LEDataSync",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            dataSyncMock.Setup(x => x.ProcessSyncUpRequest(message, It.IsAny<EventMessage>(), EventType.LEDataSync))
                .ThrowsAsync(new Exception("Sync error"));

            var service = GetService();
            await Assert.ThrowsAsync<Exception>(() => service.CallEvent(message));
        }

        [Fact]
        public async Task CallEvent_AnnualRequest_DependencyThrows_ExceptionBubblesUp()
        {
            var evMsg = new EventMessage
            {
                EventType = "AnnualRequestQueueJob",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            annualRequestMock.Setup(x => x.ProcessMFReviewWorflowDetails(message))
                .ThrowsAsync(new Exception("Annual request error"));

            var service = GetService();
            await Assert.ThrowsAsync<Exception>(() => service.CallEvent(message));
        }

        [Fact]
        public async Task CallEvent_FAHEmailTrigger_DependencyThrows_ExceptionBubblesUp()
        {
            var evMsg = new EventMessage
            {
                EventType = "FAHEmailTrigger",
                Data = "test"
            };
            string message = JsonConvert.SerializeObject(evMsg);
            jobServicesMock.Setup(x => x.ProcessHoursCollectionEmail())
                .ThrowsAsync(new Exception("Job service error"));

            var service = GetService();
            await Assert.ThrowsAsync<Exception>(() => service.CallEvent(message));
        }
    }
}