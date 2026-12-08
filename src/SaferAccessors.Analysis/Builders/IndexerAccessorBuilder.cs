using SaferAccessors.Analysis.Extensions;
using SaferAccessors.Analysis.Models;
using System.CodeDom.Compiler;

namespace SaferAccessors.Analysis.Builders;

internal static class IndexerAccessorBuilder
{
	internal static void Build(IndentedTextWriter indentWriter, PropertyModel indexer, ITypeReferenceModel type, ExtensionTargets extensionTargets)
	{
		var typeParameterNames =
			type.IsGeneric ?
				$"<{type.TypeParameterNames}>" :
				null;
		var propertyType =
			indexer.Type.IsAccessible ?
				indexer.Type.FullyQualifiedName :
				"object";
		var parameters = string.Join(", ",
			indexer.Parameters.Select(parameter => $"{(parameter.Type.IsAccessible ? parameter.Type.FullyQualifiedName : "object")} {parameter.Name}"));
		var parameterNames = string.Join(", ", indexer.Parameters.Select(parameter => parameter.Name));

		if (indexer.IsStatic)
		{
			indentWriter.WriteLines(
				$$"""
				extension{{typeParameterNames}}({{type.FullyQualifiedName}})
				{
					public static {{propertyType}} this[{{parameters}}]
					{
				""");
			indentWriter.Indent += 2;

			if (indexer.HasGet)
			{
				indentWriter.WriteLine($"get => {type.Name}Accessors{typeParameterNames}.get_Item((null as {extensionTargets.SelfTargeting})!, {parameterNames});");
			}

			if (indexer.HasSet)
			{
				indentWriter.WriteLine($"set => {type.Name}Accessors{typeParameterNames}.set_Item((null as {extensionTargets.SelfTargeting})!, {parameterNames}, value);");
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
					public {{propertyType}} this[{{parameters}}]
					{
				""");
			indentWriter.Indent += 2;

			if (indexer.HasGet)
			{
				indentWriter.WriteLine($"get => {type.Name}Accessors{typeParameterNames}.get_Item(self, {parameterNames});");
			}

			if (indexer.HasSet)
			{
				indentWriter.WriteLine($"set => {type.Name}Accessors{typeParameterNames}.set_Item(self, {parameterNames}, value);");
			}

			indentWriter.Indent -= 2;
			indentWriter.WriteLines(
				"""
					}
				}

				""");
		}
	}

	internal static void BuildAccessor(IndentedTextWriter indentWriter, PropertyModel indexer, ExtensionTargets extensionTargets)
	{
		var propertyType =
			indexer.Type.IsAccessible ?
				indexer.Type.FullyQualifiedName :
				"object";
		var accessorKind =
			indexer.IsStatic ?
				"StaticMethod" :
				"Method";
		var parameters = string.Join(", ",
			indexer.Parameters.Select(parameter => $"{(parameter.Type.IsAccessible ? parameter.Type.FullyQualifiedName : "object")} {parameter.Name}"));

		if (indexer.HasGet)
		{
			if (!indexer.Type.IsAccessible)
			{
				indentWriter.WriteLine(
					$"""[return: global::System.Runtime.CompilerServices.UnsafeAccessorType("{indexer.Type.AccessibleName}")]""");
			}

			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "get_Item")]
				public static extern {{propertyType}} get_Item({{extensionTargets.SelfReference}}, {{parameters}});
				
				""");
		}

		if (indexer.HasSet)
		{
			var propertyAccessor =
				indexer.Type.IsAccessible ?
					"" :
					$"""[global::System.Runtime.CompilerServices.UnsafeAccessorType("{indexer.Type.AccessibleName}")] """;

			indentWriter.WriteLines(
				$$"""
				[global::System.Runtime.CompilerServices.UnsafeAccessor(global::System.Runtime.CompilerServices.UnsafeAccessorKind.{{accessorKind}}, Name = "set_Item")]
				public static extern void set_Item({{extensionTargets.SelfReference}}, {{parameters}}, {{propertyAccessor}}{{propertyType}} value);
				
				""");
		}
	}
}