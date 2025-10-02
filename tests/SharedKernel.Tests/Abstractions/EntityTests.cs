using SharedKernel.Abstractions;
using Shouldly;

namespace SharedKernel.Tests.Abstractions;

file sealed class TestEntity : Entity<Guid>
{
    public TestEntity(Guid id) : base(id) { }
}

public class EntityTests
{
    [Fact]
    public void Entities_WithSameId_ShouldBeEqual()
    {
        var id = Guid.NewGuid();
        var a = new TestEntity(id);
        var b = new TestEntity(id);

        (a == b).ShouldBeTrue();
        a.Equals(b).ShouldBeTrue();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void Entities_WithDifferentId_ShouldNotBeEqual()
    {
        var a = new TestEntity(Guid.NewGuid());
        var b = new TestEntity(Guid.NewGuid());

        (a != b).ShouldBeTrue();
        a.Equals(b).ShouldBeFalse();
    }

    [Fact]
    public void Equals_Null_ShouldBeFalse()
    {
        var a = new TestEntity(Guid.NewGuid());
        a.Equals(null).ShouldBeFalse();
    }

    [Fact]
    public void ReferenceEquals_SameInstance_ShouldBeTrue()
    {
        var a = new TestEntity(Guid.NewGuid());
        var same = a;
        a.Equals(same).ShouldBeTrue();
    }
}
