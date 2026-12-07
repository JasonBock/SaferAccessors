using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Analysis.Models;
using System.CodeDom.Compiler;

namespace SaferAccessors.Analysis.Builders;

internal static class ConstructorAccessorBuilder
{
	internal static void Build(IndentedTextWriter indentWriter, MethodModel method, ITypeReferenceModel type)
	{
		var parameters = string.Join(", ",
			method.Parameters.Select(parameter => $"{(parameter.Type.IsAccessible ? parameter.Type.FullyQualifiedName : "object")} {parameter.Name}"));
		var parameterNames = string.Join(", ", method.Parameters.Select(parameter => parameter.Name));
		var typeParameterNames =
			type.IsGeneric ?
				$"<{type.TypeParameterNames}>" :
				null;

		indentWriter.WriteLines(
			$$"""
			extension{{typeParameterNames}}({{type.FullyQualifiedName}})
			{
				public static {{type.FullyQualifiedName}} New({{parameters}}) =>
					{{type.Name}}Accessors{{typeParameterNames}}.New({{parameterNames}});
			}
				
			""");
	}

	internal static void BuildAccessor(IndentedTextWriter indentWriter, MethodModel constructor, ITypeReferenceModel targetType)
	{
		var parameters = string.Join(", ",
			constructor.Parameters.Select(parameter =>
			{
				var parameterType =
					parameter.Type.IsAccessible ?
						parameter.Type.FullyQualifiedName :
						$"""[global::System.Runtime.CompilerServices.UnsafeAccessorType("{parameter.Type.AccessibleName}")] object""";
				return $"{parameterType} {parameter.Name}";
			})); 
		var parameterNames = string.Join(", ", constructor.Parameters.Select(parameter => parameter.Name));

		indentWriter.WriteLines(
			$$"""
			[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.Constructor)]
			public extern static {{targetType.FullyQualifiedName}} New({{parameters}});
				
			""");
	}
}