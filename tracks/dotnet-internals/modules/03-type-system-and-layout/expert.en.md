---
title: "03 · Types in memory: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Types in memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## The header and the type pointer

Unsafe code reads the service parts directly from memory. Only for study: the layout is an implementation detail of CoreCLR.

`app.cs`:

```csharp
#:property PublishAot=false
#:property AllowUnsafeBlocks=true
using System.Runtime.CompilerServices;

var first = new Order { Number = 1001 };
var second = new Order { Number = 1002 };
Dump("new", first);
Console.WriteLine($"the same type pointer: {TypePointer(first) == TypePointer(second)}, " +
                  $"equals TypeHandle: {TypePointer(first) == typeof(Order).TypeHandle.Value}");
RuntimeHelpers.GetHashCode(first);
Dump("after GetHashCode", first);
lock (second) Dump("inside lock", second);
Dump("after lock", second);

static unsafe nint TypePointer(object item) => **(nint**)Unsafe.AsPointer(ref item);

// The reference points at the type pointer; the header lies 4 bytes before it.
static unsafe void Dump(string title, object item)
{
    byte* start = *(byte**)Unsafe.AsPointer(ref item);
    Console.WriteLine($"{title,-18} header {*(uint*)(start - 4):x8}, number {*(int*)(start + 8)}");
}

class Order { public int Number; }
```

```text
new                header 00000000, number 1001
the same type pointer: True, equals TypeHandle: True
after GetHashCode  header 0e360855, number 1001
inside lock        header 00000002, number 1002
after lock         header 00000000, number 1002
```

- The type pointer is the same for all objects of a class and equals `typeof(Order).TypeHandle.Value`.
- The hash code was written into the header on the first call of `RuntimeHelpers.GetHashCode`: that is why it does not change even when the collector moves the object.
- `lock` wrote a thread number there: this is a **thin lock**, without an allocation.
- If an object needs both a hash and a lock, or the lock is contended, the runtime creates a separate record, a **sync block**, and its number stays in the header.

## The method table

| What is in it | What for |
|---|---|
| the size of an object and of an element | allocating memory |
| the parent, interfaces | `is`, casts |
| slots of virtual methods | `callvirt`: reading an address from a slot |
| the map of references (GCDesc) | the collector knows which fields are references |
| marks: has a finalizer, contains references | |

A call through an interface is more complex: a class may have many interfaces, and the runtime remembers the found address at the call site. So a call with one constant type is almost free and with a dozen different ones is slower.

## Generic types

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime.CompilerServices;

Console.WriteLine($"List<string> and List<Order> are one type: {typeof(List<string>) == typeof(List<Order>)}");
Console.WriteLine($"Add has one machine code for both: {Code(typeof(List<string>)) == Code(typeof(List<Order>))}");
Console.WriteLine($"List<int> and List<long>: {Code(typeof(List<int>)) == Code(typeof(List<long>))}");

Counter<string>.Value++;
Counter<Order>.Value++;
Counter<string>.Value++;
Console.WriteLine($"static fields: string {Counter<string>.Value}, Order {Counter<Order>.Value}");

static nint Code(Type list)
{
    var method = list.GetMethod("Add")!;
    RuntimeHelpers.PrepareMethod(method.MethodHandle, [list.GenericTypeArguments[0].TypeHandle]);
    return method.MethodHandle.GetFunctionPointer();
}

class Order;
static class Counter<T> { public static int Value; }
```

```text
List<string> and List<Order> are one type: False
Add has one machine code for both: True
List<int> and List<long>: False
static fields: string 2, Order 1
```

- For reference arguments there is one machine code: a reference is always 8 bytes. The code learns which `T` it is from a hidden parameter.
- Every struct has code of its own. Hence the speed of `List<int>` and the growth of a program with many struct types.
- Every closed type has static fields of its own, even if the code is shared.

## Reference of sizes, x64

| Type | Size | Alignment |
|---|---|---|
| `bool`, `byte` | 1 | 1 |
| `char`, `short` | 2 | 2 |
| `int`, `float` | 4 | 4 |
| `long`, `double`, a reference, `nint` | 8 | 8 |
| `decimal`, `Guid` | 16 | 8 and 4 |
| `DateTime`, `TimeSpan` | 8 | 8 |
| `DateTimeOffset` | 16 | 8 |
| `int?` | 8 | 4 |
| `long?` | 16 | 8 |
| `Span<T>` | 16 | 8 |

If a struct has a reference, `Sequential` does not apply: the runtime lays out the fields itself.

## Gotchas

- **`lock` on a boxed value** locks a new box every time. The compiler does not let such code through, but through `object` it is easily bypassed.
- **The default `Equals` of a struct** compares bytes only if there are no references and gaps; otherwise it is reflection.
- **`default(T)` of a struct** bypasses the constructor: the fields are zero.
- **The size of a class is not visible through `Unsafe.SizeOf`**: for a reference type it returns 8.
- **A `struct` with one `object`** in generic code gets shared code, like a reference type.

## Interview questions

<details>
<summary>How many bytes does an empty object take on x64?</summary>


24: a header, a type pointer and room for at least one field.


</details>

<details>
<summary>Where does a struct lie?</summary>


Inside what contains it: in an object, an array, on the stack or in registers.


</details>

<details>
<summary>Why are the fields of a class reordered and those of a struct are not?</summary>


Structs are `Sequential` by default for exchange with native code; classes are `Auto`.


</details>

<details>
<summary>What is kept in the header?</summary>


A hash code or a thin lock, or the number of a sync block.


</details>

<details>
<summary>Why do `List<string>` and `List<Order>` share code and `List<int>` has its own?</summary>


The size of references is the same, and structs are copied differently.


</details>

<details>
<summary>What does `object a = 1, b = 1; a == b` give?</summary>


`False`: the references of two boxes are compared. `a.Equals(b)` is `True`.


</details>

<details>
<summary>How does a `static` field with an initializer differ from a static constructor?</summary>


In the moment of the start: without a constructor the runtime may run the initialization earlier.


</details>

<details>
<summary>After an error in a static constructor the setting was fixed. Does the class work?</summary>


No, only after a restart of the process.


</details>

<details>
<summary>How to reduce memory for a million records?</summary>


Structs in an array, the order of fields, smaller types, separate arrays for fields, shared strings.


</details>

<details>
<summary>What is false sharing?</summary>


Writes of different threads to one cache line; the data is different, and the cores hinder each other.


</details>

## Code review checklist

- Dictionary keys are types with `IEquatable<T>`.
- Structs are small and `readonly`.
- There is no boxing in loops.
- Static initializers have no network and files.
- The layout for exchange with C is set explicitly and checked by a size test.
- An optimization of the layout is confirmed by a measurement.

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [Memory and the garbage collector](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Interop and unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [Type loader design](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/type-loader.md)
- [Shared generics design](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/shared-generics.md)
- [StructLayoutAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.structlayoutattribute)
