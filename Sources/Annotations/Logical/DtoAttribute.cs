namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Data Transfer Object (DTO): an object that carries data between processes or layers, without any behavior.
/// </para>
/// <para>
/// If you want to learn more, check Data Transfer Object by Martin Fowler: https://martinfowler.com/eaaCatalog/dataTransferObject.html
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
public class DtoAttribute : Attribute;
