namespace PowerPosition.Application;

public sealed class PowerTradeRetrievalException : Exception
{
    public PowerTradeRetrievalException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}
