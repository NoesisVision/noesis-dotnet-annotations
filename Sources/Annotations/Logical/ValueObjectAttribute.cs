namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a DDD Value Object: an immutable object defined only by its attributes, without identity.
/// </para>
/// <para>
/// If you want to learn more, check DDD Reference by Eric Evans: https://www.domainlanguage.com/ddd/reference/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
public class ValueObjectAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
