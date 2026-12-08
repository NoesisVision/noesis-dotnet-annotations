namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Technical Service: it provides infrastructure-related functionality without domain meaning (e.g. e-mail sending, file storage).
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class TechnicalServiceAttribute(string? name = null) : Attribute
{
    public string? Name { get; } = name;
}
