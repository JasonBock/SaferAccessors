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
	public int Id { get; private set; }
}

public class TestWithInstance<T>
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	private T Id { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
}

public class TestWithStatic
{
	private static int Id { get; set; }
}

public class TestWithStatic<T>
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	private static T Id { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
}

public static class TestWithStaticDeclaredOnStaticType
{
	private static int Id { get; set; }
}

public static class TestWithStaticDeclaredOnStaticType<T>
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	private static T Id { get; set; }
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

	//[Test]
	//public static void RoundtripWithMixedAccessibility()
	//{
	//	var test = new TestWithMixedAccessibility();
	//	TestWithMixedAccessibilityExtensions.set_Id(test, 22);
	//	Assert.That(test.Id, Is.EqualTo(22));
	//}

	//[Test]
	//public static void RoundtripInstanceOnGenericType()
	//{
	//	var test = new TestWithInstance<int>
	//	{
	//		Id = 22
	//	};
	//	Assert.That(test.Id, Is.EqualTo(22));
	//}

	//[Test]
	//public static void RoundtripStatic()
	//{
	//	TestWithStatic.Id = 22;
	//	Assert.That(TestWithStatic.Id, Is.EqualTo(22));
	//}

	//[Test]
	//public static void RoundtripStaticOnGenericType()
	//{
	//	TestWithStatic<int>.Id = 22;
	//	Assert.That(TestWithStatic<int>.Id, Is.EqualTo(22));
	//}

	//[Test]
	//public static void RoundtripStaticDeclaredOnStaticType()
	//{
	//	TestWithStaticDeclaredOnStaticType.Id = 22;
	//	Assert.That(TestWithStaticDeclaredOnStaticType.Id, Is.EqualTo(22));
	//}

	//[Test]
	//public static void RoundtripStaticDeclaredOnStaticGenericType()
	//{
	//	TestWithStaticDeclaredOnStaticType<int>.Id = 22;
	//	Assert.That(TestWithStaticDeclaredOnStaticType<int>.Id, Is.EqualTo(22));
	//}
}