namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a DDD Entity: an object defined by its identity and continuity rather than by its attributes.
/// </para>
/// <para>
/// If you want to learn more, check DDD Reference by Eric Evans: https://www.domainlanguage.com/ddd/reference/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class EntityAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
