using deloitte_top_core_framework.HttpClients.Interfaces;
using Moq;
using TopAzureFunctions.BL.Models;
using TopAzureFunctions.BL.Services;

namespace TopAzureFunctions.Tests.BL.Services
{
    public class ProcessExternalUsersTest
    {
        [Fact]
        public async Task ProcessExternalUsersInCIAM_CallsJobServicesWithCorrectModel()
        {
            // Arrange
            var jobServicesMock = new Mock<IJobServices>();
            var processExternalUsers = new ProcessExternalUsers(jobServicesMock.Object);
            var cIAMModel = new CIAMModel();

            jobServicesMock
                .Setup(x => x.ProcessCIAMEmail(cIAMModel))
                .Returns(Task.CompletedTask)
                .Verifiable();

            // Act
            await processExternalUsers.ProcessExternalUsersInCIAM(cIAMModel);

            // Assert
            jobServicesMock.Verify(x => x.ProcessCIAMEmail(cIAMModel), Times.Once);
        }

        [Fact]
        public async Task ProcessExternalUsersInCIAM_JobServicesThrows_ExceptionBubblesUp()
        {
            // Arrange
            var jobServicesMock = new Mock<IJobServices>();
            var processExternalUsers = new ProcessExternalUsers(jobServicesMock.Object);
            var cIAMModel = new CIAMModel();

            jobServicesMock
                .Setup(x => x.ProcessCIAMEmail(cIAMModel))
                .ThrowsAsync(new InvalidOperationException("Dependency threw!"));

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                processExternalUsers.ProcessExternalUsersInCIAM(cIAMModel));
        }
    }
}