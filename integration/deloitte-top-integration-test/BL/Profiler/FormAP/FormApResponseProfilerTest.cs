using Deloitte.Core.Mapper;
using Deloitte.Core.Mapper.Extensions;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_integration.BL.Models.DTO.Response.FormAp;
using deloitte_top_integration.BL.Profiler.FormAP;
using Xunit;

namespace deloitte_top_integration_test.BL.Profiler.FormAP
{
    public class FormApResponseProfilerTest
    {
        private readonly IMapper _mapper;

        public FormApResponseProfilerTest()
        {
            var result = new MapperBuilder()
                .AddProfile<FormApResponseProfiler>()
                .Build();
            _mapper = result.Mapper;
        }

        [Fact]
        public void FormApResponseProfiler_CanBeInstantiated()
        {
            var profiler = new FormApResponseProfiler();

            Assert.NotNull(profiler);
        }

        [Fact]
        public void FormApResponseProfiler_Configuration_IsValid()
        {
            var result = new MapperBuilder()
                .AddProfile<FormApResponseProfiler>()
                .Build();

            result.AssertConfigurationIsValid();
        }

        [Fact]
        public void FormApResponseProfiler_MapsProfileTeamResponseToDto()
        {
            var source = new ProfileTeamResponse
            {
                GlobalPersonId = 12345,
                RoleGlobalId = 1,
                FirstName = "John",
                LastName = "Doe",
                PreferredFullName = "John Doe",
                Email = "john.doe@example.com"
            };

            var result = _mapper.Get<ProfileTeamResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("12345", result.GlobalPersonId);
            Assert.Equal(source.RoleGlobalId, result.RoleGlobalId);
            Assert.Equal(source.FirstName, result.FirstName);
            Assert.Equal(source.LastName, result.LastName);
            Assert.Equal(source.PreferredFullName, result.PreferredFullName);
            Assert.Equal(source.Email, result.Email);
        }

        [Fact]
        public void FormApResponseProfiler_MapsInitiatorResponseToDto()
        {
            var source = new InitiatorResponse
            {
                GlobalPersonId = 67890,
                FirstName = "Jane",
                LastName = "Smith",
                PreferredFullName = "Jane Smith",
                Email = "jane.smith@example.com"
            };

            var result = _mapper.Get<InitiatorResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("67890", result.GlobalPersonId);
            Assert.Equal(source.FirstName, result.FirstName);
            Assert.Equal(source.LastName, result.LastName);
            Assert.Equal(source.PreferredFullName, result.PreferredFullName);
            Assert.Equal(source.Email, result.Email);
        }

        [Fact]
        public void FormApResponseProfiler_MapsFormApResponseToDto()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-123",
                CIK = "0001234567",
                ClientName = "Test Client",
                IssuerName = "Test Issuer",
                CountryCode = "US",
                IsProfileEligible = true,
                FiscalYearEnd = "2024-12-31",
                ApprovalDuedate = "2024-06-30",
                DeliverableReleaseDate = "2024-07-01",
                Initiator = new InitiatorResponse
                {
                    GlobalPersonId = 111,
                    FirstName = "Admin",
                    LastName = "User",
                    PreferredFullName = "Admin User",
                    Email = "admin@example.com"
                },
                ProfileTeamMembers = new List<ProfileTeamResponse>
                {
                    new ProfileTeamResponse
                    {
                        GlobalPersonId = 222,
                        RoleGlobalId = 1,
                        FirstName = "Team",
                        LastName = "Member",
                        PreferredFullName = "Team Member",
                        Email = "team@example.com"
                    }
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(source.ProfileNumber, result.ProfileNumber);
            Assert.Equal(source.CIK, result.CIK);
            Assert.Equal(source.ClientName, result.ClientName);
            Assert.Equal(source.IssuerName, result.IssuerName);
            Assert.Equal(source.CountryCode, result.CountryCode);
            Assert.Equal(source.IsProfileEligible, result.IsProfileEligible);
            Assert.Equal(source.FiscalYearEnd, result.FiscalYearEnd);
            Assert.Equal(source.ApprovalDuedate, result.ApprovalDuedate);
            Assert.Equal(source.DeliverableReleaseDate, result.DeliverableReleaseDate);

            Assert.NotNull(result.Initiator);
            Assert.Equal("111", result.Initiator.GlobalPersonId);
            Assert.Equal(source.Initiator.FirstName, result.Initiator.FirstName);

            Assert.NotNull(result.ProfileTeamMembers);
            Assert.Single(result.ProfileTeamMembers);
            Assert.Equal("222", result.ProfileTeamMembers[0].GlobalPersonId);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithNullInitiator()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-456",
                Initiator = null!
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(source.ProfileNumber, result.ProfileNumber);
            Assert.Null(result.Initiator);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithNullProfileTeamMembers()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-789",
                ProfileTeamMembers = null!
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(source.ProfileNumber, result.ProfileNumber);
            Assert.Empty(result.ProfileTeamMembers);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithEmptyProfileTeamMembers()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-101",
                ProfileTeamMembers = new List<ProfileTeamResponse>()
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.NotNull(result.ProfileTeamMembers);
            Assert.Empty(result.ProfileTeamMembers);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithMultipleTeamMembers()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-202",
                ProfileTeamMembers = new List<ProfileTeamResponse>
                {
                    new ProfileTeamResponse { GlobalPersonId = 1, RoleGlobalId = 1, FirstName = "First" },
                    new ProfileTeamResponse { GlobalPersonId = 2, RoleGlobalId = 2, FirstName = "Second" },
                    new ProfileTeamResponse { GlobalPersonId = 3, RoleGlobalId = 3, FirstName = "Third" }
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.NotNull(result.ProfileTeamMembers);
            Assert.Equal(3, result.ProfileTeamMembers.Count);
            Assert.Equal("1", result.ProfileTeamMembers[0].GlobalPersonId);
            Assert.Equal("2", result.ProfileTeamMembers[1].GlobalPersonId);
            Assert.Equal("3", result.ProfileTeamMembers[2].GlobalPersonId);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithNullableDeliverableReleaseDate_WhenNull()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-303",
                DeliverableReleaseDate = null
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Null(result.DeliverableReleaseDate);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithNullableDeliverableReleaseDate_WhenHasValue()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-404",
                DeliverableReleaseDate = "2024-08-15"
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("2024-08-15", result.DeliverableReleaseDate);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void FormApResponseProfiler_MapsWithEmptyStringValues(string emptyValue)
        {
            var source = new FormApResponse
            {
                ProfileNumber = emptyValue,
                ClientName = emptyValue,
                IssuerName = emptyValue
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(emptyValue, result.ProfileNumber);
            Assert.Equal(emptyValue, result.ClientName);
            Assert.Equal(emptyValue, result.IssuerName);
        }

        [Fact]
        public void FormApResponseProfiler_MapsWithSpecialCharacters()
        {
            var source = new FormApResponse
            {
                ClientName = "O'Reilly & Associates",
                IssuerName = "Société Générale",
                Initiator = new InitiatorResponse
                {
                    GlobalPersonId = 999,
                    FirstName = "François",
                    Email = "test+user@example.com"
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("O'Reilly & Associates", result.ClientName);
            Assert.Equal("Société Générale", result.IssuerName);
            Assert.Equal("François", result.Initiator.FirstName);
            Assert.Equal("test+user@example.com", result.Initiator.Email);
        }

        [Fact]
        public void FormApResponseProfiler_ValidatesInitiatorResponseDto_AllProperties()
        {
            var source = new InitiatorResponse
            {
                GlobalPersonId = 12345,
                FirstName = "John",
                LastName = "Doe",
                PreferredFullName = "John Doe",
                Email = "john.doe@example.com"
            };

            var result = _mapper.Get<InitiatorResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("12345", result.GlobalPersonId);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("Doe", result.LastName);
            Assert.Equal("John Doe", result.PreferredFullName);
            Assert.Equal("john.doe@example.com", result.Email);
            Assert.IsType<InitiatorResponseDto>(result);
        }

        [Fact]
        public void FormApResponseProfiler_ValidatesProfileTeamResponseDto_AllProperties()
        {
            var source = new ProfileTeamResponse
            {
                GlobalPersonId = 98765,
                RoleGlobalId = 5,
                FirstName = "Jane",
                LastName = "Smith",
                PreferredFullName = "Jane Smith",
                Email = "jane.smith@example.com"
            };

            var result = _mapper.Get<ProfileTeamResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("98765", result.GlobalPersonId);
            Assert.Equal(5, result.RoleGlobalId);
            Assert.Equal("Jane", result.FirstName);
            Assert.Equal("Smith", result.LastName);
            Assert.Equal("Jane Smith", result.PreferredFullName);
            Assert.Equal("jane.smith@example.com", result.Email);
            Assert.IsType<ProfileTeamResponseDto>(result);
        }

        [Fact]
        public void FormApResponseProfiler_ValidatesFormApResponseDto_InheritanceAndAllProperties()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "PROF-999",
                CIK = "0009999999",
                ClientName = "Test Corp",
                IssuerName = "Test Issuer Corp",
                CountryCode = "GB",
                IsProfileEligible = true,
                FiscalYearEnd = "2024-12-31",
                ApprovalDuedate = "2024-06-15",
                DeliverableReleaseDate = "2024-07-20",
                Initiator = new InitiatorResponse
                {
                    GlobalPersonId = 555,
                    FirstName = "Admin",
                    LastName = "User",
                    PreferredFullName = "Admin User",
                    Email = "admin@example.com"
                },
                ProfileTeamMembers = new List<ProfileTeamResponse>
                {
                    new ProfileTeamResponse
                    {
                        GlobalPersonId = 111,
                        RoleGlobalId = 1,
                        FirstName = "Member1",
                        LastName = "Last1",
                        PreferredFullName = "Member1 Last1",
                        Email = "member1@example.com"
                    },
                    new ProfileTeamResponse
                    {
                        GlobalPersonId = 222,
                        RoleGlobalId = 2,
                        FirstName = "Member2",
                        LastName = "Last2",
                        PreferredFullName = "Member2 Last2",
                        Email = "member2@example.com"
                    }
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.IsType<FormApResponseDto>(result);
            Assert.IsAssignableFrom<ProfileInformationModelDto>(result);

            Assert.Equal("PROF-999", result.ProfileNumber);
            Assert.Equal("0009999999", result.CIK);
            Assert.Equal("Test Corp", result.ClientName);
            Assert.Equal("Test Issuer Corp", result.IssuerName);
            Assert.Equal("GB", result.CountryCode);
            Assert.True(result.IsProfileEligible);
            Assert.Equal("2024-12-31", result.FiscalYearEnd);
            Assert.Equal("2024-06-15", result.ApprovalDuedate);
            Assert.Equal("2024-07-20", result.DeliverableReleaseDate);

            Assert.NotNull(result.Initiator);
            Assert.IsType<InitiatorResponseDto>(result.Initiator);
            Assert.Equal("555", result.Initiator.GlobalPersonId);
            Assert.Equal("Admin", result.Initiator.FirstName);
            Assert.Equal("User", result.Initiator.LastName);
            Assert.Equal("Admin User", result.Initiator.PreferredFullName);
            Assert.Equal("admin@example.com", result.Initiator.Email);

            Assert.NotNull(result.ProfileTeamMembers);
            Assert.Equal(2, result.ProfileTeamMembers.Count);
            Assert.All(result.ProfileTeamMembers, member => Assert.IsType<ProfileTeamResponseDto>(member));
            Assert.Equal("111", result.ProfileTeamMembers[0].GlobalPersonId);
            Assert.Equal(1, result.ProfileTeamMembers[0].RoleGlobalId);
            Assert.Equal("222", result.ProfileTeamMembers[1].GlobalPersonId);
            Assert.Equal(2, result.ProfileTeamMembers[1].RoleGlobalId);
        }

        [Theory]
        [InlineData("", "")]
        [InlineData("   ", "   ")]
        public void FormApResponseProfiler_HandlesEdgeCases_ForStringProperties(string input, string expected)
        {
            var source = new FormApResponse
            {
                ProfileNumber = input,
                ClientName = input,
                Initiator = new InitiatorResponse
                {
                    FirstName = input,
                    Email = input
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal(expected, result.ProfileNumber);
            Assert.Equal(expected, result.ClientName);
            Assert.Equal(expected, result.Initiator.FirstName);
            Assert.Equal(expected, result.Initiator.Email);
        }

        [Fact]
        public void FormApResponseProfiler_HandlesNull_ForStringProperties()
        {
            var source = new FormApResponse
            {
                ProfileNumber = null!,
                ClientName = null!,
                Initiator = new InitiatorResponse
                {
                    FirstName = null!,
                    Email = null!
                }
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Null(result.ProfileNumber);
            Assert.Null(result.ClientName);
            Assert.Null(result.Initiator.FirstName);
            Assert.Null(result.Initiator.Email);
        }

        [Fact]
        public void FormApResponseProfiler_InitiatorResponseDto_HandlesEmptyAndWhitespaceValues()
        {
            var source = new InitiatorResponse
            {
                GlobalPersonId = 0,
                FirstName = "",
                LastName = "   ",
                PreferredFullName = "",
                Email = "   "
            };

            var result = _mapper.Get<InitiatorResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("0", result.GlobalPersonId);
            Assert.Equal("", result.FirstName);
            Assert.Equal("   ", result.LastName);
            Assert.Equal("", result.PreferredFullName);
            Assert.Equal("   ", result.Email);
        }

        [Fact]
        public void FormApResponseProfiler_ValidatesProfileInformationModelDto_BaseProperties()
        {
            var source = new FormApResponse
            {
                ProfileNumber = "BASE-001",
                CIK = "0001111111",
                ClientName = "Base Client",
                IssuerName = "Base Issuer",
                CountryCode = "US",
                IsProfileEligible = false,
                FiscalYearEnd = "2024-03-31",
                ApprovalDuedate = "2024-01-15",
                DeliverableReleaseDate = null,
                ProfileTeamMembers = new List<ProfileTeamResponse>()
            };

            var result = _mapper.Get<FormApResponseDto>(source);

            Assert.NotNull(result);
            Assert.Equal("BASE-001", result.ProfileNumber);
            Assert.Equal("0001111111", result.CIK);
            Assert.Equal("Base Client", result.ClientName);
            Assert.Equal("Base Issuer", result.IssuerName);
            Assert.Equal("US", result.CountryCode);
            Assert.False(result.IsProfileEligible);
            Assert.Equal("2024-03-31", result.FiscalYearEnd);
            Assert.Equal("2024-01-15", result.ApprovalDuedate);
            Assert.Null(result.DeliverableReleaseDate);
            Assert.NotNull(result.ProfileTeamMembers);
            Assert.Empty(result.ProfileTeamMembers);
        }
    }
}
