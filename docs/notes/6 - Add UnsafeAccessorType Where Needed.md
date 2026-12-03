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

* DONE - Create an `AccessibleTypeName` as `string?`, only set if `IsAccessible` is `false`, sans generics
* DONE - Create a `IsAccessible` property on `ITypeReferenceModel`
* DONE - Let's restructure the building such that the extension members always forward to the "Accessor" type. That'll make things more consistent
    * DONE - Methods
    * DONE - Properties
    * DONE - Constructors
    * DONE - Fields
* When declarating types in property values, return values and parameters, this can be used to determine if `[UnsafeAccessorType]` should be used.
    * DONE - Methods
    * Properties
    * Constructors
    * Note: Can't do fields
* Now add generics to `AccessibleTypeName`. I'll need to track if a `TypeReferenceModel` is a `TypeKind.TypeParameter` or not, and if it is, does it come from the type or method, and what arity it is. Will need to do a bit of experimenting here to figure this all out. Once this is done, it should "just work".
* Rerun benchmark tests

FUTURE TODO:
* ISSUE ADDED - Add issue for proxy generation when needed.
* Side question: Could we do this?

```c#
[assembly: UnsafeAccessorMap("MyInternalClass, SomeAssembly")]
```

I'm not sure if this is possible, because I'm not sure if the compiler could resolve that type during source generation time.