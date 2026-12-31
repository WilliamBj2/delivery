using CSharpFunctionalExtensions;

namespace DeliveryApp.Core.Domain.Models.CourierAggregate;

public class Status : ValueObject
{
    public static readonly Status Assigned = new(nameof(Assigned).ToLowerInvariant());
    public static readonly Status Completed = new(nameof(Completed).ToLowerInvariant());

    private Status() { }

    private Status(string name) : this() { Name = name; }

    public string Name { get; private init; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
    }
}