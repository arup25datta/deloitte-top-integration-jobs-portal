using deloitte_top_core_framework.Caching.Interfaces;
using deloitte_top_core_framework.Caching.Models;
using deloitte_top_portal.Infrastructure.Services;
using System.Text;

namespace deloitte_top_portal_tests.Infrastructure.Services
{
    public class LoggedOutSessionsTests
    {
        private ICacheService _cacheService;
        private ILogger<LoggedOutSessions> _logger;

        private readonly LoggedOutSessions _loggedOutSessions;

        public LoggedOutSessionsTests()
        {
            _cacheService = Substitute.For<ICacheService>();
            _logger = Substitute.For<ILogger<LoggedOutSessions>>();

            _loggedOutSessions = new LoggedOutSessions(
                _cacheService,
                _logger);
        }

        [Fact]
        public async Task IsTokenBlockListed_ReturnsFalse_CacheFails()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            _cacheService.TryGetValue<byte[]>(token)
                .Returns(Task.FromException<(bool, byte[])>(new InvalidOperationException("Fake Exception")));

            // Act
            var result = await _loggedOutSessions.IsTokenBlockListed(token);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task IsTokenBlockListed_ReturnsTrue_WhenTokenCached()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();

            var fakeString = AutoFaker.Generate<string>();
            var fakeBytes = Encoding.UTF8.GetBytes(fakeString);
            var fakeCacheService = Substitute.For<ICacheService>();
            fakeCacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((true, fakeBytes)));

            var fakeLogger = Substitute.For<ILogger<LoggedOutSessions>>();
            var svc = new LoggedOutSessions(fakeCacheService, fakeLogger);

            // Act
            var result = await svc.IsTokenBlockListed(token);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task IsTokenBlockListed_ReturnsFalse_WhenTokenNotCached()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            var fakeBytes = new byte[0];

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((false, fakeBytes)));

            // Act
            var result = await _loggedOutSessions.IsTokenBlockListed(token);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateCache_WhenTokenIsNull_DoesNothing()
        {
            // Act
            await _loggedOutSessions.UpdateCache(null);

            // Assert
            await _cacheService.DidNotReceive().SetValue(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CacheEntryOptions>());
            await _cacheService.DidNotReceive().GetOrCreate(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CacheEntryOptions>());
        }

        [Fact]
        public async Task UpdateCache_WhenTokenIsEmpty_DoesNothing()
        {
            // Act
            await _loggedOutSessions.UpdateCache(string.Empty);

            // Assert
            await _cacheService.DidNotReceive().SetValue(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CacheEntryOptions>());
            await _cacheService.DidNotReceive().GetOrCreate(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<CacheEntryOptions>());
        }

        [Fact]
        public async Task UpdateCache_WhenTokenIsCached_CallsSetValue()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            var fakeBytes = Encoding.UTF8.GetBytes(token);

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((true, fakeBytes)));

            // Act
            await _loggedOutSessions.UpdateCache(token);

            // Assert
            await _cacheService.Received(1).SetValue(
                Arg.Is<string>(t => t == token),
                Arg.Any<byte[]>(),
                Arg.Any<CacheEntryOptions>());
        }

        [Fact]
        public async Task UpdateCache_WhenTokenNotCached_CallsGetOrCreate()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            var fakeBytes = new byte[0];

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((false, fakeBytes)));

            // Act
            await _loggedOutSessions.UpdateCache(token);

            // Assert
            await _cacheService.Received(1).GetOrCreate(
                Arg.Is<string>(t => t == token),
                Arg.Any<byte[]>(),
                Arg.Any<CacheEntryOptions>());
        }

        [Fact]
        public async Task UpdateCache_WhenExceptionInTryGetValue_LogsWarning()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromException<(bool, byte[])>(new Exception("Test exception")));

            // Act
            await _loggedOutSessions.UpdateCache(token);

            // Assert
            _logger.Received(1).LogWarning("Unable to update blocked out token collection");
        }

        [Fact]
        public async Task UpdateCache_WhenTokenIsCached_SetsAbsoluteExpiration()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            var fakeBytes = Encoding.UTF8.GetBytes(token);

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((true, fakeBytes)));

            // Act
            await _loggedOutSessions.UpdateCache(token);

            // Assert
            await _cacheService.Received(1).SetValue(
                Arg.Any<string>(),
                Arg.Any<byte[]>(),
                Arg.Is<CacheEntryOptions>(opt => opt.AbsoluteExpirationRelativeToNow == TimeSpan.FromHours(2)));
        }

        [Fact]
        public async Task UpdateCache_WhenTokenNotCached_SetsAbsoluteExpiration()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();
            var fakeBytes = new byte[0];

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromResult((false, fakeBytes)));

            // Act
            await _loggedOutSessions.UpdateCache(token);

            // Assert
            await _cacheService.Received(1).GetOrCreate(
                Arg.Any<string>(),
                Arg.Any<byte[]>(),
                Arg.Is<CacheEntryOptions>(opt => opt.AbsoluteExpirationRelativeToNow == TimeSpan.FromHours(2)));
        }

        [Fact]
        public async Task IsTokenBlockListed_WhenExceptionOccurs_ReturnsFalse()
        {
            // Arrange
            var token = AutoFaker.Generate<string>();

            _cacheService.TryGetValue<byte[]>(token).Returns(Task.FromException<(bool, byte[])>(new Exception("Redis connection failed")));

            // Act
            var result = await _loggedOutSessions.IsTokenBlockListed(token);

            // Assert
            result.Should().BeFalse();
        }
    }
}
