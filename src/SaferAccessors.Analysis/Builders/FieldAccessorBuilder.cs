using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Analysis.Models;
using System.CodeDom.Compiler;

namespace SaferAccessors.Analysis.Builders;

internal static class FieldAccessorBuilder
{
	internal static void Build(IndentedTextWriter indentWriter, FieldModel field, ITypeReferenceModel type, ExtensionTargets extensionTargets)
	{
		var typeParameterNames =
			type.IsGeneric ?
				$"<{type.TypeParameterNames}>" :
				null;

		if (field.IsStatic)
		{
			if (field.IsReadOnly)
			{
				indentWriter.WriteLines(
					$$"""
					extension{{typeParameterNames}}({{type.FullyQualifiedName}})
					{
						public static {{field.Type.FullyQualifiedName}} {{field.Name}}
						{
							get => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}((null as {{extensionTargets.SelfTargeting}})!);
						}
					}

					""");
			}
			else
			{
				indentWriter.WriteLines(
					$$"""
					extension{{typeParameterNames}}({{type.FullyQualifiedName}})
					{
						public static {{field.Type.FullyQualifiedName}} {{field.Name}}
						{
							get => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}((null as {{extensionTargets.SelfTargeting}})!);
							set => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}((null as {{extensionTargets.SelfTargeting}})!) = value;
						}
					}

					""");
			}
		}
		else
		{
			if (field.IsReadOnly)
			{
				indentWriter.WriteLines(
					$$"""
					extension{{typeParameterNames}}({{type.FullyQualifiedName}} self)
					{
						public {{field.Type.FullyQualifiedName}} {{field.Name}}
						{
							get => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}(self);
						}
					}

					""");
			}
			else
			{
				indentWriter.WriteLines(
					$$"""
					extension{{typeParameterNames}}({{type.FullyQualifiedName}} self)
					{
						public {{field.Type.FullyQualifiedName}} {{field.Name}}
						{
							get => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}(self);
							set => {{type.Name}}Accessors{{typeParameterNames}}.{{field.Name}}(self) = value;
						}
					}

					""");
			}
		}
	}

	internal static void BuildAccessor(IndentedTextWriter indentWriter, FieldModel field, ExtensionTargets extensionTargets)
	{
		var accessorKind = field.IsStatic ? "StaticField" : "Field";

		indentWriter.WriteLines(
			$$"""
			[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "{{field.Name}}")]
			public static extern ref {{field.Type.FullyQualifiedName}} {{field.Name}}({{extensionTargets.SelfReference}});
				
			""");
	}
}