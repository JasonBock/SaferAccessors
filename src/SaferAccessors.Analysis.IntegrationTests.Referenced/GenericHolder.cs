namespace SaferAccessors.Analysis.IntegrationTests.Referenced;

public sealed class GenericHolder<T>
{
#pragma warning disable CA1822 // Mark members as static
	private int ProcessFromType(T value) => new GenericIdentity<T>().Process(value);
	private int ProcessFromTypeUsingIdentity(GenericIdentity<T> value, T data) => value.Process(data);
	private int ProcessFromMethodUsingIdentity<U>(GenericIdentity<U> value, U data) => value.Process(data);
#pragma warning restore CA1822 // Mark members as static
}