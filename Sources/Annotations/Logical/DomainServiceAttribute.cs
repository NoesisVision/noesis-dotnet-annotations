namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a DDD Domain Service: a stateless operation of domain logic that does not naturally belong to any Entity or Value Object.
/// </para>
/// <para>
/// If you want to learn more, check DDD Reference by Eric Evans: https://www.domainlanguage.com/ddd/reference/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class DomainServiceAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
