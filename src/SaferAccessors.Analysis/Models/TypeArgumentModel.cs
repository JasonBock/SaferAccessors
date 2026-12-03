using Microsoft.CodeAnalysis;

namespace SaferAccessors.Analysis.Models;

internal sealed record TypeArgumentModel(ITypeReferenceModel Type, SymbolKind ContainingKind, uint? Index);