using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Analysis.Models;
using System.CodeDom.Compiler;

namespace SaferAccessors.Analysis.Builders;

internal static class MethodAccessorBuilder
{
	internal static void Build(IndentedTextWriter indentWriter, MethodModel method, ITypeReferenceModel type, ExtensionTargets extensionTargets)
	{
		var parameters = string.Join(", ",
			method.Parameters.Select(parameter => $"{(parameter.Type.IsAccessible ? parameter.Type.FullyQualifiedName : "object")} {parameter.Name}"));
		var parameterNames = string.Join(", ", method.Parameters.Select(parameter => parameter.Name));
		var methodTypeParameterNames =
			method.TypeParameterNames is not null ?
			$"<{method.TypeParameterNames}>" :
			null;

		var typeParameterNames =
			type.IsGeneric ?
				$"<{type.TypeParameterNames}>" :
				null;
		var typeConstraints =
			type.Constraints.Length > 0 ?
				$" {string.Join(" ", type.Constraints)}" :
				null;
		var methodConstraints =
			method.Constraints.Length > 0 ?
				$" {string.Join(" ", method.Constraints)}" :
				null;
		var returnType =
			method.ReturnType.IsAccessible ?
				method.ReturnType.FullyQualifiedName :
				"object";

		if (method.IsStatic)
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{type.FullyQualifiedName}}){{typeConstraints}}
				{
					public static {{returnType}} {{method.Name}}{{methodTypeParameterNames}}({{parameters}}){{methodConstraints}} =>
						{{type.Name}}Accessors{{typeParameterNames}}.{{method.Name}}{{methodTypeParameterNames}}((null as {{extensionTargets.SelfTargeting}})!, {{parameterNames}});
				}

				""");
		}
		else
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{extensionTargets.SelfReference}}){{typeConstraints}}
				{
					public {{returnType}} {{method.Name}}{{methodTypeParameterNames}}({{parameters}}){{methodConstraints}} =>
						{{type.Name}}Accessors{{typeParameterNames}}.{{method.Name}}{{methodTypeParameterNames}}(self, {{parameterNames}});
				}

				""");
		}
	}

	internal static void BuildAccessor(IndentedTextWriter indentWriter, MethodModel method, ExtensionTargets extensionTargets)
	{
		var accessorKind = method.IsStatic ? "StaticMethod" : "Method";
		var parameters = string.Join(", ",
			method.Parameters.Select(parameter =>
			{
				var parameterType =
					parameter.Type.IsAccessible ?
						parameter.Type.FullyQualifiedName :
						$"""[global::System.Runtime.CompilerServices.UnsafeAccessorType("{parameter.Type.AccessibleName}")] object""";
				return $"{parameterType} {parameter.Name}";
			}));
		var methodTypeParameterNames =
			method.TypeParameterNames is not null ?
			$"<{method.TypeParameterNames}>" :
			null;

		var methodConstraints =
			method.Constraints.Length > 0 ?
				$" {string.Join(" ", method.Constraints)}" :
				"";

		var returnType =
			method.ReturnType.IsAccessible ?
				method.ReturnType.FullyQualifiedName :
				"object";

		if (!method.ReturnType.IsAccessible)
		{
			indentWriter.WriteLine(
				 $"""[return: global::System.Runtime.CompilerServices.UnsafeAccessorType("{method.ReturnType.AccessibleName}")]""");
		}

		indentWriter.WriteLines(
			$$"""
			[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "{{method.Name}}")]
			public static extern {{returnType}} {{method.Name}}{{methodTypeParameterNames}}({{extensionTargets.SelfReference}}, {{parameters}}){{methodConstraints}};

			""");
	}
}