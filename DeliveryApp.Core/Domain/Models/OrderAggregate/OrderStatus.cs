using CSharpFunctionalExtensions;

namespace DeliveryApp.Core.Domain.Models.OrderAggregate;

public class OrderStatus : ValueObject
{
    public static readonly OrderStatus Created = new(nameof(Created).ToLowerInvariant());
    public static readonly OrderStatus Assigned = new(nameof(Assigned).ToLowerInvariant());
    public static readonly OrderStatus Completed = new(nameof(Completed).ToLowerInvariant());

    private OrderStatus() { }

    private OrderStatus(string name) : this() { Name = name; }

    public string Name { get; private init; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
    }
}