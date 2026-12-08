namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Assigns the given type, the whole namespace (when ApplyOnNamespace is set) or the assembly to a named architectural layer.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class |
                AttributeTargets.Interface |
                AttributeTargets.Struct |
                AttributeTargets.Enum |
                AttributeTargets.Delegate |
                AttributeTargets.Assembly |
                AttributeTargets.Module)]
public class LayerAttribute(string name) : Attribute, NamespaceApplicable
{
    public string Name { get; } = name;
    public bool ApplyOnNamespace { get; set; }
}
