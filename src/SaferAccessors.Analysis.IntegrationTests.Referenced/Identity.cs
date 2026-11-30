namespace SaferAccessors.Analysis.IntegrationTests.Referenced;

internal sealed class Identity 
{
#pragma warning disable CA1822 // Mark members as static
	internal int Process(string value) => value.Length;
#pragma warning restore CA1822 // Mark members as static
}