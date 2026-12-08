namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given assembly is a reusable library rather than a module of the system.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Assembly)]
public class LibraryAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
