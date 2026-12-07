using Microsoft.CodeAnalysis;
using SaferAccessors.Analysis.Extensions;

namespace SaferAccessors.Analysis.Models;

internal sealed record AccessorMapModel
{
	private AccessorMapModel(AccessorModel accessor) =>
		this.Accessor = accessor;

	internal static AccessorMapModel Create(ITypeSymbol type, TypeReferenceModelContext typeReferenceModelContext)
	{
		// TODO: What about inheritance? How does that figure in to this?

		// TODO: Should interfaces be excluded? They can have non-public DIMs.

		// TODO: We only want members that are private
		// or internal that we don't have [InternalsVisibleTo] access.
		// Handling private for now, will need to come back to this.

		// Get all the members
		// We filter out members that have types
		// that are value types and are not inaccessible,
		// because you can't use [UnsafeAccessorType] in those cases.
		var fields = new List<FieldModel>();
		var constructors = new List<MethodModel>();
		var methods = new List<MethodModel>();
		var properties = new List<PropertyModel>();

		foreach (var member in type.GetMembers())
		{
			if (member is IFieldSymbol field &&
				field.CanBeReferencedByName &&
				field.DeclaredAccessibility == Accessibility.Private)
			{
				var fieldModel = new FieldModel(field, typeReferenceModelContext);

				if (!(fieldModel.Type.IsValueType && !fieldModel.Type.IsAccessible))
				{
					fields.Add(fieldModel);
				}
			}
			else if (member is IMethodSymbol method && method.DeclaredAccessibility == Accessibility.Private)
			{
				if (method.CanBeReferencedByName && method.MethodKind != MethodKind.Constructor)
				{
					var methodModel = new MethodModel(method, typeReferenceModelContext);

					if (!(methodModel.Parameters.Any(parameter => parameter.Type.IsValueType && !parameter.Type.IsAccessible)) &&
						!(methodModel.ReturnType.IsValueType && !methodModel.ReturnType.IsAccessible))
					{
						methods.Add(methodModel);
					}
				}
				else if (method.MethodKind == MethodKind.Constructor)
				{
					var constructorModel = new MethodModel(method, typeReferenceModelContext);

					if (!(constructorModel.Parameters.Any(parameter => parameter.Type.IsValueType && !parameter.Type.IsAccessible)))
					{
						constructors.Add(constructorModel);
					}
				}
			}
			else if (member is IPropertySymbol property && !property.IsIndexer &&
				property.CanBeReferencedByName &&
				((property.GetMethod is not null && property.GetMethod.DeclaredAccessibility == Accessibility.Private) ||
				(property.SetMethod is not null && property.SetMethod.DeclaredAccessibility == Accessibility.Private)))
			{
				var propertyModel = new PropertyModel(property, typeReferenceModelContext);

				if (!(propertyModel.Type.IsValueType && !propertyModel.Type.IsAccessible))
				{
					properties.Add(propertyModel);
				}
			}
		}

		return new(
			new AccessorModel(typeReferenceModelContext.CreateTypeReference(type), [.. fields], [.. constructors], [.. methods], [.. properties]));
	}

	internal AccessorModel Accessor { get; }
}