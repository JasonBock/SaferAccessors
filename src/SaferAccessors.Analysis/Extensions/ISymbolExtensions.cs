using Microsoft.CodeAnalysis;

namespace SaferAccessors.Analysis.Extensions;

internal static class ISymbolExtensions
{
	extension(ISymbol self)
	{
		internal bool IsAccessible(IAssemblySymbol assembly)
		{
			if (self.Kind == SymbolKind.TypeParameter)
			{
				return true;
			}

			if (self.DeclaredAccessibility == Accessibility.Public)
			{
				return true;
			}

			if (self.DeclaredAccessibility == Accessibility.NotApplicable)
			{
				return self.ContainingSymbol.IsAccessible(assembly);
			}

			return self.ContainingAssembly.GivesAccessTo(assembly);
		}
	}
}