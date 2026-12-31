namespace PowerPosition.Domain;

public sealed class DomainException : ArgumentException
{
    public DomainException(string message)
        : base(message)
    {
    }
}
