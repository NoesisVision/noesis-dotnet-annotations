namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given element is an incoming (driving) adapter: it translates external input (HTTP, messages, UI) into calls to the application.
/// </para>
/// <para>
/// If you want to learn more, check Hexagonal Architecture by Alistair Cockburn: https://alistair.cockburn.us/hexagonal-architecture/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Delegate)]
public class InAdapterAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
