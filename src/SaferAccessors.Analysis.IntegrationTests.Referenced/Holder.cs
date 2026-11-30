namespace SaferAccessors.Analysis.IntegrationTests.Referenced;

public class Holder
{
#pragma warning disable CA1822 // Mark members as static
	private int ProcessData(Identity identity, string value) => identity.Process(value);
	private void Introspect(string value) { }
#pragma warning restore CA1822 // Mark members as static
}