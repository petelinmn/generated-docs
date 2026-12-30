---
title: "Modern C#: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 11-modern-csharp
part: 2
tags: [pattern-matching, union-types, switch-expression, collection-expressions, primary-constructor, extension-members, required-members, interview-questions]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Modern C#: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5–6. Code and tests](code/)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory. **Time:** ~1.5 h.

## Union types (C# 15)

A union declares a type whose value is exactly one of the listed **case types** and lets the compiler check `switch` exhaustiveness:

```csharp
public union Pet(Cat, Dog);
public record Cat(string Name);
public record Dog(string Name);

Pet p = new Cat("Tom");                       // implicit conversion from a case type
string d = p switch { Cat c => $"cat {c.Name}", Dog g => $"dog {g.Name}" };   // exhaustive: no discard needed
Console.WriteLine(d);                         // cat Tom
Console.WriteLine(p.Value?.GetType().Name);   // Cat
```

Verified on SDK 11.0.100 (no extra flags). What running established:

- a union is a **struct** (`IsValueType = True`) marked with `UnionAttribute` and implementing `IUnion`;
- the contents are accessed through the `Value` property of type `object?`; for `default(Pet)` it is `null` — an "empty" union is possible, as with any struct;
- a `switch` without a `_` arm over both cases gives no warning; if one case is removed, the compiler reports `CS8509` and names the uncovered case (`Dog`);
- `p is Dog` works as an ordinary type check.

Unions can be generic: `public union Result<T>(Ok<T>, Error);` — verified in [exercise 6](exercises.en.md). This is the most significant extension of the type system in years: before it, variants were modeled with `abstract record` hierarchies or libraries such as OneOf. The feature is new, so check the "What's new in C# 15" page before using it in public APIs.

## Closed hierarchies (C# 15)

The `closed` modifier on a class allows derived classes only in its own assembly, so the compiler knows all direct descendants and checks `switch` exhaustiveness without a `_` arm:

```csharp
Shape s = new Circle(1);
Console.WriteLine(Area(s));                  // 3
Console.WriteLine(typeof(Shape).IsAbstract); // True

static double Area(Shape s) => s switch { Circle c => 3 * c.R * c.R, Square q => q.A * q.A };

public closed class Shape;
public sealed class Circle(double r) : Shape { public double R => r; }
public sealed class Square(double a) : Shape { public double A => a; }
```

Verified: a `closed` class is implicitly abstract (`IsAbstract = True`, `new Shape()` is error `CS0144`, and the explicit `abstract closed` is error `CS9384`); if the `Square` arm is removed, the compiler reports `CS8509` and names `Square`. Unlike a union, the cases are classes of one hierarchy, not arbitrary existing types.

## How patterns are compiled

- A `switch` expression turns into a sequence of tests or, for dense integer constants, a jump table; the compiler builds a decision tree and **does not repeat** identical tests between arms.
- An unreachable arm is error `CS8510`; incomplete coverage is warning `CS8509`; at run time it becomes a `SwitchExpressionException`:

```csharp
static int Half(int x) => x switch { 0 => 0, 2 => 1 };
try { Console.WriteLine(Half(5)); }
catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
```

```text
SwitchExpressionException: Non-exhaustive switch expression failed to match its input.
Unmatched value was 5.
```

- For an `enum`, values outside the enumeration (`(Color)42`) are also an "uncovered" case, so even when all constants are listed, a `switch` without `_` gives warning `CS8524` (the value can be any `int`; verified).
- The patterns `is null` and `is not null` **do not call** an overloaded `==`. Verified on a type whose `==` always returns `true`: `w == null` is `True`, while `w is null` is `False`.

## How primary constructors and collections are compiled

- A primary-constructor parameter used outside initializers becomes a **hidden field** with an unpronounceable name; use it as state deliberately (warning `CS9124` about double storage).
- `[a, ..b, c]` for an array computes the length and copies elements directly; for `List<T>` and `Span<T>` it allocates the needed size and fills it without intermediate collections. For `IEnumerable<T>`/`IReadOnlyList<T>` a hidden type is created (in the verified run — `<>z__ReadOnlyArray`).
- An empty `[]` for an array is `Array.Empty<T>()` (verified: `ReferenceEquals` gives `True`); so reference checks against an "empty" array are unreliable.
- A type without a public parameterless constructor, or with required members, does not satisfy the `new()` constraint: error `CS9040` (verified on a type with `required`).

## Reference: what each release brought

| Version | Features |
|---|---|
| C# 8 | `switch` expressions, property/tuple/positional patterns, `using` declarations, indices and ranges, `IAsyncEnumerable<T>`, nullable reference types |
| C# 9 | `record`, `init`, top-level statements, `and`/`or`/`not` patterns, relational patterns, target-typed `new()` |
| C# 10 | `record struct`, file-scoped namespaces, global usings, nested property patterns, constant interpolated strings |
| C# 11 | `required`, list patterns, raw strings, UTF-8 literals `"…"u8`, generic math, `file` |
| C# 12 | primary constructors for classes and structs, collection expressions, aliases for any types, default lambda parameters, `[InlineArray]` |
| C# 13 | `params` for collections and `Span`, the `Lock` type, the `\e` escape, `partial` properties, `allows ref struct` |
| C# 14 | extension members, the `field` keyword, `?.=`, `nameof(List<>)`, `partial` constructors, implicit `Span` conversions |
| C# 15 | union types, collection expression arguments `with(...)`, labels for `break`/`continue`, extension indexers, closed hierarchies (`closed`), static interface members with bodies on runtimes without default interface implementations, memory safety rules (preview, `LangVersion=preview`) |

The list is based on the "What's new in C#" pages; check individual items against them. Verified by running: switch expressions, list patterns, primary constructors, collection expressions, `required`/`init`, `field`, `?.=`, extension members, `Lock`, inline arrays, aliases, `params ReadOnlySpan<T>`, `nameof` without arguments, `with(...)`, labels and union types.

## Gotchas

**1. `is null` versus `== null`.** Patterns bypass an overloaded `==` (see above): for types with custom equality the results diverge.

**2. Arm order.** A general pattern above a specific one makes the specific one unreachable — `CS8510`:

```csharp
string s = n switch { int => "int", 1 => "one" };   // error CS8510: pattern already handled
```

**3. A primary-constructor parameter is not `readonly`.** It can be assigned inside methods (`balance += amount` in the [basics](basics.en.md)), and that changes the object's state. For immutability copy it into a `readonly` field or a `{ get; }` property.

**4. `required` breaks `new()`.** Generic code with `where T : new()` does not accept types with required members (`CS9040`).

**5. `init` does not protect against reflection or assignment inside the constructor.** It is a compile-time restriction, not a run-time one.

**6. One spread — one pass.** `[..Gen(), ..Gen()]` calls the generator twice; an `IEnumerable<T>` result cannot be cast to `List<T>`.

**7. The assignment `h?.Value = 5` does not evaluate the right-hand side when `h` is `null`.** Side effects on the right will not happen.

**8. `default(Pet)`.** A union struct has `Value == null` by default: a `switch` over the cases only throws `SwitchExpressionException`, while an added arm `null => "empty"` fires (verified). The compiler warns about this (`CS8655`) only when flow analysis sees that the value may be `default`.

**9. The `field` keyword hides a field named `field`.** Since C# 14, inside a property accessor `field` is the synthesized backing field, not your member: warning `CS9258`, and the program silently uses another storage:

```csharp
var c = new C(); c.P = 5;
Console.WriteLine($"{c.P} {c.GetField()}");   // 10 100

class C
{
    private int field = 100;
    public int P { get => field; set => field = value * 2; }   // warning CS9258
    public int GetField() => this.field;
}
```

Inside accessors write `this.field` or `@field`, or rename the member.

**10. `with(...)` comes first.** The element passes arguments to the constructor (capacity, a comparer) and must be the first element of the collection expression:

```csharp
HashSet<string> s = [with(StringComparer.OrdinalIgnoreCase), "a", "A"];
Console.WriteLine(s.Count);                      // 1
List<int> bad = [1, with(capacity: 10), 2];      // error CS9354: with(...) must be the first element
```

## Code review checklist

- A `switch` over a closed set of cases (enum, union, `closed` hierarchy) has a `_` arm that hides newly added cases from the compiler.
- `== null` on types with overloaded equality where `is null` is meant.
- A primary-constructor parameter used as mutable state in methods (`CS9124`) instead of an explicit field or property.
- `required` members on types that generic code creates via `new()`.
- A class hierarchy or `OneOf`-style wrapper where a `union` or a `closed` hierarchy expresses the variants more precisely (C# 15).
- A member named `field` accessed inside property accessors (`CS9258`).
- Collection expressions with spreads of lazy sequences that run twice, or `with(...)` arguments (capacity, comparer) that are missing where they matter.

## Trade-offs and alternatives

| Task | Modern solution | Classic alternative |
|---|---|---|
| "Either-or" variants | union types (C# 15) | an `abstract record` hierarchy + `switch` on type |
| Parsing by data shape | patterns | `if`/`as` chains |
| An immutable model | `record` / `required` + `init` | a constructor with all parameters |
| Validation in a property | `field` | an explicit private field |
| A configurable list | `[..]` | `new List<T> { }` |
| Adding an API to someone else's type | `extension` | a static extension method |

## Interview questions

<details><summary>1. How does a `switch` expression differ from a `switch` statement?</summary>

The expression returns a value, every arm has a result, there is no `break` or fall-through, and the compiler checks exhaustiveness (warning `CS8509`). When no arm matches, a `SwitchExpressionException` is thrown at run time.

</details>

<details><summary>2. What kinds of patterns exist in C#?</summary>

Type, constant, relational, logical (`and`/`or`/`not`), property (including nested), positional (deconstruction), `var`, the discard `_`, list, and `{ }` (not null).

</details>

<details><summary>3. How does `x is null` differ from `x == null`?</summary>

`is null` is a pattern; it does not use an overloaded `==` operator; `== null` calls the overload if there is one. For ordinary types the result is the same; for types with custom equality it may differ.

</details>

<details><summary>4. What is a list pattern and what does `..` do?</summary>

Matching a sequence by length and elements: `[1, _, ..]`. The slice `..` matches any number of elements, can be captured (`.. var rest`) and is allowed once per pattern.

</details>

<details><summary>5. Is a primary-constructor parameter a property?</summary>

No. It is a parameter available throughout the type body; if a method uses it, the compiler creates a hidden field. In a `record` the parameters additionally become public properties.

</details>

<details><summary>6. What is warning CS9124?</summary>

A primary-constructor parameter is both captured into the type's state and used to initialize a property or field: the value is stored twice and can diverge.

</details>

<details><summary>7. What can collection expressions do?</summary>

They create an array, `List<T>`, `Span<T>`, `ImmutableArray<T>`, `IEnumerable<T>` and any type with `[CollectionBuilder]` according to the target type; they support the spread `..`; in C# 15 — the `with(...)` element for constructor arguments.

</details>

<details><summary>8. How does `required` differ from a constructor with parameters?</summary>

`required` forces the caller to set the property in an object initializer without needing a constructor. The downside is that it does not work with the `new()` constraint; constructors that set all required members themselves are marked `[SetsRequiredMembers]`.

</details>

<details><summary>9. What does `init` give and how does it differ from `readonly`?</summary>

An `init` property can be set only in an object initializer, a `with` expression or a constructor; after creation the object is immutable at the compiler level. `readonly` applies to fields and is set only in a constructor.

</details>

<details><summary>10. What is the `field` keyword for?</summary>

It refers to the property's automatic backing field, allowing logic in `get`/`set` without declaring your own field (C# 14).

</details>

<details><summary>11. What is new in extension members compared with extension methods?</summary>

An `extension` block can declare extension **properties**, **static** members and operators, not only methods. Regular extension methods with `this` keep working.

</details>

<details><summary>12. Explain `h?.Value = 5`.</summary>

Null-conditional assignment (C# 14): if `h` is `null`, nothing is executed and the right-hand side is not evaluated; otherwise the assignment happens as usual.

</details>

<details><summary>13. What is a C# 15 union type and how is it better than a hierarchy?</summary>

A value of one of the listed case types, which need no common base type. The compiler checks `switch` exhaustiveness; the cases can be any types (including ones from other libraries). Under the hood it is a struct with a `Value` field.

</details>

<details><summary>14. Trick question: what does `int[] e = []; Console.WriteLine(ReferenceEquals(e, Array.Empty<int>()));` print?</summary>

`True`: an empty collection expression for an array uses the cached `Array.Empty<int>()` (verified). Do not rely on the uniqueness of a reference to an empty array.

</details>

<details><summary>15. Trick question: why does `Create<Req>()` with `where T : new()` not compile if `Req` has a `required` member?</summary>

With `new()` the compiler cannot guarantee that the required members will be set: error `CS9040`. The solution is to remove `required` or the `new()` constraint and pass a `Func<T>` factory.

</details>

<details><summary>16. Trick question: is a `switch` without `_` enough for an `enum` with all values listed?</summary>

The compiler still warns (`CS8524`): an enum value can be any number of the underlying type (`(Color)42`), and at run time a `SwitchExpressionException` will occur. You need a `_` arm.

</details>

## Related materials

- Back: [advanced theory](advanced.en.md). Check yourself: [quiz](quiz.en.md) and [exercises](exercises.en.md).
- [05 · Interfaces, structs, records](../05-interfaces-structs-records/overview.en.md) — records, deconstruction, `init`.
- [08 · Exceptions](../08-exceptions/overview.en.md) — `when` filters, `SwitchExpressionException`.
- [06 · Collections and generics](../06-collections-and-generics/overview.en.md) — the `new()` constraint.
- [12a · Span and Memory](../12a-span-and-memory/overview.en.md) — `Span<T>` as a collection expression target.
- [Python](../../../python/overview.en.md) — `match`/`case` as an analog of patterns.

## Sources

- [What's new in C# 15](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)
- [What's new in C# 14](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14)
- [The `field` keyword](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/field)
- [Patterns: specification](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns)
- [Error CS9040](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/required-member-errors)
