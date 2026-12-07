using Csla;
using NUnit.Framework;
using SaferAccessors.Analysis.IntegrationTests.Referenced;

namespace SaferAccessors.Analysis.IntegrationTests;

internal static class SaferAccessorsGeneratorTests
{
	// TODO: this is just to show that we can see non-public members
	// from a type in another assembly from a NuGet package - in this case, CSLA.
	// I really don't want to run this as a "test" per-se.
	// Arguably, I should publish another package in NuGet that I have control over
	// and reference that, so I'm shielded against any unexpected internal changes.
	[Test]
	[Ignore("Only shows code gen from another package")]
	public static void InvokeFromNuGetPackageReference()
	{
		var context = ApplicationContext.New();
		_ = context._propertyChangedMode;
	}

	[Test]
	public static void CreateWithPrivateTypeUsedInParameter()
	{
		var identityType = Type.GetType("SaferAccessors.Analysis.IntegrationTests.Referenced.Identity, SaferAccessors.Analysis.IntegrationTests.Referenced")!;
		var identity = Activator.CreateInstance(identityType)!;
		var holder = Holder.New(identity);
		Assert.That(holder.Value, Is.SameAs(identity));
	}

	[Test]
	public static void InvokeWithPrivateTypeUsedInParameter()
	{
		var identityType = Type.GetType("SaferAccessors.Analysis.IntegrationTests.Referenced.Identity, SaferAccessors.Analysis.IntegrationTests.Referenced")!;
		var identity = Activator.CreateInstance(identityType)!;
		var holder = new Holder();
		Assert.That(holder.ProcessData(identity, "value"), Is.EqualTo(5));
	}

	[Test]
	public static void InvokeWithGenericPrivateTypeUsedInParameterWithTypeParameter()
	{
		var identityType = Type.GetType("SaferAccessors.Analysis.IntegrationTests.Referenced.GenericIdentity`1, SaferAccessors.Analysis.IntegrationTests.Referenced")!;
		identityType = identityType.MakeGenericType([typeof(string)]);
		var identity = Activator.CreateInstance(identityType)!;
		var holder = new GenericHolder<string>();
		Assert.That(holder.ProcessFromTypeUsingIdentity(identity, "value"), Is.EqualTo(5));
	}

	[Test]
	public static void InvokeWithGenericPrivateTypeUsedInParameterWithMethodParameter()
	{
		var identityType = Type.GetType("SaferAccessors.Analysis.IntegrationTests.Referenced.GenericIdentity`1, SaferAccessors.Analysis.IntegrationTests.Referenced")!;
		identityType = identityType.MakeGenericType([typeof(string)]);
		var identity = Activator.CreateInstance(identityType)!;
		var holder = new GenericHolder<string>();
		Assert.That(holder.ProcessFromMethodUsingIdentity(identity, "value"), Is.EqualTo(5));
	}

	[Test]
	public static void InvokeWithPrivateTypeUsedInProperty()
	{
		var identityType = Type.GetType("SaferAccessors.Analysis.IntegrationTests.Referenced.Identity, SaferAccessors.Analysis.IntegrationTests.Referenced")!;
		var identity = Activator.CreateInstance(identityType)!;
		var holder = new Holder
		{
			Value = identity
		};

		Assert.That(holder.Value, Is.SameAs(identity));
	}
}