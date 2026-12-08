namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Provides a Markdown definition of the concept, expressed in the Ubiquitous Language.
/// </para>
/// <para>
/// If you want to learn more, check DDD Reference by Eric Evans: https://www.domainlanguage.com/ddd/reference/
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class |
                AttributeTargets.Interface |
                AttributeTargets.Struct |
                AttributeTargets.Enum |
                AttributeTargets.Delegate |
                AttributeTargets.Method |
                AttributeTargets.Assembly)]
public class DefinitionAttribute(string markdownText) : Attribute
{
    public string MarkdownText { get; } = markdownText;
}
