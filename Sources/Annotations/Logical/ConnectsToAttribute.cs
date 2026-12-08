namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Declares a connection from the given class or method to an infrastructure element.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ConnectsToAttribute(string targetName) : Attribute
{
    public string TargetName { get; } = targetName;
}
