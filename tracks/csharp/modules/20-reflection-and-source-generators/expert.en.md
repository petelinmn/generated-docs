---
title: "Reflection and source generators: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 20-reflection-and-source-generators
part: 3
tags: [reflection, metadata, trimming, native-aot, assembly-load-context, roslyn, source-generators, interceptors, unsafe-accessor, interview-questions]
versions: ".NET 11, C# 15; Microsoft.CodeAnalysis.CSharp 4.14.0"
status: verified
updated: 2026-12-30
---

# Reflection and source generators: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5–6. Code and tests](code/)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory. **Time:** ~1.5 h.

## Metadata and the Type object

Every .NET assembly contains **metadata** next to the IL: tables of types, methods, fields, properties, attributes, references to other assemblies. Reflection reads these tables and builds the objects `Type`, `MethodInfo`, `PropertyInfo`, `FieldInfo`. A `Type` for one type exists in the application domain as a **single instance**: `typeof(Foo) == new Foo().GetType()`, and it is the same reference (verified: `ReferenceEquals` → `True`). A member has a `MetadataToken` (verified: non-zero), a type has a `Module` and an `Assembly`.

- **Lookup by name.** Names are case-sensitive: `GetProperty("name")` for the property `Name` returned `null`; with `BindingFlags.IgnoreCase` it found it (verified).
- **Default flags.** `GetProperties()` without flags means `Public | Instance | Static`: for a class with a public `A`, a private `B` and a public static `Count` it returned `A, Count`, and `Public | NonPublic | Instance` gave `A, B` (verified). Once you pass flags, you must name both `Instance`/`Static` and `Public`/`NonPublic` yourself. Static members are read with `GetValue(null)` (verified: `3`).
- **Overloads.** `GetMethod("Over")` with two overloads throws `AmbiguousMatchException`; you must specify the parameter types (verified).
- **Creation.** `Activator.CreateInstance(typeof(NoDefault))` without a suitable constructor — `MissingMethodException` (verified).
- **Type names.** `Type.GetType` takes a name; core library types are found without naming the assembly (`System.Collections.Generic.List`1` → `List`1`: verified), types of the calling assembly too (`Type.GetType("Person")` found the type), while types of other assemblies must be given with the assembly name (`"Foo, m20"`). A nested type is written with `+`: `Type.GetType("Outer+Inner")` (verified).
- **Nullable.** Boxing an `int?` with a value gives an object of type `Int32` — `boxed.GetType().Name` is `Int32`, while `typeof(int?)` is `Nullable`1` (verified); `Nullable.GetUnderlyingType` helps determine the original type.
- **Nullable reference types.** `string` and `string?` are the same `Type`; the annotation lives in attributes and is read by `NullabilityInfoContext`: for `string A` and `string? B` `Create(p).ReadState` gave `NotNull` and `Nullable` (verified).
- **Attribute inheritance.** `GetCustomAttribute<T>()` on a derived class looks at base classes too, but only for attributes with `AttributeUsage(Inherited = true)` (the default): an attribute with `Inherited = false` on the base class was not found on the derived one (verified).

## How a reflection call executes

`MethodInfo.Invoke` takes an `object[]` array, boxes value-type arguments, checks they match and calls the method; the result is boxed back. An exception inside the method is wrapped in a `TargetInvocationException` (verified). In modern versions the runtime uses generated IL for frequent calls instead of a slow universal branch, but the cost stays higher than a direct call. Allocations per call of `string Greet(string)` (verified, Release): a direct call and a delegate — `40 B` (the result string itself), `Invoke(person, ["x"])` — `72 B`, that is plus `32 B` for the argument array; `Invoke` with a prepared array — `40 B`. Reading an `int` property through `GetValue` allocated `24 B` (boxing the result), a `string` one — `0 B`. See also the [advanced theory](advanced.en.md#the-cost-of-reflection-and-speeding-it-up).

## Fast and direct access: `MethodInvoker` and `UnsafeAccessor`

| Tool | Since | What it gives |
|---|---|---|
| `MethodInvoker.Create(method)`, `ConstructorInvoker.Create(ctor)` | .NET 8 | a reusable invoker; overloads `Invoke(obj, a1, a2, …)` with up to 4 arguments need no `object[]` (`Span<object?>` for more) |
| `[UnsafeAccessor(kind, Name = …)] static extern` | .NET 8 | the compiler-bound access to a private field, method or constructor without reflection: AOT-friendly and as fast as a direct call |
| `[UnsafeAccessorType("Type, Assembly")]` on a parameter or return value | .NET 10 | the same for a type that is itself inaccessible at compile time |

```csharp
static class Acc
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_secret")] public static extern ref int Secret(Person p);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Hidden")] public static extern string Hidden(Person p);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)] public static extern Person Make(string name, int age = 0);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_st")] public static extern ref string StaticSecret(Person? p);
}

var inv = MethodInvoker.Create(typeof(Person).GetMethod("Greet")!);
Console.WriteLine(inv.Invoke(person, "Yo"));   // Yo, A
Acc.Secret(person) = 42;                         // writes the private field through a ref
```

Verified: `MethodInvoker` allocated only the result string (`40 B` — like a direct call), `ConstructorInvoker` created an object; `UnsafeAccessor` read `_secret` (`7`), wrote `42` through `ref`, called a private method and a constructor, read a static field (the first parameter is of the declaring type, passed as `null`), with `0 B` per field read. With `UnsafeAccessorType("Hidden")` an object of a non-public class was created and its field read (`11`). The names are checked only at run time: a typo gives `MissingFieldException`/`MissingMethodException` on the first call.

## Expression trees

`Expression.Lambda(...).Compile()` generates IL (a dynamic method) at run time and returns a delegate; `Compile(preferInterpretation: true)` creates an interpreted variant with no code generation (verified: both returned `7`) — a fallback for environments without dynamic compilation. A tree is immutable; typical nodes: `Constant`, `Parameter`, `Property`, `Call`, `Add`, `Assign`, `Block`, `Lambda`. `IQueryable<T>` keeps a tree that a provider translates into another language (SQL).

## Trimming and Native AOT

Trimming removes code unreachable by call analysis. Reflection **breaks** the analysis: an application may reach by string a type that trimming cannot see. So annotations are used:

| Annotation | Meaning |
|---|---|
| `[DynamicallyAccessedMembers(...)]` | a parameter or field whose members will be reached by reflection — keep them |
| `[RequiresUnreferencedCode]` | the method is unsafe under trimming (warning `IL2026` to the caller) |
| `[RequiresDynamicCode]` | the method needs code generation (warning `IL3050`) |
| `[DynamicDependency(...)]` | keep a member that is reached only by name |
| `[UnconditionalSuppressMessage]` | suppress a warning, taking responsibility |

The solution for AOT is **source generators**: they replace reflection with code visible to the compiler (`JsonSerializerContext`, `[GeneratedRegex]`, `[LoggerMessage]`). In Native AOT `RuntimeFeature.IsDynamicCodeSupported == false` ([19 · Performance](../19-performance/expert.en.md#native-aot)). Verified by publishing with the `mcr.microsoft.com/dotnet/sdk:11.0-aot` image: `Reflection.Emit` (`AssemblyBuilder.DefineDynamicAssembly`) throws `PlatformNotSupportedException: Dynamic code generation is not supported on this platform.`, while `Expression.Compile()` **works, but through the interpreter** (it returned `7`; the delegate's method is not a `DynamicMethod`) — correct, but slow. The analyzers report problems already at build time: `IL2026` for a call to a `[RequiresUnreferencedCode]` method, `IL3050` for `[RequiresDynamicCode]` (`DefineDynamicAssembly`), `IL2057` for `Type.GetType` with a non-constant string (verified on a file-based app, where `PublishAot=true` turns the analyzers on).

## Loading assemblies

`Assembly.Load`, `Assembly.LoadFrom` and `AssemblyLoadContext` load assemblies at run time; an `AssemblyLoadContext` isolates plugins with their own dependency versions and allows unloading the context (collectible). `MetadataLoadContext` reads an assembly's metadata **without executing** its code — for analysis tools.

Type identity includes the load context. Verified: the same file loaded into `new AssemblyLoadContext("plugins", isCollectible: true)` gave another `Assembly` object, the type `Holder` from it is not equal to `typeof(Holder)`, and `IsAssignableFrom` returned `False` — so a plugin contract (an interface) must be loaded once, in the default context, and shared. After `Unload()` and a few `GC.Collect()` a `WeakReference` to the context became dead (`unloaded: True`): unloading is cooperative and completes only when no references to the context's types and objects remain.

## How a generator works

The Roslyn compiler goes in order: it parses the sources (the syntax tree), builds the semantic model, runs the generators, **adds their files to the compilation** and emits the assembly. A generator sees syntax and symbols but cannot change existing code — only add new files; so classes must be `partial`. Requirements: the generator is deterministic, uses no disk or network, and is built for `netstandard2.0` (it is loaded into the compiler and IDE process). An incremental pipeline (`IIncrementalGenerator`) describes the transformations as a graph; the compiler remembers intermediate results and recomputes only what changed, provided the models are comparable by value (`record`, tuples, `ImmutableArray`) — that is why `ISymbol`/`SyntaxNode` are not kept in models.

Differences from related mechanisms: an **analyzer** (`DiagnosticAnalyzer`) reports diagnostics and does not create code; a **code fix** offers an edit; a generator adds code; **interceptors** replace calls at compile time.

## Interceptors

An interceptor is a method that the compiler calls **instead of** a specific call in the source, pointed to by `[InterceptsLocation]`. Shipped experimentally in .NET 8, stable since the .NET 9.0.2xx SDK. The platform uses them for AOT: the Request Delegate Generator of Minimal API, the configuration binder generator and others.

- The project opts in by namespace: `<InterceptorsNamespaces>$(InterceptorsNamespaces);Gen.Interceptors</InterceptorsNamespaces>` (`InterceptorsPreviewNamespaces` is an alias). Without it — error `CS9137` with a hint which property to add (verified).
- The generator gets the location through `SemanticModel.GetInterceptableLocation(invocation)` and the ready attribute text through `GetInterceptsLocationAttributeSyntax()`; the attribute is `InterceptsLocationAttribute(int version, string data)`, where `data` is an opaque base64 string (a file checksum and a position). The attribute is not in the BCL: the generator declares it itself as a `file` class in `System.Runtime.CompilerServices`.
- Only ordinary methods are intercepted (not constructors, properties, operators, local functions); the interceptor must not be in a generic type, its signature must match (an instance method is intercepted by an extension method with `this`), two interceptors of one call are an error.

```csharp
// part of an IIncrementalGenerator: every call Greeter.Hello(...) becomes Intercepted(...)
var calls = context.SyntaxProvider.CreateSyntaxProvider(
    static (n, _) => n is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Hello" } },
    static (ctx, ct) =>
    {
        var inv = (InvocationExpressionSyntax)ctx.Node;
        if (ctx.SemanticModel.GetSymbolInfo(inv, ct).Symbol is not IMethodSymbol { ContainingType.Name: "Greeter" }) return null;
        return ctx.SemanticModel.GetInterceptableLocation(inv, ct)?.GetInterceptsLocationAttributeSyntax();
    }).Where(static a => a is not null).Collect();
```

Verified: with the generated file `Interceptors.g.cs` (the `file` attribute, the class `static file class HelloInterceptors` with two lines `[InterceptsLocation(1, "…")]` and the method `Intercepted(this Greeter g, string name)`) the program printed `intercepted Ann` and `intercepted Bob` instead of `hello …`.

## Reference

| What | API |
|---|---|
| A type | `typeof`, `GetType()`, `Type.GetType`, `Assembly.GetTypes()` |
| Members | `GetProperties/GetMethods/GetFields/GetConstructors`, `BindingFlags` |
| Creating and calling | `Activator.CreateInstance`, `ConstructorInfo.Invoke`, `MethodInfo.Invoke`, `PropertyInfo.GetValue/SetValue` |
| Generics | `MakeGenericType`, `GetGenericArguments`, `IsGenericTypeDefinition` |
| Attributes | `GetCustomAttribute<T>`, `AttributeUsage` |
| Fast access | `Delegate.CreateDelegate`, `Expression…Compile()`, `MethodInvoker`, `ConstructorInvoker` (.NET 8) |
| Private access without reflection | `[UnsafeAccessor]` (.NET 8), `[UnsafeAccessorType]` (.NET 10) |
| Fields and properties | `FieldInfo.GetValue/SetValue`, `PropertyInfo.CanWrite`, `NullabilityInfoContext` |
| Loading | `Assembly.Load*`, `AssemblyLoadContext`, `MetadataLoadContext` |
| AOT annotations | `DynamicallyAccessedMembers`, `DynamicDependency`, `RequiresUnreferencedCode`, `RequiresDynamicCode` |
| Run-time checks | `RuntimeFeature.IsDynamicCodeSupported`, `IsDynamicCodeCompiled` |
| Generators | `IIncrementalGenerator`, `ForAttributeWithMetadataName`, `CreateSyntaxProvider`, `RegisterPostInitializationOutput`, `RegisterSourceOutput`, `ReportDiagnostic` |
| Interceptors | `InterceptsLocationAttribute(int, string)`, `GetInterceptableLocation`, `<InterceptorsNamespaces>` |

## Gotchas

**1. Name case.** `GetProperty("name")` returned `null` (verified).

**2. Ambiguous overloads.** `AmbiguousMatchException` (verified).

**3. `TargetInvocationException`.** The real error is in `InnerException` (verified).

**4. Private members without `NonPublic`.** `GetField("_s")` and `GetMethod("H")` for private members returned `null`; with `NonPublic | Instance` the method was found (verified).

**5. Reflection and trimming/AOT.** A dynamically found type may be removed: annotate or move to a generator.

**6. Boxing and arrays.** `GetValue` of an `int` allocated `24 B`, `Invoke` adds `32 B` for the argument array (verified).

**7. Strings instead of `nameof`.** Renaming silently breaks reflective code.

**8. Generators: unescaped `{`/`}` in a generated interpolated string** give compile errors in the generated file: with `" { "` instead of `" {{ "` the build reported `CS1073` (unexpected token `{`) and `CS1525` for each marked class (verified).

**9. A generator without a `partial` class.** A closed class cannot be extended.

**10. `static readonly` cannot be changed by reflection.**

```csharp
public class Ro { public readonly int X = 1; public static readonly int Y = 1; }

typeof(Ro).GetField("X")!.SetValue(ro, 5);      // works: ro.X == 5
typeof(Ro).GetField("Y")!.SetValue(null, 5);    // FieldAccessException
```

Verified: an instance `readonly` field changed, while the static one threw `FieldAccessException: Cannot set initonly static field 'Y' after type 'Ro' is initialized.` — the JIT may already have embedded its value as a constant.

**11. `init` does not protect against reflection.** `SetValue` on an `init` property after the object is created worked (`1` → `2`, verified): `init` is a compiler restriction (a `modreq` on the setter), not a run-time one.

**12. One type in two load contexts is two types.** A type from a plugin context is not assignable to the "same" interface of the default context (`IsAssignableFrom` → `False`, verified): the casts fail with `InvalidCastException`.

**13. `Expression.Compile()` in Native AOT** does not fail but is interpreted (verified) — a performance trap, not a correctness one.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Reflection | flexible, simple | slow, not for AOT, no compiler checks |
| Cached delegates / `Expression.Compile` | fast after warm-up | harder, code generation (not AOT) |
| Source generator | zero run-time cost, AOT | harder to write and debug, `netstandard2.0` |
| Hand-written code | simple, transparent | a lot of repetition |
| Interfaces and polymorphism | type-safe | do not replace metadata-based discovery |

## Code review checklist

- Are `Type`/`MethodInfo`/`PropertyInfo` and the delegates built from them cached instead of looked up on every call?
- Are names taken with `nameof` rather than string literals; are `BindingFlags` complete (`Instance`/`Static` and `Public`/`NonPublic`)?
- Is `TargetInvocationException` unwrapped (`InnerException`, `ExceptionDispatchInfo.Capture(...).Throw()`) rather than logged as is?
- Is the code trimming- and AOT-safe: annotations `[DynamicallyAccessedMembers]`/`[RequiresUnreferencedCode]` present, no suppressed `IL2026`/`IL3050` without a reason; would a source generator remove the reflection altogether?
- Is access to private members limited to tests and infrastructure, and done through `[UnsafeAccessor]` rather than `BindingFlags.NonPublic` in hot paths?
- Generator: `IIncrementalGenerator`, models comparable by value (no `ISymbol`/`SyntaxNode`), `netstandard2.0`, errors reported through `Diagnostic` rather than exceptions, braces escaped in generated text, a snapshot test.
- Plugins: contracts loaded once in the default context, `AssemblyLoadContext` collectible only if unloading is really needed.

## Interview questions

<details><summary>1. What is reflection and why is it needed?</summary>

Reading type metadata and accessing members by name at run time: serializers, ORMs, DI, plugins, test frameworks. The price is speed and the loss of compiler checks.

</details>

<details><summary>2. How do you get a `Type` object?</summary>

`typeof(T)`, `obj.GetType()`, `Type.GetType(string)`, `assembly.GetTypes()`. For one type in an application the `Type` is the same one (verified: `ReferenceEquals`).

</details>

<details><summary>3. What is `BindingFlags`?</summary>

An enumeration that says which members to look for: `Public`, `NonPublic`, `Instance`, `Static`, `DeclaredOnly`, `IgnoreCase`. By default — public instance and static members.

</details>

<details><summary>4. How do you speed up reflection calls?</summary>

Cache `MethodInfo`/`PropertyInfo`, create typed delegates (`Delegate.CreateDelegate`) or compile expressions; for AOT — a generator.

</details>

<details><summary>5. What is an expression tree?</summary>

Data that describes a lambda (`Expression<Func<…>>`): it can be analyzed (a property name, SQL) and compiled into a delegate.

</details>

<details><summary>6. How does an attribute differ from an ordinary class?</summary>

Metadata attached to a code element; it does nothing itself, and is read by reflection or the compiler (a generator).

</details>

<details><summary>7. What is a source generator?</summary>

A compiler component that during the build analyzes code and adds source files. It works at compile time, so it has no run-time cost and is AOT-compatible.

</details>

<details><summary>8. Why is a generator built for `netstandard2.0`?</summary>

It is loaded into the compiler and IDE process, which run on different runtimes, so the lowest common denominator is taken.

</details>

<details><summary>9. What does an "incremental" generator mean?</summary>

A pipeline of transformations with caching: the compiler repeats only the stages whose input changed; models must be comparable by value, without symbols and syntax nodes.

</details>

<details><summary>10. Why must a generated class be `partial`?</summary>

A generator cannot change existing code, it only adds files; `partial` lets it extend the same type.

</details>

<details><summary>11. Trick question: `typeof(int?)` and `boxed.GetType()` for `int? n = 5`. Are they equal?</summary>

No: `typeof(int?)` is `Nullable<int>`, while `GetType()` on the boxed value gives `Int32`: when a `Nullable<T>` with a value is boxed, the value itself is boxed (verified).

</details>

<details><summary>12. Trick question: why did `GetProperty("name")` return `null` although the property `Name` exists?</summary>

The lookup is case-sensitive; you need `BindingFlags.IgnoreCase` or the exact name (better `nameof(Person.Name)`).

</details>

<details><summary>13. Trick question: the application works in Debug but crashes on reflection after publishing with trimming. Why?</summary>

Trimming removed code visible only by string names. You need annotations (`DynamicallyAccessedMembers`, `[DynamicDependency]`) or replacing reflection with a generator.

</details>

<details><summary>14. How do `MethodInvoker` and `UnsafeAccessor` differ from `MethodInfo.Invoke`?</summary>

`MethodInvoker` (.NET 8) is still reflection, but reusable and without an `object[]` for up to 4 arguments (verified: only the result string was allocated). `UnsafeAccessor` is not reflection: the runtime binds an `extern` method directly to the private member, so access is as fast as a direct call and works in Native AOT; names are checked at the first call.

</details>

<details><summary>15. What are interceptors and how are they enabled?</summary>

A compile-time replacement of a specific call with another method: a generator emits a method with `[InterceptsLocation(version, data)]` obtained from `GetInterceptableLocation`. Stable since the .NET 9.0.2xx SDK; a project opts in per namespace with `<InterceptorsNamespaces>`, otherwise `CS9137` (verified).

</details>

<details><summary>16. Trick question: does `Expression.Compile()` throw in Native AOT?</summary>

No: it falls back to the interpreter and returns a correct, but slower delegate (verified: `7`). `Reflection.Emit` does throw `PlatformNotSupportedException` (verified).

</details>

<details><summary>17. Trick question: a plugin type implements `IPlugin`, but `typeof(IPlugin).IsAssignableFrom(t)` is `false`. Why?</summary>

The plugin context loaded its own copy of the contract assembly: a type's identity includes its `AssemblyLoadContext` (verified: the same file in two contexts gives unequal types). The contract assembly must be resolved from the default context.

</details>

## Related materials

- Back: [advanced theory](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [19 · Performance](../19-performance/overview.en.md) — Native AOT and the cost of dynamic code.
- [13 · DI, configuration, logging](../13-di-config-logging/overview.en.md) — DI and `[LoggerMessage]`.
- [07 · LINQ](../07-linq/overview.en.md) — `IQueryable<T>` and expression trees.
- [11 · Modern C#](../11-modern-csharp/overview.en.md) — `partial` types.
- [Python](../../../python/overview.en.md) — dynamic introspection by default.

## Sources

- [Metadata and reflection](https://learn.microsoft.com/dotnet/fundamentals/reflection/overview)
- [Prepare libraries for trimming](https://learn.microsoft.com/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
- [`AssemblyLoadContext`](https://learn.microsoft.com/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [Incremental generators cookbook](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [Interceptors (Roslyn design document)](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
- [`UnsafeAccessorAttribute`](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute)
- [`MethodInvoker`](https://learn.microsoft.com/dotnet/api/system.reflection.methodinvoker)
- [Native AOT limitations](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#limitations-of-native-aot-deployment)
