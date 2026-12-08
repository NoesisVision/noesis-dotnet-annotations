namespace NoesisVision.Annotations.Logical;

/// <summary>
/// <para>
/// Indicates that the given type is a Query: a request to read data without changing the state of the system.
/// </para>
/// <para>
/// If you want to learn more, check CQRS by Martin Fowler: https://martinfowler.com/bliki/CQRS.html
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class QueryAttribute : Attribute;
