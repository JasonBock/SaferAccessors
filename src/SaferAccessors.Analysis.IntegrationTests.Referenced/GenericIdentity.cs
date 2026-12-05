namespace SaferAccessors.Analysis.IntegrationTests.Referenced;

internal sealed class GenericIdentity<T>
{
#pragma warning disable CA1822 // Mark members as static
	internal int Process(T value) => value!.ToString()!.Length;
#pragma warning restore CA1822 // Mark members as static
}