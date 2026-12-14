using deloitte_top_core_framework.HttpClients.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TopAzureFunctions.BL.Models;

namespace TopAzureFunctions.Functions
{

    public class FunctionBlobTrigger
    {

        private readonly IPCAOBUpload _fileUploadService;
        private readonly ILogger<FunctionBlobTrigger> _logger;
        public FunctionBlobTrigger(IPCAOBUpload fileUploadService, ILogger<FunctionBlobTrigger> logger)
        {
            _fileUploadService = fileUploadService;          
            _logger = logger; 
        }
        [Function("pcaobFilesBlobTrigger")]
        public async Task Run([BlobTrigger("pcaob-files/{name}", Connection = "AzureWebJobsStorage")] string pcaobCSV, string name, FunctionContext context)
        {
            var logger = context.GetLogger("pcaobFileBlobTrigger");
            logger.LogInformation($"File Name : {name}, File Content : {pcaobCSV}");
            await _fileUploadService.ProcessPCAOBFile(name);
        }
    }
}
