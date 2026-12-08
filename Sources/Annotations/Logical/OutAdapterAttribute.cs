namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is an outgoing (driven) adapter: it implements a port using a concrete technology (database, HTTP client, message broker).
/// </para>
/// <para>
/// If you want to learn more, check Hexagonal Architecture by Alistair Cockburn: https://alistair.cockburn.us/hexagonal-architecture/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class OutAdapterAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
