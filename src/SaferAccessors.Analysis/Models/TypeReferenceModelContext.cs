using Microsoft.CodeAnalysis;
using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Extensions;

namespace SaferAccessors.Analysis.Models;

internal sealed class TypeReferenceModelContext
{
	private readonly Dictionary<ITypeSymbol, TypeReferenceModel> typeMap =
		new(SymbolEqualityComparer.IncludeNullability);

	internal TypeReferenceModelContext(SemanticModel semanticModel) =>
		this.SemanticModel = semanticModel;

	internal ITypeReferenceModel CreateTypeReference(ITypeSymbol typeSymbol)
	{
		if (this.typeMap.TryGetValue(typeSymbol, out var model))
		{
			return model;
		}
		else
		{
			var newModel = new TypeReferenceModel(typeSymbol, this);
			this.typeMap.Add(typeSymbol, newModel);
			return newModel;
		}
	}

	internal SemanticModel SemanticModel { get; }

	private sealed record TypeReferenceModel
		: ITypeReferenceModel
	{
		public TypeReferenceModel(ITypeSymbol type, TypeReferenceModelContext modelContext)
		{
			this.Namespace =
				type.ContainingNamespace is not null ?
					!type.ContainingNamespace.IsGlobalNamespace ?
						type.ContainingNamespace.ToDisplayString() :
						null :
					null;
			this.Name = type.Name;
			this.FullyQualifiedName = type.GetFullyQualifiedName(modelContext.SemanticModel.Compilation);
			this.SymbolKind = type.Kind;
			this.IsStatic = type.IsStatic;
			this.IsAccessible = type.DeclaredAccessibility == Accessibility.Public ||
				type.ContainingAssembly.GivesAccessTo(modelContext.SemanticModel.Compilation.Assembly);

			if (!this.IsAccessible)
			{
				// TODO: This will need to change to support generic naming correctly.
				this.AccessibleName = $"{type.GetFullyQualifiedName(modelContext.SemanticModel.Compilation, includeGlobalPrefix: false)}, {type.ContainingAssembly.MetadataName}";
			}

			if (type is INamedTypeSymbol namedTypeSymbol)
			{
				this.Constraints = namedTypeSymbol.GetConstraints(modelContext.SemanticModel.Compilation);
				this.IsGeneric = namedTypeSymbol.IsGenericType;
				this.TypeParameters = [.. namedTypeSymbol.TypeParameters.Select(_ => modelContext.CreateTypeReference(_))];
				this.TypeParameterNames = string.Join(", ", namedTypeSymbol.TypeParameters.Select(parameter => parameter.Name));
			}
		}

		public int CompareTo(ITypeReferenceModel other) =>
			this.FullyQualifiedName.CompareTo(other.FullyQualifiedName);

		public bool Equals(ITypeReferenceModel other) =>
			this.Equals(other as TypeReferenceModel);

		public bool Equals(TypeReferenceModel? other) =>
			this.FullyQualifiedName == other?.FullyQualifiedName;

		public override int GetHashCode() => this.FullyQualifiedName.GetHashCode();

		public override string ToString() => this.FullyQualifiedName;

		public string? AccessibleName { get; }
		public EquatableArray<Constraints> Constraints { get; }
		public string FullyQualifiedName { get; }
		public bool IsAccessible { get; }
		public bool IsGeneric { get; }
		public bool IsStatic { get; }
		public string Name { get; }
		public string? Namespace { get; }
		public SymbolKind SymbolKind { get; }
		public EquatableArray<ITypeReferenceModel> TypeParameters { get; }
		public string? TypeParameterNames { get; }
	}
}