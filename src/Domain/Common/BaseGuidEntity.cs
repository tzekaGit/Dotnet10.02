namespace Dotnet10.Domain.Common;

public abstract class BaseGuidEntity : BaseEntity
{
    // This can easily be modified to be BaseEntity<T> and public T Id to support different key types.
    // Using non-generic integer types for simplicity
    public Guid Id { get; set; }

}
