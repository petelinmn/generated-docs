---
title: "01 · The runtime and IL: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · The runtime and IL: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## An assembly from inside

A `.dll` file is an ordinary executable of the PE format with tables inside. They can be read without loading the assembly and without running its code.

`app.cs`:

```csharp
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

using var file = new PEReader(File.OpenRead(args[0]));
MetadataReader reader = file.GetMetadataReader();
Console.WriteLine($"assembly {reader.GetString(reader.GetAssemblyDefinition().Name)}, machine {file.PEHeaders.CoffHeader.Machine}");
foreach (var handle in reader.AssemblyReferences)
{
    var reference = reader.GetAssemblyReference(handle);
    Console.WriteLine($"needs {reader.GetString(reference.Name)} {reference.Version}");
}
foreach (var handle in reader.MethodDefinitions)
{
    var method = reader.GetMethodDefinition(handle);
    var size = method.RelativeVirtualAddress == 0 ? 0 : file.GetMethodBody(method.RelativeVirtualAddress).GetILBytes()!.Length;
    Console.WriteLine($"{reader.GetString(reader.GetTypeDefinition(method.GetDeclaringType()).Name)}.{reader.GetString(method.Name)}: {size} bytes of IL");
}
```

```bash
mkdir -p lib && cat > lib/Price.cs <<'X'
namespace Shop;
public static class Price
{
    public static int Total(int price, int count) => price * count;
}
X
cat > lib/Price.csproj <<'X'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
</Project>
X
dotnet build lib -o lib/out > build.txt
dotnet run app.cs -- lib/out/Price.dll
```

```text
assembly Price, machine I386
needs System.Runtime 11.0.0.0
Price.Total: 4 bytes of IL
```

- `I386` for an assembly "for any processor" is a historical convention and not 32-bit code.
- A reference has a name and a version but no path. The loader decides where to look for the file.
- `Price.Total` has four bytes: two arguments, `mul`, `ret`.

Tables are connected by **tokens**, numbers made of a table number and a row number:

| Token | Table | What it is |
|---|---|---|
| `0x01…` | TypeRef | a type from another assembly |
| `0x02…` | TypeDef | an own type |
| `0x04…` | Field | a field |
| `0x06…` | MethodDef | an own method |
| `0x0A…` | MemberRef | someone else's method or field |
| `0x1B…` | TypeSpec | a generic type with arguments |
| `0x2B…` | MethodSpec | a generic method with arguments |
| `0x70…` | strings | a literal for `ldstr` |

The line `0x06000001` in a trace without debug symbols is the first method of the assembly. By the token and the IL offset it is found in the `.pdb` file.

## `call` and `callvirt`

The C# compiler calls methods of classes through `callvirt` even if they are not virtual: this way a call on `null` gives an exception at once. If `call` is written by hand, the method runs with an empty `this`.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection.Emit;

string? name = null;
try { Console.WriteLine(name!.IsEmpty()); } catch (Exception error) { Console.WriteLine(error.GetType().Name); }
Customer? nobody = null;
try { nobody!.Greet(); } catch (NullReferenceException) { Console.WriteLine("callvirt: NullReferenceException"); }

// The same method through the instruction "call": no check of null.
var method = new DynamicMethod("CallGreet", null, [typeof(Customer)]);
ILGenerator il = method.GetILGenerator();
il.Emit(OpCodes.Ldarg_0);
il.Emit(OpCodes.Call, typeof(Customer).GetMethod("Greet")!);
il.Emit(OpCodes.Ret);
method.CreateDelegate<Action<Customer?>>()(null);

class Customer
{
    public void Greet() => Console.WriteLine($"hello, this is null: {this is null}");
}
static class Extensions
{
    public static bool IsEmpty(this string? text) => string.IsNullOrEmpty(text);
}
```

```text
True
callvirt: NullReferenceException
hello, this is null: True
```

An extension method is static, there is no check, and a call on `null` is legal.

## Reference: parts of the runtime

| Part | What it does |
|---|---|
| the host (`dotnet`, `hostfxr`, `hostpolicy`) | chooses a version and gathers the list of libraries |
| the type loader | builds the method table and the layout of fields |
| the JIT (`clrjit`) | IL → machine code |
| the garbage collector (`clrgc` or the built-in one) | memory |
| threads, exceptions, interop with C | |
| `System.Private.CoreLib` | the managed part of the runtime |

| Runtime | Where |
|---|---|
| CoreCLR | servers, desktop applications |
| Mono | WebAssembly |
| Native AOT | one program without a JIT |

## Checking IL

The runtime catches a wrong stack when it compiles a method (`InvalidProgramException`). But it does not check unsafe IL, for example reading someone else's field: .NET has no "untrusted code" inside a process. The tool `dotnet-ilverify` checks an assembly separately; it is useful for those who create IL themselves.

## Gotchas

- **Names like `<Number>k__BackingField`** contain characters forbidden in C# so as not to clash with yours. Do not rely on them: the rule may change.
- **The value of a `const`** is copied into the IL of the calling assembly. The library was updated, and the user sees the old number until their code is rebuilt.
- **A default value of a parameter** is copied the same way.
- **The order in `GetMembers`** is not guaranteed.
- **Obfuscation** changes names but does not hide the logic.

## Interview questions

<details>
<summary>What is in an assembly?</summary>


IL, metadata, a manifest with a name, version and references, resources.


</details>

<details>
<summary>How does IL differ from bytecode executed by an interpreter?</summary>


It is compiled to machine code by whole methods; the ordinary runtime does not interpret it.


</details>

<details>
<summary>Why does C# write `callvirt` for a non-virtual method?</summary>


For the check of `null` at the moment of the call.


</details>

<details>
<summary>What is `constrained.` for?</summary>


To call a method of an interface or of `object` on a value of a generic type without boxing.


</details>

<details>
<summary>A `const` in a library was changed and only its file was replaced. What does the program see?</summary>


The old value. `static readonly` would give the new one.


</details>

<details>
<summary>How does `System.Runtime` differ from `System.Private.CoreLib`?</summary>


The first is a signpost with type forwarding, the second contains the implementation.


</details>

<details>
<summary>Can an assembly be read without loading it?</summary>


Yes: `MetadataReader` reads the tables as data.


</details>

<details>
<summary>How to find boxing?</summary>


Search for `box` in the IL of a Release build; then check allocations because the JIT removes some of the boxing.


</details>

<details>
<summary>What happens with wrong IL?</summary>


`InvalidProgramException` at the first compilation of the method and not at loading the assembly.


</details>

<details>
<summary>Is a method with less IL faster?</summary>


Not necessarily. The size of IL affects the decision about inlining, the speed depends on machine code.


</details>

## Code review checklist

- Compiled expressions and `DynamicMethod` are cached.
- Public constants contain only what never changes.
- Hot code has no `box` and no hidden `params`.
- There is no access to fields by compiler-made names.
- There is a path without code generation if Native AOT is needed.

## Related materials

- [Assembly loading](../02-assembly-loading/overview.en.md)
- [JIT compilation](../04-jit/overview.en.md)
- [The compiler as a library](../../../roslyn/modules/01-compiler-pipeline/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)

## Sources

- [ECMA-335: Common Language Infrastructure](https://ecma-international.org/publications-and-standards/standards/ecma-335/)
- [Book of the Runtime: introduction to the CLR](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/intro-to-clr.md)
- [MetadataReader](https://learn.microsoft.com/dotnet/api/system.reflection.metadata.metadatareader)
