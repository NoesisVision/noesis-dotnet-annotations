namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given method or delegate implements a domain behavior.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Delegate)]
public class BehaviorAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
