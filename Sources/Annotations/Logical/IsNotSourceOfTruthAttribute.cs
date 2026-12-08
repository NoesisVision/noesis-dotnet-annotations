namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given data is a copy or projection and is not the authoritative source of truth for the information it holds.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field)]
public class IsNotSourceOfTruthAttribute : Attribute;
