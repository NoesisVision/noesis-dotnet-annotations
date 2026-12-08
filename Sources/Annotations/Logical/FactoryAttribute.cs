namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a DDD Factory: it encapsulates the creation of complex Building Blocks.
/// </para>
/// <para>
/// If you want to learn more, check DDD Reference by Eric Evans: https://www.domainlanguage.com/ddd/reference/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class FactoryAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
