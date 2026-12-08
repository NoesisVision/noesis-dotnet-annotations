namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Skips the namespace part when building the modules hierarchy. ApplyOnNamespace must be set to true.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class SkipNamespacePartInModulesHierarchyAttribute : Attribute, NamespaceApplicable
{
    public bool ApplyOnNamespace { get; set; }
}
