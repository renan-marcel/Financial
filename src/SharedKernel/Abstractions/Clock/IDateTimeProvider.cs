namespace SharedKernel.Abstractions.Clock;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
