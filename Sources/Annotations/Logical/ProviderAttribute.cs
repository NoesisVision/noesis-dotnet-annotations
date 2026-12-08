namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Provider: an outgoing port that supplies data or capabilities to the domain (e.g. current time, authentication data).
/// </para>
/// <para>
/// If you want to learn more, check Hexagonal Architecture by Alistair Cockburn: https://alistair.cockburn.us/hexagonal-architecture/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class ProviderAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
