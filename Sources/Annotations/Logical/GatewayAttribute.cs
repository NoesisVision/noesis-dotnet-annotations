namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Gateway: an outgoing port that encapsulates access to a module or an external system.
/// </para>
/// <para>
/// If you want to learn more, check Hexagonal Architecture by Alistair Cockburn: https://alistair.cockburn.us/hexagonal-architecture/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class GatewayAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
