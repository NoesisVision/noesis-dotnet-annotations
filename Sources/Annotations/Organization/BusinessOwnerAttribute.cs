namespace NoesisVision.Annotations.Organization;

/// <summary>
/// <para>
/// Names the business owner (person, role or department) responsible for the given element.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
public class BusinessOwnerAttribute(string name) : Attribute, NamespaceApplicable
{
    public string Name { get; } = name;
    public bool ApplyOnNamespace { get; set; }
}