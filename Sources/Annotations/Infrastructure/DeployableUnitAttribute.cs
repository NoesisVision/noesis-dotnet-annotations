namespace NoesisVision.Annotations.Infrastructure;

/// <summary>
/// <para>
/// Indicates that the given startup project, with all its references, is an independently deployable unit.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Assembly)]
public class DeployableUnitAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
