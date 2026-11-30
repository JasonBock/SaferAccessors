* This doesn't work with fields, so ignore them. Only for constructors, methods, and properties
* Doesn't work with `ref` returns
* Value types are not supported
* Generics (and everything in this library is open) must use the `!0` or `!!0` syntax - e.g. `"System.Collections.Generic.List``1[[!0]]"`

Wild idea: what if I create a "proxy" extension API for inaccessible types to make it easier for users to create and manipulate instances of those types? For example, let's say we had this:

```c#
internal class Identity 
{ 
    internal string Id { get; set; }
}

public class Holder
{
    private void ProcessData(Identity data) { }
}
```

The resulting `extern` will look something like this:

```c#
extension(Holder self)
{
    [UnsafeAccessor(...)]
    private extern void ProcessData([UnsafeAccessorType("global::Identity")] object data);
}
```

That parameter type **must** be `object`, because the caller can't see `Identity`. However, this puts them into a position where they have to fall back to Reflection to pass in an instance of `data` with the `Id` property set:

```c#
var identityType = Type.GetType("Identity");
var identityInstance = Activator.CreateInstance(identityType);
var identityIdProperty = identityType.GetProperty("Id");
identityIdProperty.SetValue(identityInstance, [ "some value" ]);

var holder = new Holder();
holder.ProcessData(identityInstance);
```

This has all the trappings of Reflection: very brittle, very slow, etc. etc. ad nauseum.

Generating a proxy type might look something like this:

```c#
/// Provides a wrapper around "global::Identity"
public sealed class IdentityProxy
{
    public IdentityProxy() => this.Target = ObjectExtensions.New();

    public string Id
    {
        get => this.Target.GetId();
    }

    /// Gets a reference to the wrapped instance of "global::Identity"
    public object Target { get; private set; }

    private static class ObjectExtensions
    {
        [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
        [return: UnsafeAccessorType("global::Identity")]
        public extern static object New();

        extension(object self)
        {
            [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Id")]
            public static extern string GetId([UnsafeAccessorType("Identity")] object instance);
        }
    }
}
```

What this would give the caller the ability to do is this:

```c#
var identityProxy = new IdentityProxy();
identityProxy.Id = "some value";

var holder = new Holder();
holder.ProcessData(identityProxy.Target);
```

Everything is type-safe up until we have to get the `Target` value, but that's fine.

That would be very cool, but that's a feature unto itself, so I'll add an issue to the backlog for this.

Anyway ...

BTW go back into the Discord channel and find my question about `extension` definitions and `extern` methods.

Question about [UnsafeAccessor] and generics. I can create extension methods marked with extern for members that exist on non-generic types. But if the type is generic, it doesn't work. I have to resort to using a static generic class and pass in the instance value explicitly. I feel like the extension definition approach should work as it's effectively a static method as well, but I could be missing something.

Is there a reason why this doesn't work? Or should it?

.NET Lab example link: https://lab.razor.fyi/#vVJLSgNBEEV0kemVeIIiqxkIg_skEyRIgj-CGREUwXZSSRp6ukNXT1RCjqUX8ALewQuIJ5CYz0wmn4WCq-7XVNf7VLGvAmMto3uGx35EBx-FhITqQfuZLMZllkX-ZaKsiNGv63ggJJo2mqGIkMqMDbmBgdEREmkDVVD4CK05dr0yq2tFWqJ_bYTFM6HQXZT7dS6jRHKLbrGJUuqi581a9lChEVEr17mRe66QNUL1gvVE-eqjaHrS_FtGQJ6wBBlJq63z5RusDJIHKSKIJCdKY2EjBgAwMGLILYJQFtLvU2kw5DJBD6rB9OY30DY59eu6gxOz41zvlWDCYCtLmCeoLTNArQaHWRqy3K46OX6yqEhoRWzEHJwjN50boex6zBkxx7m9UsS7OJ-CuwxPher452j7ulOCCx4jVKG4EFz07pjjzLRMeIzalluZOeNN4vNRbfBQCYOVBaqEwf8ZCn_hJd3wxfz_KvJnh5ao16rdFFUJUh_jk12TqBun8Pr2-f7S39-73_kG

* DONE - Create an `AccessibleTypeName` as `string?`, only set if `IsAccessible` is `false`, sans generics
* DONE - Create a `IsAccessible` property on `ITypeReferenceModel`
* DONE - Let's restructure the building such that the extension members always forward to the "Accessor" type. That'll make things more consistent
    * DONE - Methods
    * DONE - Properties
    * DONE - Constructors
    * DONE - Fields
* When declarating types in property values, return values and parameters, this can be used to determine if `[UnsafeAccessorType]` should be used.
    * Methods
    * Properties
    * Constructors
    * Note: Can't do fields
* Now add generics to `AccessibleTypeName`
* Rerun benchmark tests

FUTURE TODO:
* ISSUE ADDED - Add issue for proxy generation when needed.