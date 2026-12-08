using NUnit.Framework;

namespace SaferAccessors.Analysis.IntegrationTests.IndexerAccessorGeneratorTestTypes;

#pragma warning disable CA1823

public class TestWithInstance
{
	private string data;

	public TestWithInstance(string data) => 
		this.data = data;

	private int this[string key]
	{
		get => this.data.Length;
		set => this.data = key;
	}
}

public class TestWithMixedAccessibility
{
	private string data;

	public TestWithMixedAccessibility(string data) =>
		this.data = data;

	public int this[string key]
	{
		get => this.data.Length;
		private set => this.data = key;
	}
}

public class TestWithInstance<T>
{
	private T data;

	public TestWithInstance(T data) =>
		this.data = data;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	private int this[T key]
	{
		get => this.data!.ToString()!.Length;
		set => this.data = key;
	}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
}

internal static class IndexerAccessorGeneratorTest
{
	[Test]
	public static void RoundtripInstance()
	{
		var test = new TestWithInstance("");
		test["hello"] = 1;
		Assert.That(test["a"], Is.EqualTo(5));
	}

	[Test]
	public static void RoundtripWithMixedAccessibility()
	{
		var test = new TestWithMixedAccessibility("");
		TestWithMixedAccessibilityExtensions.set_Item(test, "hello", 22);
		Assert.That(test["a"], Is.EqualTo(5));
	}

	[Test]
	public static void RoundtripInstanceOnGenericType()
	{
		var test = new TestWithInstance<string>("");
		test["hello"] = 1;
		Assert.That(test["a"], Is.EqualTo(5));
	}
}