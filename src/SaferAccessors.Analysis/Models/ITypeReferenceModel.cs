using Microsoft.CodeAnalysis;

namespace SaferAccessors.Analysis.Models;

internal interface ITypeReferenceModel
	: IEquatable<ITypeReferenceModel>, IComparable<ITypeReferenceModel>
{
	internal string AccessibleName { get; }
	internal EquatableArray<Constraints> Constraints { get; }
	internal string FullyQualifiedName { get; }
	internal bool IsAccessible { get; }
	internal bool IsGeneric { get; }
	internal bool IsStatic { get; }
	internal bool IsValueType { get; }
	internal string Name { get; }
	internal string? Namespace { get; }
	internal SymbolKind SymbolKind { get; }
	internal EquatableArray<TypeArgumentModel> TypeArguments { get; }
	internal EquatableArray<ITypeReferenceModel> TypeParameters { get; }
	internal string? TypeParameterNames { get; }
}