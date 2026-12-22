---
title: "Exceptions Reference for .NET: Basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 08a-exceptions-catalog
part: 1
tags: [exceptions, exception-hierarchy, argument-validation, throw-helpers, throw-expression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exceptions Reference for .NET: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Exceptions](../08-exceptions/basics.en.md) — `try`/`catch`/`finally` · **Time:** ~1.5 h

[Module 08](../08-exceptions/overview.en.md) explains how `try`, `catch` and `finally` work. This is a **reference**: which exceptions the standard library throws and why, how the hierarchy is built, which helper methods validate arguments, and how to throw exceptions in an expression. Syntax, rethrowing, asynchronous code and custom types are in the [advanced theory](advanced.en.md); events, special cases, cost and the full table of types are in the [expert theory](expert.en.md). The examples are in [code/Examples](code/Examples/Ex01_Catalog.cs), the tests run with `dotnet test` in `code/`.

## Topic map

| Question | Where the answer is |
|---|---|
| What is this exception and where does it come from? | [hierarchy](#hierarchy), [typical causes](#typical-causes) |
| How to validate arguments? | [`ThrowIf…` methods](#argument-validation-with-throwif-methods) |
| How to throw an exception in an expression? | [throw expression](#the-throw-expression) |
| How to catch and rethrow? | [advanced theory](advanced.en.md) |
| What does the file system throw? | [input and output errors](#input-and-output-errors) |

## Hierarchy

All exceptions inherit from `System.Exception`. Almost all standard library types descend from `SystemException`; custom exceptions inherit directly from `Exception` ([why](advanced.en.md#custom-exceptions)). The chain of base types can be obtained with reflection:

```csharp
// The chain of base types, from the exception up to System.Exception.
public static string Chain(Type type)
{
    var names = new List<string>();
    for (var t = type; t is not null; t = t.BaseType) names.Add(t.Name);
    return string.Join(" > ", names.TakeWhile(n => n != "Object"));
}

public static string[] Hierarchies() =>
[
    Chain(typeof(ArgumentNullException)),
    Chain(typeof(FileNotFoundException)),
    Chain(typeof(ObjectDisposedException)),
    Chain(typeof(TaskCanceledException)),
    Chain(typeof(KeyNotFoundException)),
    Chain(typeof(OverflowException)),
];
```

Result:

```text
ArgumentNullException > ArgumentException > SystemException > Exception
FileNotFoundException > IOException > SystemException > Exception
ObjectDisposedException > InvalidOperationException > SystemException > Exception
TaskCanceledException > OperationCanceledException > SystemException > Exception
KeyNotFoundException > SystemException > Exception
OverflowException > ArithmeticException > SystemException > Exception
```

The hierarchy gives the catching rules: `catch (ArgumentException)` also catches `ArgumentNullException`; `catch (IOException)` — `FileNotFoundException` too; `catch (OperationCanceledException)` — `TaskCanceledException` too; `catch (InvalidOperationException)` — `ObjectDisposedException` too. Put specific types above general ones.

| Group | Base type | Meaning |
|---|---|---|
| Argument errors | `ArgumentException` | a method got an invalid value: `ArgumentNullException`, `ArgumentOutOfRangeException` |
| State errors | `InvalidOperationException` | the call does not fit the current state of the object: `ObjectDisposedException` |
| Arithmetic | `ArithmeticException` | `OverflowException`, `DivideByZeroException`, `NotFiniteNumberException` |
| Input/output | `IOException` | files, streams, network: `FileNotFoundException`, `DirectoryNotFoundException`, `EndOfStreamException` |
| Cancellation | `OperationCanceledException` | cancellation is not a failure: `TaskCanceledException` |
| Format | `FormatException` | the string does not match the format |

## Typical causes

The table below is the result of a run: the mistake and the exception type it really produces.

```csharp
// What really throws: the exception type name for each everyday mistake.
public static (string Mistake, string Type)[] Causes()
{
    string? text = null;
    int[] array = new int[2];
    var list = new List<int> { 1 };
    var dict = new Dictionary<string, int>();
    object boxed = "text";
    int zero = 0, index = 5;
    object[] strings = new string[1];
    int? none = null;

    return
    [
        Throws("text.Length on null", () => text!.Length),
        Throws("array[5]", () => array[index]),
        Throws("list[5]", () => list[index]),
        Throws("dict[\"x\"]", () => dict["x"]),
        Throws("int.Parse(\"x\")", () => int.Parse("x", CultureInfo.InvariantCulture)),
        Throws("int.Parse(\"99999999999\")", () => int.Parse("99999999999", CultureInfo.InvariantCulture)),
        Throws("(int)boxed string", () => (int)boxed),
        Throws("1 / zero", () => 1 / zero),
        Throws("checked(int.MaxValue + 1)", () => checked(int.MaxValue + index - 4)),
        Throws("new int[-1]", () => new int[index - 6].Length),
        Throws("strings[0] = 1", () => { strings[0] = 1; return 0; }),
        Throws("none.Value", () => none!.Value),
        Throws("Enumerable.Empty<int>().First()", () => Enumerable.Empty<int>().First()),
        Throws("Stack<int>().Pop()", () => new Stack<int>().Pop()),
        Throws("\"abc\".Substring(5)", () => "abc".Substring(index).Length),
        Throws("Guid.Parse(\"x\")", () => Guid.Parse("x").GetHashCode()),
        Throws("Enum.Parse<DayOfWeek>(\"Funday\")", () => (int)Enum.Parse<DayOfWeek>("Funday")),
        Throws("new Uri(\"not a uri\")", () => new Uri("not a uri").Port),
        Throws("foreach + list.Add", () => { foreach (var x in list) list.Add(x); return 0; }),
        Throws("new byte[int.MaxValue]", () => new byte[int.MaxValue].Length),
    ];

    static (string, string) Throws<T>(string mistake, Func<T> action)
    {
        try { action(); return (mistake, "no exception"); }
        catch (Exception e) { return (mistake, e.GetType().Name); }
    }
}
```

| Mistake | Exception |
|---|---|
| `text.Length` when `text == null` | `NullReferenceException` |
| `array[5]` with length 2 | `IndexOutOfRangeException` |
| `list[5]` with one element | `ArgumentOutOfRangeException` |
| `dict["x"]`, no such key | `KeyNotFoundException` |
| `int.Parse("x")` | `FormatException` |
| `int.Parse("99999999999")` | `OverflowException` |
| `(int)boxed` with a string in the `object` | `InvalidCastException` |
| `1 / zero` for `int` | `DivideByZeroException` |
| `checked(int.MaxValue + 1)` | `OverflowException` |
| `new int[-1]` | `OverflowException` |
| `strings[0] = 1` for an `object[]` created as `string[]` | `ArrayTypeMismatchException` |
| `Nullable<int>.Value` when `null` | `InvalidOperationException` |
| `Enumerable.Empty<int>().First()` | `InvalidOperationException` |
| `new Stack<int>().Pop()` | `InvalidOperationException` |
| `"abc".Substring(5)` | `ArgumentOutOfRangeException` |
| `Guid.Parse("x")` | `FormatException` |
| `Enum.Parse<DayOfWeek>("Funday")` | `ArgumentException` |
| `new Uri("not a uri")` | `UriFormatException` |
| `list.Add` inside a `foreach` over that list | `InvalidOperationException` |
| `new byte[int.MaxValue]` | `OutOfMemoryException` |

Two hints for reading the table. The array indexer (`IndexOutOfRangeException`) and the `List<T>` indexer (`ArgumentOutOfRangeException`) throw different types. `InvalidOperationException` is the catch-all for state violations: an empty collection, a change during enumeration, an empty `Nullable`.

## Input and output errors

```csharp
// File system failures: which type for which situation.
public static string[] IoFailures()
{
    var missing = Path.Combine(Path.GetTempPath(), "learn-08a-" + Guid.NewGuid().ToString("N"));
    string Name(Action a)
    {
        try { a(); return "no exception"; }
        catch (Exception e) { return e.GetType().Name; }
    }

    var folder = Directory.CreateDirectory(missing);
    try
    {
        return
        [
            Name(() => File.ReadAllText(Path.Combine(missing, "a.txt"))),                     // file absent
            Name(() => File.ReadAllText(Path.Combine(missing, "no-dir", "a.txt"))),           // folder absent
            Name(() => File.ReadAllText(missing)),                                            // a directory, not a file
            Name(() => File.ReadAllText("bad\0name")),                                        // invalid path
            Name(() => { var p = Path.Combine(missing, "x"); File.WriteAllText(p, ""); new FileStream(p, FileMode.CreateNew).Dispose(); }),   // already exists
        ];
    }
    finally { folder.Delete(true); }
}
```

Result (the same on Windows 11 and Ubuntu 24.04):

```text
FileNotFoundException            the file does not exist
DirectoryNotFoundException       a folder on the path does not exist
UnauthorizedAccessException      the path points to a folder, not a file
ArgumentException                an invalid character in the path
IOException                      FileMode.CreateNew, but the file exists
```

`IOException` has no separate "access denied" type: missing permissions and a path to a folder both give `UnauthorizedAccessException`, which is **not** a descendant of `IOException`. Catch both if you need one reaction: `catch (Exception e) when (e is IOException or UnauthorizedAccessException)`. More about files is in [module 12b](../12b-files-and-streams/overview.en.md).

## Argument validation with ThrowIf methods

A public method validates its arguments first. Instead of hand-written `if (x is null) throw …`, the standard library has static methods. They fill in the parameter name themselves: it comes from the `CallerArgumentExpression` attribute.

```csharp
// Every static helper reports the type, the parameter name and the first line of the message.
public static string[] Argument()
{
    string? name = null;
    var empty = "";
    var blank = "  ";
    var zero = 0;
    var count = -1;
    return
    [
        Describe(() => ArgumentNullException.ThrowIfNull(name)),
        Describe(() => ArgumentException.ThrowIfNullOrEmpty(empty)),
        Describe(() => ArgumentException.ThrowIfNullOrWhiteSpace(blank)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNegative(count)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfZero(zero)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfGreaterThan(count, -5)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(count, -1)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfEqual(count, -1)),
        Describe(() => ArgumentOutOfRangeException.ThrowIfNotEqual(count, 0)),
    ];
}

private static string Describe(Action action)
{
    try { action(); return "no exception"; }
    catch (ArgumentException e) { return $"{e.GetType().Name}({e.ParamName}): {e.Message.Split('\n')[0].Trim()}"; }
}
```

Result:

```text
ArgumentNullException(name): Value cannot be null. (Parameter 'name')
ArgumentException(empty): The value cannot be an empty string. (Parameter 'empty')
ArgumentException(blank): The value cannot be an empty string or composed entirely of whitespace. (Parameter 'blank')
ArgumentOutOfRangeException(count): count ('-1') must be a non-negative value. (Parameter 'count')
ArgumentOutOfRangeException(zero): zero ('0') must be a non-zero value. (Parameter 'zero')
ArgumentOutOfRangeException(count): count ('-1') must be a non-negative and non-zero value. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be less than or equal to '-5'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be greater than '-1'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must not be equal to '-1'. (Parameter 'count')
ArgumentOutOfRangeException(count): count ('-1') must be equal to '0'. (Parameter 'count')
```

| Method | Throws when | Since |
|---|---|---|
| `ArgumentNullException.ThrowIfNull(x)` | `x` is `null` | .NET 6 |
| `ArgumentException.ThrowIfNullOrEmpty(s)` | `null` or `""` | .NET 7 |
| `ArgumentException.ThrowIfNullOrWhiteSpace(s)` | `null`, `""` or only whitespace | .NET 8 |
| `ArgumentOutOfRangeException.ThrowIfNegative(v)` | `v < 0` | .NET 8 |
| `…ThrowIfZero(v)`, `…ThrowIfNegativeOrZero(v)` | `v == 0`; `v <= 0` | .NET 8 |
| `…ThrowIfGreaterThan(v, max)`, `…ThrowIfGreaterThanOrEqual(v, max)` | `v > max`; `v >= max` | .NET 8 |
| `…ThrowIfLessThan(v, min)`, `…ThrowIfLessThanOrEqual(v, min)` | `v < min`; `v <= min` | .NET 8 |
| `…ThrowIfEqual(v, x)`, `…ThrowIfNotEqual(v, x)` | `v == x`; `v != x` | .NET 8 |
| `ObjectDisposedException.ThrowIf(cond, obj)` | `cond` is true: the object is already disposed | .NET 7 |

All these methods are generic, but their constraints differ (checked with reflection). `ThrowIfNegative`, `ThrowIfZero` and `ThrowIfNegativeOrZero` require a numeric type (`INumberBase<T>`: `int`, `long`, `double`, `decimal`). `ThrowIfGreaterThan…` and `ThrowIfLessThan…` accept any `IComparable<T>`, including `TimeSpan` and `DateTime`. `ThrowIfEqual` and `ThrowIfNotEqual` have no constraints.

If the argument expression is complex, the parameter name in the message is the **text of the expression**, not the name of the method parameter. That is why the example above reports `empty`, not `""`: validate parameters and local variables, not literals.

### An object is already disposed

```csharp
private sealed class Connection : IDisposable
{
    private bool _disposed;
    public void Dispose() => _disposed = true;
    public void Send() { ObjectDisposedException.ThrowIf(_disposed, this); }
}

public static string Disposed()
{
    var c = new Connection();
    c.Dispose();
    try { c.Send(); return "no exception"; }
    catch (ObjectDisposedException e) { return $"{e.ObjectName.Split('+')[^1]}: {e.Message.Split('\n')[0].TrimEnd()}"; }
}
```

Result: `Connection: Cannot access a disposed object.` The first argument of `ThrowIf` is the condition (the `_disposed` field), the second is the object itself; the name is taken from its type.

## Custom checks

If there is no ready-made method, write the check as a method with two attributes: `[DoesNotReturn]` tells the compiler that the branch ends with a throw, and `[CallerArgumentExpression]` puts the text of the condition into the message.

```csharp
// [DoesNotReturn] tells the compiler that the branch ends; the expression text becomes the message.
[DoesNotReturn]
private static void Fail(string message) => throw new InvalidOperationException(message);

public static void Require([DoesNotReturnIf(false)] bool condition,
    [CallerArgumentExpression(nameof(condition))] string? expression = null)
{
    if (!condition) Fail($"Requirement failed: {expression}");
}

public static string Guard()
{
    var items = new List<int>();
    try { Require(items.Count > 0); return "no exception"; }
    catch (InvalidOperationException e) { return e.Message; }
}
```

Result: `Requirement failed: items.Count > 0`. The `[DoesNotReturnIf(false)]` attribute on the `condition` parameter teaches the nullable analyzer: after `Require(x is not null)` the compiler treats `x` as non-null.

## The throw expression

Since C# 7, `throw` is an expression: it can stand to the right of `??`, in the branches of `?:` and in `switch` arms.

```csharp
// A throw expression fits into ??, ?: and switch arms.
public static string Parse(string? text, int kind) =>
    (text ?? throw new ArgumentNullException(nameof(text))).Trim() + kind switch
    {
        0 => "!",
        1 => "?",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "kind must be 0 or 1"),
    };

public static (string, string, string) ThrowExpression()
{
    var ok = Parse(" a ", 1);
    string Try(Func<string> f)
    {
        try { return f(); }
        catch (ArgumentException e) { return e.GetType().Name + ":" + e.ParamName; }
    }
    return (ok, Try(() => Parse(null, 0)), Try(() => Parse("x", 7)));
}
```

Result: `("a?", "ArgumentNullException:text", "ArgumentOutOfRangeException:kind")`. Note the arguments of `ArgumentOutOfRangeException`: the parameter name, the actual value and the message are passed to the constructor explicitly, because a manual throw, unlike `ThrowIf…`, does not fill them in.

## Beginner mistakes

- `catch (Exception)` where you could check the condition first or use the [Try pattern](advanced.en.md#alternatives-to-exceptions).
- `NullReferenceException`, `IndexOutOfRangeException`, `InvalidCastException` are **bugs in the code**, not errors to catch. Fix them.
- Validating arguments after the work has started: the exception must arrive at once, before any side effects.
- `NotImplementedException` in "finished" code and `NotSupportedException` where `InvalidOperationException` is needed ([the differences](advanced.en.md#three-not-available-exceptions)).
- A message without data: "Invalid value" does not help; say what you got and what you expected.

## Related materials

- Back: [08 · Exceptions](../08-exceptions/basics.en.md), [module overview](overview.en.md)
- Next: [advanced theory](advanced.en.md)
- Nearby: [02b · Numbers and math](../02b-numeric-types-and-math/overview.en.md) (`OverflowException`, `checked`), [06a · Collections](../06a-collections-catalog/overview.en.md), [12b · Files and streams](../12b-files-and-streams/overview.en.md)

## Sources

- [Exception class](https://learn.microsoft.com/dotnet/api/system.exception)
- [Exception class and properties](https://learn.microsoft.com/dotnet/standard/exceptions/exception-class-and-properties)
- [ArgumentNullException.ThrowIfNull](https://learn.microsoft.com/dotnet/api/system.argumentnullexception.throwifnull)
- [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)
- [ObjectDisposedException.ThrowIf](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception.throwif)
- [throw expression](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements#the-throw-expression)
