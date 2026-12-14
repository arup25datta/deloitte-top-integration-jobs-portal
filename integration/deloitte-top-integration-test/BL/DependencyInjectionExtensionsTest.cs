using deloitte_top_integration.BL;
using deloitte_top_integration.BL.Facade;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Xunit;

namespace deloitte_top_integration_test.BL
{
    public class DependencyInjectionExtensionsTest
    {
        [Fact]
        public void AddBL_RegistersIAuditAnalyticsService()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IAuditAnalyticsService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(AuditAnalyticsService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersIOPMService()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IOPMService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(OPMService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersIFormApIntegService()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IFormApIntegService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(FormApIntegService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersIHoursCollectionService()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IHoursCollectionService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(HoursCollectionService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersILegalEntityService()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.ILegalEntityService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(LegalEntityDetailsService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersILegalEntityService_V2()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.V2.ILegalEntityService));

            Assert.NotNull(descriptor);
            Assert.Equal(typeof(deloitte_top_integration.BL.Services.V2.LegalEntityDetailsService), descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_RegistersAllServicesAsScoped()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var auditAnalyticsDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IAuditAnalyticsService));
            var opmDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IOPMService));
            var formApDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IFormApIntegService));
            var hoursCollectionDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IHoursCollectionService));
            var legalEntityDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.ILegalEntityService));
            var legalEntityV2Descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.V2.ILegalEntityService));

            Assert.NotNull(auditAnalyticsDescriptor);
            Assert.Equal(ServiceLifetime.Scoped, auditAnalyticsDescriptor.Lifetime);

            Assert.NotNull(opmDescriptor);
            Assert.Equal(ServiceLifetime.Scoped, opmDescriptor.Lifetime);

            Assert.NotNull(formApDescriptor);
            Assert.Equal(ServiceLifetime.Scoped, formApDescriptor.Lifetime);

            Assert.NotNull(hoursCollectionDescriptor);
            Assert.Equal(ServiceLifetime.Scoped, hoursCollectionDescriptor.Lifetime);

            Assert.NotNull(legalEntityDescriptor);
            Assert.Equal(ServiceLifetime.Scoped, legalEntityDescriptor.Lifetime);

            Assert.NotNull(legalEntityV2Descriptor);
            Assert.Equal(ServiceLifetime.Scoped, legalEntityV2Descriptor.Lifetime);
        }

        [Fact]
        public void AddBL_ReturnsServiceCollection()
        {
            var services = new ServiceCollection();

            var result = services.AddBL();

            Assert.NotNull(result);
            Assert.Same(services, result);
        }

        [Fact]
        public void AddBL_CanBeCalledMultipleTimes()
        {
            var services = new ServiceCollection();

            services.AddBL();
            services.AddBL();

            var count = services.Count(d => d.ServiceType == typeof(IAuditAnalyticsService));
            Assert.Equal(2, count);
        }

        [Fact]
        public void AddBL_WithNullServiceCollection_ThrowsArgumentNullException()
        {
            IServiceCollection services = null!;

            Assert.Throws<ArgumentNullException>(() => services.AddBL());
        }

        [Fact]
        public void AddCustomBadRequest_ConfiguresApiBehaviorOptions()
        {
            var services = new ServiceCollection();

            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            Assert.NotNull(options);
            Assert.NotNull(options.Value);
            Assert.NotNull(options.Value.InvalidModelStateResponseFactory);
        }

        [Fact]
        public void AddCustomBadRequest_ReturnsServiceCollection()
        {
            var services = new ServiceCollection();

            var result = services.AddCustomBadRequest();

            Assert.NotNull(result);
            Assert.Same(services, result);
        }

        [Fact]
        public void AddCustomBadRequest_WithNullServiceCollection_ThrowsArgumentNullException()
        {
            IServiceCollection services = null!;

            Assert.Throws<ArgumentNullException>(() => services.AddCustomBadRequest());
        }

        [Fact]
        public void AddCustomBadRequest_InvalidModelStateResponseFactory_ReturnsCustomBadRequest()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("testKey", "testError");

            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = "test-trace-id";

            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext);

            Assert.NotNull(result);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public void AddCustomBadRequest_InvalidModelStateResponseFactory_ReturnsBadRequestWithCorrectStatusCode()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);
        }

        [Fact]
        public void AddCustomBadRequest_InvalidModelStateResponseFactory_ReturnsCustomBadRequestWithCorrectContentTypes()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Contains("application / problem + json", result.ContentTypes);
            Assert.Contains("application / problem + xml", result.ContentTypes);
        }

        [Fact]
        public void AddCustomBadRequest_InvalidModelStateResponseFactory_WithMultipleErrors_ReturnsCustomBadRequest()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");
            modelState.AddModelError("field2", "error2");
            modelState.AddModelError("field3", "error3");

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.IsType<CustomBadRequest>(result.Value);
        }

        [Fact]
        public void AddCustomBadRequest_InvalidModelStateResponseFactory_WithEmptyModelState_ReturnsCustomBadRequest()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.IsType<CustomBadRequest>(result.Value);
        }

        [Fact]
        public void AddCustomBadRequest_CanBeCalledMultipleTimes()
        {
            var services = new ServiceCollection();

            services.AddCustomBadRequest();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            Assert.NotNull(options);
            Assert.NotNull(options.Value.InvalidModelStateResponseFactory);
        }

        [Fact]
        public void AddBL_AndAddCustomBadRequest_CanBeChained()
        {
            var services = new ServiceCollection();

            var result = services.AddBL().AddCustomBadRequest();

            Assert.NotNull(result);
            Assert.Same(services, result);

            var auditDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IAuditAnalyticsService));
            var optionsDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IConfigureOptions<ApiBehaviorOptions>));

            Assert.NotNull(auditDescriptor);
            Assert.NotNull(optionsDescriptor);
        }

        [Fact]
        public void AddBL_RegistersExactServiceCount()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var registeredServices = services.Where(d =>
                d.ServiceType == typeof(IAuditAnalyticsService) ||
                d.ServiceType == typeof(IOPMService) ||
                d.ServiceType == typeof(IFormApIntegService) ||
                d.ServiceType == typeof(IHoursCollectionService) ||
                d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.ILegalEntityService) ||
                d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.V2.ILegalEntityService)
            ).ToList();

            Assert.Equal(6, registeredServices.Count);
        }

        [Fact]
        public void AddBL_EachServiceRegisteredOnce()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var auditAnalyticsCount = services.Count(d => d.ServiceType == typeof(IAuditAnalyticsService));
            var opmCount = services.Count(d => d.ServiceType == typeof(IOPMService));
            var formApCount = services.Count(d => d.ServiceType == typeof(IFormApIntegService));
            var hoursCount = services.Count(d => d.ServiceType == typeof(IHoursCollectionService));
            var legalEntityCount = services.Count(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.ILegalEntityService));
            var legalEntityV2Count = services.Count(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.V2.ILegalEntityService));

            Assert.Equal(1, auditAnalyticsCount);
            Assert.Equal(1, opmCount);
            Assert.Equal(1, formApCount);
            Assert.Equal(1, hoursCount);
            Assert.Equal(1, legalEntityCount);
            Assert.Equal(1, legalEntityV2Count);
        }

        [Fact]
        public void AddBL_ServicesHaveCorrectImplementationTypes()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var auditAnalyticsDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IAuditAnalyticsService));
            var opmDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IOPMService));
            var formApDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IFormApIntegService));
            var hoursCollectionDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(IHoursCollectionService));
            var legalEntityDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.ILegalEntityService));
            var legalEntityV2Descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(deloitte_top_integration.BL.Interfaces.V2.ILegalEntityService));

            Assert.NotNull(auditAnalyticsDescriptor);
            Assert.Equal(typeof(AuditAnalyticsService), auditAnalyticsDescriptor!.ImplementationType);

            Assert.NotNull(opmDescriptor);
            Assert.Equal(typeof(OPMService), opmDescriptor!.ImplementationType);

            Assert.NotNull(formApDescriptor);
            Assert.Equal(typeof(FormApIntegService), formApDescriptor!.ImplementationType);

            Assert.NotNull(hoursCollectionDescriptor);
            Assert.Equal(typeof(HoursCollectionService), hoursCollectionDescriptor!.ImplementationType);

            Assert.NotNull(legalEntityDescriptor);
            Assert.Equal(typeof(LegalEntityDetailsService), legalEntityDescriptor!.ImplementationType);

            Assert.NotNull(legalEntityV2Descriptor);
            Assert.Equal(typeof(deloitte_top_integration.BL.Services.V2.LegalEntityDetailsService), legalEntityV2Descriptor!.ImplementationType);
        }

        [Fact]
        public void AddCustomBadRequest_CustomBadRequestHasCorrectTitle()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;
            var customBadRequest = result!.Value as CustomBadRequest;

            Assert.NotNull(customBadRequest);
            Assert.Equal("Invalid arguments to the API", customBadRequest!.Title);
            Assert.Equal("The inputs supplied to the API are invalid", customBadRequest.Detail);
            Assert.Equal(400, customBadRequest.Status);
        }

        [Fact]
        public void AddCustomBadRequest_CustomBadRequestHasTraceIdentifier()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");

            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = "test-trace-123";
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;
            var customBadRequest = result!.Value as CustomBadRequest;

            Assert.NotNull(customBadRequest);
            Assert.Equal("test-trace-123", customBadRequest!.Type);
        }

        [Fact]
        public void AddCustomBadRequest_CustomBadRequestContainsErrors()
        {
            var services = new ServiceCollection();
            services.AddCustomBadRequest();

            var serviceProvider = services.BuildServiceProvider();
            var options = serviceProvider.GetService<IOptions<ApiBehaviorOptions>>();

            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "error1");
            modelState.AddModelError("field2", "error2");

            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );

            var result = options!.Value.InvalidModelStateResponseFactory(actionContext) as BadRequestObjectResult;
            var customBadRequest = result!.Value as CustomBadRequest;

            Assert.NotNull(customBadRequest);
            Assert.Equal(2, customBadRequest!.Errors.Count);
            Assert.True(customBadRequest.Errors.ContainsKey("field1"));
            Assert.True(customBadRequest.Errors.ContainsKey("field2"));
        }

        [Fact]
        public void AddBL_EmptyServiceCollection_AddsExactlySixServices()
        {
            var services = new ServiceCollection();
            var initialCount = services.Count;

            services.AddBL();

            Assert.Equal(initialCount + 6, services.Count);
        }

        [Fact]
        public void AddBL_DoesNotRegisterSameServiceTwiceWhenCalledOnce()
        {
            var services = new ServiceCollection();

            services.AddBL();

            var allDescriptors = services.ToList();
            var serviceTypes = allDescriptors.Select(d => d.ServiceType).ToList();

            var auditAnalyticsCount = serviceTypes.Count(t => t == typeof(IAuditAnalyticsService));
            var opmCount = serviceTypes.Count(t => t == typeof(IOPMService));

            Assert.Equal(1, auditAnalyticsCount);
            Assert.Equal(1, opmCount);
        }
    }
}
