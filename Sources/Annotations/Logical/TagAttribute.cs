namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Assigns a tag to the given element, either a predefined Tag value or a custom string.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class |
                AttributeTargets.Interface |
                AttributeTargets.Struct |
                AttributeTargets.Enum |
                AttributeTargets.Delegate |
                AttributeTargets.Method |
                AttributeTargets.Assembly)]
public class TagAttribute : Attribute, NamespaceApplicable
{
    public string? Tag { get; }
    public bool ApplyOnNamespace { get; set; }

    public TagAttribute(Tag tag) => Tag = tag.ToString();

    public TagAttribute(string tag) => Tag = tag;
}
