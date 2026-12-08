namespace NoesisVision.Annotations;

/// <summary>
/// <para>
/// Excludes the given element (or the whole namespace, when ApplyOnNamespace is set) from Noesis Vision scanning.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public class ExcludeFromScanAttribute : Attribute, NamespaceApplicable
{
    public bool ApplyOnNamespace { get; set; }
}
