using B2B.Infrastructure.Cache;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace B2B.UnitTests.Cache;

public class MemoryCacheServiceTests
{
    private static MemoryCacheService Build() =>
        new(new MemoryCache(new MemoryCacheOptions()),
            NullLogger<MemoryCacheService>.Instance);

    private sealed record TestEntry(string Value);

    [Fact]
    public async Task SetAsync_ThenGetAsync_ReturnsCachedValue()
    {
        // Arrange
        var svc = Build();

        await svc.SetAsync("key1", new TestEntry("hello"), null, default!);

        // Act
        var result = await svc.GetAsync<TestEntry>("key1", default!);

        // Assert
        result.Should().NotBeNull();
        result!.Value.Should().Be("hello");
    }

    [Fact]
    public async Task GetAsync_MissingKey_ReturnsNull()
    {
        // Arrange
        var svc = Build();
        // Act
        var result = await svc.GetAsync<TestEntry>("missing", default!);
        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveAsync_ExistingKey_SubsequentGetReturnsNull()
    {
        // Arrange
        var svc = Build();
        await svc.SetAsync("key2", new TestEntry("bye"), null, default!);
        await svc.RemoveAsync("key2", default!);
        // Act
        var result = await svc.GetAsync<TestEntry>("key2", default!);
        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveByPrefixAsync_RemovesAllMatchingKeys()
    {
        // Arrange
        var svc = Build();
        await svc.SetAsync("browse:page1", new TestEntry("a"), null, default!);
        await svc.SetAsync("browse:page2", new TestEntry("b"), null, default!);
        await svc.SetAsync("other:key", new TestEntry("c"), null, default!);

        // Act
        await svc.RemoveByPrefixAsync("browse:", default!);

        // Assert
        (await svc.GetAsync<TestEntry>("browse:page1", default!)).Should().BeNull();
        (await svc.GetAsync<TestEntry>("browse:page2", default!)).Should().BeNull();
        (await svc.GetAsync<TestEntry>("other:key", default!)).Should().NotBeNull();
    }

    [Fact]
    public async Task SetAsync_WithExpiry_EntryExpiresAfterDuration()
    {
        // Arrange
        var svc = Build();
        await svc.SetAsync("ttl-key", new TestEntry("x"), TimeSpan.FromMilliseconds(50), default!);
        await Task.Delay(100);
        // Act
        var result = await svc.GetAsync<TestEntry>("ttl-key", default!);
        // Assert
        result.Should().BeNull();
    }
}
