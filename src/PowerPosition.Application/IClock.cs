namespace PowerPosition.Application;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
