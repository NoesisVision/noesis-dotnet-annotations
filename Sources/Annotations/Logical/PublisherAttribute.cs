namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Publisher: an outgoing port that publishes events to other parts of the system or external consumers.
/// </para>
/// <para>
/// If you want to learn more, check Hexagonal Architecture by Alistair Cockburn: https://alistair.cockburn.us/hexagonal-architecture/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class PublisherAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
