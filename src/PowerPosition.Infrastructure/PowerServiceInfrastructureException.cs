namespace PowerPosition.Infrastructure;

public sealed class PowerServiceInfrastructureException : Exception
{
    public PowerServiceInfrastructureException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}
