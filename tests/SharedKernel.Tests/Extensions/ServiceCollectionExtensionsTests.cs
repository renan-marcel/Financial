using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Abstractions.Clock;
using SharedKernel.Extensions;
using Shouldly;

namespace SharedKernel.Tests.Extensions;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddShared_ShouldRegister_IDateTimeProvider_AsSingleton()
    {
        var services = new ServiceCollection();

        services.AddShared();

        var provider = services.BuildServiceProvider();
        var a = provider.GetRequiredService<IDateTimeProvider>();
        var b = provider.GetRequiredService<IDateTimeProvider>();

        a.ShouldNotBeNull();
        b.ShouldNotBeNull();
        ReferenceEquals(a, b).ShouldBeTrue();

        // sanity: UtcNow should be close to now
        (DateTime.UtcNow - a.UtcNow).ShouldBeLessThan(TimeSpan.FromSeconds(5));
    }
}
