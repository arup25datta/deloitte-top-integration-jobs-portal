using Deloitte.Core.Mapper;
using Deloitte.Core.Mapper.Extensions;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;
using deloitte_top_integration.BL.Profiler.OPM;
using Xunit;

namespace deloitte_top_integration_test.BL.Profiler.OPM
{
    public class GlobalPersonIdProfilerTest
    {
        private readonly IMapper _mapper;

        public GlobalPersonIdProfilerTest()
        {
            var result = new MapperBuilder()
                .AddProfile<GlobalPersonIdProfiler>()
                .Build();
            _mapper = result.Mapper;
        }

        [Fact]
        public void GlobalPersonIdProfiler_CanBeInstantiated()
        {
            var profiler = new GlobalPersonIdProfiler();

            Assert.NotNull(profiler);
        }

        [Fact]
        public void GlobalPersonIdProfiler_Configuration_IsValid()
        {
            var result = new MapperBuilder()
                .AddProfile<GlobalPersonIdProfiler>()
                .Build();

            result.AssertConfigurationIsValid();
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsGlobalPersonIdResponseToDto()
        {
            var source = new GlobalPersonIdResponse
            {
                CountryCode = "US",
                CountryDesc = "United States",
                FirstName = "John",
                LastName = "Doe",
                PreferredFullName = "John Doe",
                EmployeeAlias = "jdoe",
                Email = "john.doe@example.com",
                JobTitle = "Software Engineer",
                OfficeDesc = "New York Office",
                GlobalPersonId = "12345"
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(source.CountryCode, result.CountryCode);
            Assert.Equal(source.CountryDesc, result.CountryDesc);
            Assert.Equal(source.FirstName, result.FirstName);
            Assert.Equal(source.LastName, result.LastName);
            Assert.Equal(source.PreferredFullName, result.PreferredFullName);
            Assert.Equal(source.EmployeeAlias, result.EmployeeAlias);
            Assert.Equal(source.Email, result.Email);
            Assert.Equal(source.JobTitle, result.JobTitle);
            Assert.Equal(source.OfficeDesc, result.OfficeDesc);
            Assert.Equal(source.GlobalPersonId, result.GlobalPersonId);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsWithNullValues()
        {
            var source = new GlobalPersonIdResponse
            {
                CountryCode = null!,
                CountryDesc = null!,
                FirstName = null!,
                LastName = null!,
                PreferredFullName = null!,
                EmployeeAlias = null!,
                Email = null!,
                JobTitle = null!,
                OfficeDesc = null!,
                GlobalPersonId = null!
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Null(result.CountryCode);
            Assert.Null(result.CountryDesc);
            Assert.Null(result.FirstName);
            Assert.Null(result.LastName);
            Assert.Null(result.PreferredFullName);
            Assert.Null(result.EmployeeAlias);
            Assert.Null(result.Email);
            Assert.Null(result.JobTitle);
            Assert.Null(result.OfficeDesc);
            Assert.Null(result.GlobalPersonId);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void GlobalPersonIdProfiler_MapsWithEmptyStringValues(string emptyValue)
        {
            var source = new GlobalPersonIdResponse
            {
                CountryCode = emptyValue,
                FirstName = emptyValue,
                LastName = emptyValue,
                Email = emptyValue,
                GlobalPersonId = emptyValue
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(emptyValue, result.CountryCode);
            Assert.Equal(emptyValue, result.FirstName);
            Assert.Equal(emptyValue, result.LastName);
            Assert.Equal(emptyValue, result.Email);
            Assert.Equal(emptyValue, result.GlobalPersonId);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsWithSpecialCharacters()
        {
            var source = new GlobalPersonIdResponse
            {
                CountryCode = "FR",
                CountryDesc = "République Française",
                FirstName = "François",
                LastName = "O'Brien",
                PreferredFullName = "François O'Brien",
                Email = "francois.obrien+test@example.com",
                OfficeDesc = "Paris - La Défense"
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("FR", result.CountryCode);
            Assert.Equal("République Française", result.CountryDesc);
            Assert.Equal("François", result.FirstName);
            Assert.Equal("O'Brien", result.LastName);
            Assert.Equal("François O'Brien", result.PreferredFullName);
            Assert.Equal("francois.obrien+test@example.com", result.Email);
            Assert.Equal("Paris - La Défense", result.OfficeDesc);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsList_OfGlobalPersonIdResponses()
        {
            var sources = new List<GlobalPersonIdResponse>
            {
                new GlobalPersonIdResponse
                {
                    GlobalPersonId = "111",
                    FirstName = "Alice",
                    Email = "alice@example.com"
                },
                new GlobalPersonIdResponse
                {
                    GlobalPersonId = "222",
                    FirstName = "Bob",
                    Email = "bob@example.com"
                },
                new GlobalPersonIdResponse
                {
                    GlobalPersonId = "333",
                    FirstName = "Charlie",
                    Email = "charlie@example.com"
                }
            };

            var results = _mapper.Get<List<GlobalPersonIdResponseDto>>(sources);

            Assert.NotNull(results);
            Assert.Equal(3, results.Count);
            Assert.Equal("111", results[0].GlobalPersonId);
            Assert.Equal("222", results[1].GlobalPersonId);
            Assert.Equal("333", results[2].GlobalPersonId);
            Assert.Equal("Alice", results[0].FirstName);
            Assert.Equal("Bob", results[1].FirstName);
            Assert.Equal("Charlie", results[2].FirstName);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsWithLongValues()
        {
            var longString = new string('A', 500);
            var source = new GlobalPersonIdResponse
            {
                FirstName = longString,
                LastName = longString,
                Email = longString,
                JobTitle = longString
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(longString, result.FirstName);
            Assert.Equal(longString, result.LastName);
            Assert.Equal(longString, result.Email);
            Assert.Equal(longString, result.JobTitle);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsPartiallyPopulatedSource()
        {
            var source = new GlobalPersonIdResponse
            {
                GlobalPersonId = "99999",
                FirstName = "John",
                Email = "john@example.com"
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("99999", result.GlobalPersonId);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("john@example.com", result.Email);
            Assert.Equal(string.Empty, result.LastName);
            Assert.Equal(string.Empty, result.CountryCode);
            Assert.Equal(string.Empty, result.JobTitle);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsVariousCountryCodes()
        {
            var testCases = new List<(string code, string desc)>
            {
                ("US", "United States"),
                ("CA", "Canada"),
                ("GB", "United Kingdom"),
                ("DE", "Germany"),
                ("JP", "Japan"),
                ("AU", "Australia")
            };

            foreach (var (code, desc) in testCases)
            {
                var source = new GlobalPersonIdResponse
                {
                    CountryCode = code,
                    CountryDesc = desc
                };

                var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

                Assert.Equal(code, result.CountryCode);
                Assert.Equal(desc, result.CountryDesc);
            }
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsVariousJobTitles()
        {
            var jobTitles = new[]
            {
                "Senior Software Engineer",
                "Project Manager",
                "Data Analyst",
                "UX Designer",
                "DevOps Engineer"
            };

            foreach (var jobTitle in jobTitles)
            {
                var source = new GlobalPersonIdResponse { JobTitle = jobTitle };
                var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

                Assert.Equal(jobTitle, result.JobTitle);
            }
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsEmployeeAlias_WithVariousFormats()
        {
            var aliases = new[] { "jdoe", "j.doe", "johndoe", "jdoe123", "john_doe" };

            foreach (var alias in aliases)
            {
                var source = new GlobalPersonIdResponse { EmployeeAlias = alias };
                var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

                Assert.Equal(alias, result.EmployeeAlias);
            }
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsEmail_WithVariousFormats()
        {
            var emails = new[]
            {
                "simple@example.com",
                "first.last@example.com",
                "user+tag@example.com",
                "user_name@sub.domain.example.com"
            };

            foreach (var email in emails)
            {
                var source = new GlobalPersonIdResponse { Email = email };
                var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

                Assert.Equal(email, result.Email);
            }
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsEmptyList()
        {
            var sources = new List<GlobalPersonIdResponse>();

            var results = _mapper.Get<List<GlobalPersonIdResponseDto>>(sources);

            Assert.NotNull(results);
            Assert.Empty(results);
        }

        [Fact]
        public void GlobalPersonIdProfiler_MapsCompleteEmployeeRecord()
        {
            var source = new GlobalPersonIdResponse
            {
                CountryCode = "IN",
                CountryDesc = "India",
                FirstName = "Rajesh",
                LastName = "Kumar",
                PreferredFullName = "Rajesh Kumar",
                EmployeeAlias = "rkumar",
                Email = "rajesh.kumar@example.com",
                JobTitle = "Senior Consultant",
                OfficeDesc = "Hyderabad Technology Center",
                GlobalPersonId = "IND-54321"
            };

            var result = _mapper.Get<GlobalPersonIdResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("IN", result.CountryCode);
            Assert.Equal("India", result.CountryDesc);
            Assert.Equal("Rajesh", result.FirstName);
            Assert.Equal("Kumar", result.LastName);
            Assert.Equal("Rajesh Kumar", result.PreferredFullName);
            Assert.Equal("rkumar", result.EmployeeAlias);
            Assert.Equal("rajesh.kumar@example.com", result.Email);
            Assert.Equal("Senior Consultant", result.JobTitle);
            Assert.Equal("Hyderabad Technology Center", result.OfficeDesc);
            Assert.Equal("IND-54321", result.GlobalPersonId);
        }
    }
}
