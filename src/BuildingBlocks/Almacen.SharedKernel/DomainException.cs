namespace Almacen.SharedKernel;

public sealed class DomainException : Exception
{
    public Error Error { get; }
    public DomainException(Error error) : base(error.Description) => Error = error;
    public DomainException(string code, string description) : this(new Error(code, description)) { }
}
