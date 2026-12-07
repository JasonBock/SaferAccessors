namespace SaferAccessors.Analysis.IntegrationTests.Referenced;

public class Holder
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	public Holder() { }

	private Holder(Identity value) => 
		this.Value = value;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

#pragma warning disable CA1822 // Mark members as static
	private int ProcessData(Identity identity, string value) => identity.Process(value);
	private void Introspect(string value) { }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	private Identity Value { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
#pragma warning restore CA1822 // Mark members as static
}