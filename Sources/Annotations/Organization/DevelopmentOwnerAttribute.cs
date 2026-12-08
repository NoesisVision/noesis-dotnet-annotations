namespace NoesisVision.Annotations.Organization;

/// <summary>
/// <para>
/// Names the development owner (team or person) responsible for maintaining the given element.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
public class DevelopmentOwnerAttribute(string name) : Attribute, NamespaceApplicable
{
    public string Name { get; } = name;
    public bool ApplyOnNamespace { get; set; }
}