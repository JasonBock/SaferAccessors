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
		var propertyType =
			property.Type.IsAccessible ?
				property.Type.FullyQualifiedName :
				"object";

		if (property.IsStatic)
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{type.FullyQualifiedName}})
				{
					public static {{propertyType}} {{property.Name}}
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
					public {{propertyType}} {{property.Name}}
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
		var propertyType =
			property.Type.IsAccessible ?
				property.Type.FullyQualifiedName :
				"object";
		var accessorKind =
			property.IsStatic ?
				"StaticMethod" :
				"Method";

		if (property.HasGet)
		{
			if (!property.Type.IsAccessible)
			{
				indentWriter.WriteLine(
					$"""[return: global::System.Runtime.CompilerServices.UnsafeAccessorType("{property.Type.AccessibleName}")]""");
			}

			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "get_{{property.Name}}")]
				public static extern {{propertyType}} Get{{property.Name}}({{extensionTargets.SelfReference}});
				
				""");
		}

		if (property.HasSet)
		{
			var propertyAccessor =
				property.Type.IsAccessible ?
					"" :
					$"""[global::System.Runtime.CompilerServices.UnsafeAccessorType("{property.Type.AccessibleName}")] """;

			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "set_{{property.Name}}")]
				public static extern void Set{{property.Name}}({{extensionTargets.SelfReference}}, {{propertyAccessor}}{{propertyType}} value);
				
				""");
		}
	}
}