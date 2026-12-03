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

			if (type is INamedTypeSymbol namedTypeSymbol)
			{
				this.Constraints = namedTypeSymbol.GetConstraints(modelContext.SemanticModel.Compilation);
				this.IsGeneric = namedTypeSymbol.IsGenericType;

				if (this.IsGeneric)
				{
					this.TypeArguments =
						[.. namedTypeSymbol.TypeArguments.Select(typeArgument =>
						{
							var typeArgumentModel = modelContext.CreateTypeReference(typeArgument);
							if (typeArgument.Kind == SymbolKind.NamedType)
							{
								// Type argument is "closed", therefore it has no index
								return new TypeArgumentModel(typeArgumentModel, typeArgument.Kind, null);
							}

							var containingSymbol = typeArgument.ContainingSymbol;
							var index = 0u;

							if (containingSymbol.Kind == SymbolKind.NamedType)
							{
								// Type argument is on a type
								index = (uint)(containingSymbol as INamedTypeSymbol)!.TypeParameters.IndexOf((typeArgument as ITypeParameterSymbol)!);
							}
							else
							{
								// Type argument is on a method
								index = (uint)(containingSymbol as IMethodSymbol)!.TypeParameters.IndexOf((typeArgument as ITypeParameterSymbol)!);
							}

							return new TypeArgumentModel(typeArgumentModel, containingSymbol.Kind, index);
						})];
					this.TypeParameters = [.. namedTypeSymbol.TypeParameters.Select(_ => modelContext.CreateTypeReference(_))];
					this.TypeParameterNames = string.Join(", ", namedTypeSymbol.TypeParameters.Select(parameter => parameter.Name));
				}
				else
				{
					this.TypeArguments = [];
					this.TypeParameters = [];
				}
			}

			// Calculate the accessible name, regardless if this type is accessible or not.
			var typeName = type.GetFullyQualifiedName(modelContext.SemanticModel.Compilation, includeGlobalPrefix: false);

			if (this.IsGeneric)
			{
				typeName = typeName.Substring(0, typeName.IndexOf('<'));

				var genericNames = new string[this.TypeParameters.Length];

				for (var i = 0; i < genericNames.Length; i++)
				{
					var typeArgument = this.TypeArguments[i];
					if (typeArgument.Type.SymbolKind == SymbolKind.NamedType)
					{
						// This is a "filled" generic with a type.
						genericNames[i] = $"[{typeArgument.Type.AccessibleName}]";
					}
					else
					{
						// Now we need to figure out where the type argument is coming from:
						// either the method or the type itself.
						genericNames[i] = $"[{(typeArgument.ContainingKind == SymbolKind.Method ? "!!" : "!")}{typeArgument.Index}]";
					}
				}

				typeName = $"{typeName}`{this.TypeParameters.Length}[{(string.Join(", ", genericNames))}]";
			}

			this.AccessibleName = $"{typeName}, {type.ContainingAssembly.MetadataName}";
		}

		public int CompareTo(ITypeReferenceModel other) =>
			this.FullyQualifiedName.CompareTo(other.FullyQualifiedName);

		public bool Equals(ITypeReferenceModel other) =>
			this.Equals(other as TypeReferenceModel);

		public bool Equals(TypeReferenceModel? other) =>
			this.FullyQualifiedName == other?.FullyQualifiedName;

		public override int GetHashCode() => this.FullyQualifiedName.GetHashCode();

		public override string ToString() => this.FullyQualifiedName;

		public string AccessibleName { get; }
		public EquatableArray<Constraints> Constraints { get; }
		public string FullyQualifiedName { get; }
		public bool IsAccessible { get; }
		public bool IsGeneric { get; }
		public bool IsStatic { get; }
		public string Name { get; }
		public string? Namespace { get; }
		public SymbolKind SymbolKind { get; }
		public EquatableArray<TypeArgumentModel> TypeArguments { get; }
		public EquatableArray<ITypeReferenceModel> TypeParameters { get; }
		public string? TypeParameterNames { get; }
	}
}