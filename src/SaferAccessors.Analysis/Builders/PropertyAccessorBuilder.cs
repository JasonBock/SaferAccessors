using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Analysis.Models;
using System.CodeDom.Compiler;

namespace SaferAccessors.Analysis.Builders;

internal static class PropertyAccessorBuilder
{
	internal static void Build(IndentedTextWriter indentWriter, PropertyModel property, ITypeReferenceModel type, ExtensionTargets extensionTargets)
	{
		var typeParameterNames =
			type.IsGeneric ?
				$"<{type.TypeParameterNames}>" :
				null;

		if (property.IsStatic)
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{type.FullyQualifiedName}})
				{
					public static {{property.Type.FullyQualifiedName}} {{property.Name}}
					{
				""");
			indentWriter.Indent += 2;

			if (property.HasGet)
			{
				indentWriter.WriteLine($"get => {type.Name}Accessors{typeParameterNames}.Get{property.Name}((null as {extensionTargets.SelfTargeting})!);");
			}

			if (property.HasSet)
			{
				indentWriter.WriteLine($"set => {type.Name}Accessors{typeParameterNames}.Set{property.Name}((null as {extensionTargets.SelfTargeting})!, value);");
			}

			indentWriter.Indent -= 2;
			indentWriter.WriteLines(
				$$"""
					}
				}
				
				""");
		}
		else
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{extensionTargets.SelfReference}})
				{
					public {{property.Type.FullyQualifiedName}} {{property.Name}}
					{
				""");
			indentWriter.Indent += 2;

			if (property.HasGet)
			{
				indentWriter.WriteLine($"get => {type.Name}Accessors{typeParameterNames}.Get{property.Name}(self);");
			}

			if (property.HasSet)
			{
				indentWriter.WriteLine($"set => {type.Name}Accessors{typeParameterNames}.Set{property.Name}(self, value);");
			}

			indentWriter.Indent -= 2;
			indentWriter.WriteLines(
				"""
					}
				}

				""");
		}
	}

	internal static void BuildAccessor(IndentedTextWriter indentWriter, PropertyModel property, ExtensionTargets extensionTargets)
	{
		var accessorKind = property.IsStatic ? "StaticMethod" : "Method";

		if (property.HasGet)
		{
			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "get_{{property.Name}}")]
				public static extern {{property.Type.FullyQualifiedName}} Get{{property.Name}}({{extensionTargets.SelfReference}});
				
				""");
		}

		if (property.HasSet)
		{
			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "set_{{property.Name}}")]
				public static extern void Set{{property.Name}}({{extensionTargets.SelfReference}}, {{property.Type.FullyQualifiedName}} value);
				
				""");
		}
	}
}