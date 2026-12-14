using Moq;
using Newtonsoft.Json;
using TopAzureFunctions.BL.Services;
using deloitte_top_core_framework.servicebus.Models;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Interfaces;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Models;
namespace TopAzureFunctions.Tests.BL.Services
{
    public class DataSyncUpServiceTest
    {
        private readonly Mock<IGetEventData<LegalEntityRequest>> leEventDataMock = new();
        private readonly Mock<IGetEventData<DcSyncUpRequest>> dcEventDataMock = new();
        private readonly Mock<IGetEventData<UserSyncUpRequest>> userEventDataMock = new();
        private readonly Mock<IPushEventData> pushEventDataMock = new();

        private DataSyncUpService GetService() =>
            new DataSyncUpService(
                leEventDataMock.Object,
                dcEventDataMock.Object,
                userEventDataMock.Object,
                pushEventDataMock.Object
            );

        [Fact]
        public async Task ProcessSyncUpRequest_LEDataSync_CallsLEEventDataAndPush()
        {
            // Arrange
            var service = GetService();
            var msg = "inputMessage";
            var eventMsg = new EventMessage();
            var leObj = new LegalEntityRequest();
            leEventDataMock.Setup(x => x.GetDataAsync(msg)).ReturnsAsync(leObj);

            // Act
            await service.ProcessSyncUpRequest(msg, eventMsg, EventType.LEDataSync);

            // Assert
            var expectedData = JsonConvert.SerializeObject(leObj);
            Assert.Equal(expectedData, eventMsg.Data);
            pushEventDataMock.Verify(x => x.PushData(It.IsAny<string>()), Times.Once);


        }

        [Fact]
        public async Task ProcessSyncUpRequest_UserDataSync_CallsUserEventDataAndPush()
        {
            // Arrange
            var service = GetService();
            var msg = "inputMessage";
            var eventMsg = new EventMessage();
            var userObj = new UserSyncUpRequest();
            userEventDataMock.Setup(x => x.GetDataAsync(msg)).ReturnsAsync(userObj);

            // Act
            await service.ProcessSyncUpRequest(msg, eventMsg, EventType.UserDataSync);

            // Assert
            var expectedData = JsonConvert.SerializeObject(userObj);
            Assert.Equal(expectedData, eventMsg.Data);
            pushEventDataMock.Verify(x => x.PushData(It.IsAny<string>()), Times.Once);


        }

        [Fact]
        public async Task ProcessSyncUpRequest_DCDataSync_CallsDcEventDataAndPush()
        {
            // Arrange
            var service = GetService();
            var msg = "inputMessage";
            var eventMsg = new EventMessage();
            var dcObj = new DcSyncUpRequest();
            dcEventDataMock.Setup(x => x.GetDataAsync(msg)).ReturnsAsync(dcObj);

            // Act
            await service.ProcessSyncUpRequest(msg, eventMsg, EventType.DCDataSync);

            // Assert
            var expectedData = JsonConvert.SerializeObject(dcObj);
            Assert.Equal(expectedData, eventMsg.Data);
            pushEventDataMock.Verify(x => x.PushData(It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task ProcessSyncUpRequest_UserDataSync_GetDataThrowsException()
        {
            // Arrange
            var service = GetService();
            var msg = "inputMessage";
            var eventMsg = new EventMessage();

            userEventDataMock.Setup(x => x.GetDataAsync(msg)).ThrowsAsync(new InvalidOperationException("Test exception"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ProcessSyncUpRequest(msg, eventMsg, EventType.UserDataSync));
        }
    }
}