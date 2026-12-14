using deloitte_top_integration.BL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class CustomBadRequestTest
    {
        private ActionContext CreateActionContext(ModelStateDictionary modelState = null!)
        {
            modelState ??= new ModelStateDictionary();
            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = "test-trace-id";

            return new ActionContext(
                httpContext,
                new RouteData(),
                new ActionDescriptor(),
                modelState
            );
        }

        [Fact]
        public void CustomBadRequest_CanBeInstantiated()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest);
        }

        [Fact]
        public void CustomBadRequest_InheritsFromValidationProblemDetails()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.IsAssignableFrom<ValidationProblemDetails>(customBadRequest);
        }

        [Fact]
        public void CustomBadRequest_SetsTitle()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal("Invalid arguments to the API", customBadRequest.Title);
        }

        [Fact]
        public void CustomBadRequest_SetsDetail()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal("The inputs supplied to the API are invalid", customBadRequest.Detail);
        }

        [Fact]
        public void CustomBadRequest_SetsStatus()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal(400, customBadRequest.Status);
        }

        [Fact]
        public void CustomBadRequest_SetsType_FromTraceIdentifier()
        {
            var modelState = new ModelStateDictionary();
            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = "custom-trace-123";
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal("custom-trace-123", customBadRequest.Type);
        }

        [Fact]
        public void CustomBadRequest_WithEmptyModelState_HasEmptyErrors()
        {
            var actionContext = CreateActionContext(new ModelStateDictionary());

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Empty(customBadRequest.Errors);
        }

        [Fact]
        public void CustomBadRequest_WithSingleError_AddsToErrors()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "Error message 1");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Single(customBadRequest.Errors);
            Assert.True(customBadRequest.Errors.ContainsKey("field1"));
            Assert.Single(customBadRequest.Errors["field1"]);
            Assert.Equal("Error message 1 The input was not valid.", customBadRequest.Errors["field1"][0]);
        }

        [Fact]
        public void CustomBadRequest_WithMultipleErrorsOnSameField_AddsAllToErrors()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "Error 1");
            modelState.AddModelError("field1", "Error 2");
            modelState.AddModelError("field1", "Error 3");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Single(customBadRequest.Errors);
            Assert.True(customBadRequest.Errors.ContainsKey("field1"));
            Assert.Equal(3, customBadRequest.Errors["field1"].Length);
            Assert.Equal(
                new[]
                {
                    "Error 1 The input was not valid.",
                    "Error 2 The input was not valid.",
                    "Error 3 The input was not valid."
                },
                customBadRequest.Errors["field1"]);
        }

        [Fact]
        public void CustomBadRequest_WithMultipleFieldErrors_AddsAllFields()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "Error 1");
            modelState.AddModelError("field2", "Error 2");
            modelState.AddModelError("field3", "Error 3");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Equal(3, customBadRequest.Errors.Count);
            Assert.True(customBadRequest.Errors.ContainsKey("field1"));
            Assert.True(customBadRequest.Errors.ContainsKey("field2"));
            Assert.True(customBadRequest.Errors.ContainsKey("field3"));
        }

        [Fact]
        public void CustomBadRequest_WithNullErrorCollection_DoesNotAddToErrors()
        {
            var modelState = new ModelStateDictionary();
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Empty(customBadRequest.Errors);
        }

        [Fact]
        public void CustomBadRequest_ErrorMessages_IncludeOriginalMessageAndStandardText()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "Original error message 1");
            modelState.AddModelError("field2", "Original error message 2");
            modelState.AddModelError("field3", "Original error message 3");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal("Original error message 1 The input was not valid.", customBadRequest.Errors["field1"][0]);
            Assert.Equal("Original error message 2 The input was not valid.", customBadRequest.Errors["field2"][0]);
            Assert.Equal("Original error message 3 The input was not valid.", customBadRequest.Errors["field3"][0]);
        }

        [Fact]
        public void CustomBadRequest_WithComplexFieldNames()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("User.FirstName", "Error");
            modelState.AddModelError("User.Address.Street", "Error");
            modelState.AddModelError("Items[0].Name", "Error");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.True(customBadRequest.Errors.ContainsKey("User.FirstName"));
            Assert.True(customBadRequest.Errors.ContainsKey("User.Address.Street"));
            Assert.True(customBadRequest.Errors.ContainsKey("Items[0].Name"));
        }

        [Fact]
        public void CustomBadRequest_WithEmptyFieldName()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("", "General error");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.True(customBadRequest.Errors.ContainsKey(""));
            Assert.Single(customBadRequest.Errors[""]);
        }

        [Fact]
        public void CustomBadRequest_WithSpecialCharactersInFieldName()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field-with-dash", "Error");
            modelState.AddModelError("field_with_underscore", "Error");
            modelState.AddModelError("field.with.dots", "Error");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.True(customBadRequest.Errors.ContainsKey("field-with-dash"));
            Assert.True(customBadRequest.Errors.ContainsKey("field_with_underscore"));
            Assert.True(customBadRequest.Errors.ContainsKey("field.with.dots"));
        }

        [Fact]
        public void CustomBadRequest_MixedSingleAndMultipleErrors()
        {
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("field1", "Error");
            modelState.AddModelError("field2", "Error 1");
            modelState.AddModelError("field2", "Error 2");
            modelState.AddModelError("field3", "Error");
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal(3, customBadRequest.Errors.Count);
            Assert.Single(customBadRequest.Errors["field1"]);
            Assert.Equal(2, customBadRequest.Errors["field2"].Length);
            Assert.Single(customBadRequest.Errors["field3"]);
        }

        [Fact]
        public void CustomBadRequest_WithManyErrors()
        {
            var modelState = new ModelStateDictionary();
            for (int i = 0; i < 100; i++)
            {
                modelState.AddModelError($"field{i}", $"Error {i}");
            }
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal(100, customBadRequest.Errors.Count);
        }

        [Fact]
        public void CustomBadRequest_WithMultipleErrorsPerField()
        {
            var modelState = new ModelStateDictionary();
            for (int i = 0; i < 10; i++)
            {
                modelState.AddModelError("field", $"Error {i}");
            }
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Single(customBadRequest.Errors);
            Assert.Equal(10, customBadRequest.Errors["field"].Length);
        }

        [Fact]
        public void CustomBadRequest_TraceIdentifier_CanBeEmpty()
        {
            var modelState = new ModelStateDictionary();
            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = "";
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.Equal("", customBadRequest.Type);
        }

        [Fact]
        public void CustomBadRequest_TraceIdentifier_CanBeNull()
        {
            var modelState = new ModelStateDictionary();
            var httpContext = new DefaultHttpContext();
            httpContext.TraceIdentifier = null!;
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Type);
        }

        [Fact]
        public void CustomBadRequest_PreservesAllBaseProperties()
        {
            var actionContext = CreateActionContext();

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
            Assert.Equal("Invalid arguments to the API", customBadRequest.Title);
            Assert.Equal("The inputs supplied to the API are invalid", customBadRequest.Detail);
            Assert.Equal(400, customBadRequest.Status);
            Assert.Equal("test-trace-id", customBadRequest.Type);
        }

        [Fact]
        public void CustomBadRequest_ErrorsIsNotNull_EvenWithEmptyModelState()
        {
            var actionContext = CreateActionContext(new ModelStateDictionary());

            var customBadRequest = new CustomBadRequest(actionContext);

            Assert.NotNull(customBadRequest.Errors);
        }

        [Theory]
        [InlineData("field1", 1)]
        [InlineData("field2", 5)]
        [InlineData("field3", 10)]
        public void CustomBadRequest_WithVariousErrorCounts(string fieldName, int errorCount)
        {
            var modelState = new ModelStateDictionary();
            for (int i = 0; i < errorCount; i++)
            {
                modelState.AddModelError(fieldName, $"Error {i}");
            }
            var actionContext = CreateActionContext(modelState);

            var customBadRequest = new CustomBadRequest(actionContext);

            if (errorCount == 1)
            {
                Assert.Single(customBadRequest.Errors[fieldName]);
            }
            else
            {
                Assert.Equal(errorCount, customBadRequest.Errors[fieldName].Length);
            }
        }
    }
}
