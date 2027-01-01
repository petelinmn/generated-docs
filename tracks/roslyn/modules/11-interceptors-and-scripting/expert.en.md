---
title: "11 · Interceptors and scripting: expert"
lang: en
track: roslyn
kind: module
doc: expert
slug: 11-interceptors-and-scripting
part: 3
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Interceptors and scripting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Security of scripts

.NET has no sandbox inside a process. A script reads files, opens the network, ends the program.

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.CSharp.Syntax;

string[] rules = ["Total * 0.1m", "System.IO.Directory.GetFiles(\".\").Length", "((System.Func<int>)(() => { while (true); }))()"];
foreach (string rule in rules)
    Console.WriteLine($"{(IsFormula(rule) ? "allowed " : "rejected")} {rule}");
Console.WriteLine(await CSharpScript.EvaluateAsync<bool>("System.IO.Directory.Exists(\".\")")); // nothing stops a script

// An allow-list: only numbers, names of known fields and arithmetic.
static bool IsFormula(string text)
{
    ExpressionSyntax root = SyntaxFactory.ParseExpression(text);
    return !root.ContainsDiagnostics && root.DescendantNodesAndSelf().All(node => node switch
    {
        IdentifierNameSyntax name => name.Identifier.ValueText is "Total" or "Items",
        LiteralExpressionSyntax literal => literal.IsKind(SyntaxKind.NumericLiteralExpression),
        BinaryExpressionSyntax or ParenthesizedExpressionSyntax => true,
        _ => false,
    });
}
```

```text
allowed  Total * 0.1m
rejected System.IO.Directory.GetFiles(".").Length
rejected ((System.Func<int>)(() => { while (true); }))()
True
```

The first part is an allow-list: only numbers, two names and arithmetic are allowed, everything else is rejected. The last line shows that a script itself is not limited by anything.

What does **not** protect:

- a deny-list of words: `System.IO` can be written through an alias, reflection or `dynamic`;
- removing `using` and references: the basic types are always available;
- a `CancellationToken`: it is checked only between steps.

Working options for untrusted code: an allow-list of nodes as above, but with a limit on the length of the text and the depth; a separate process or a container with limits on memory and time and without a network; a language made for embedding. The general rules are in [the application security track](../../../application-security/overview.en.md).

## The rules of interception

| Condition | Requirement |
|---|---|
| what is intercepted | a call of an ordinary method; not a constructor, not a property, not a conversion to a delegate |
| signature | matches the original, the receiver is the first parameter for an instance method |
| place of declaration | not inside a generic type |
| a generic method | as many type parameters as the original method and its types have together, or none |
| access | the interceptor is accessible from the place of the call |
| number of interceptors | one per call, otherwise an error |
| permission | `InterceptorsNamespaces` in the project |

The place is encoded as a checksum of the file and a position. A consequence: writing the attribute by hand is pointless, any edit of the file makes it wrong. The support became permanent in SDK 9.0.200; in .NET 8 the property was called `InterceptorsPreviewNamespaces`, and the place was given by a path, a line and a column.

## How a script works

Roslyn parses the text in the `SourceCodeKind.Script` mode: statements and declarations are allowed at the top level, the last expression is the result. The text turns into a class `Submission#0` and the variables into its fields, which is why a continuation sees them. The assembly is loaded by the script loader; its name starts with `ℛ`.

Differences from ordinary C#:

- there are the directives `#r "path"` and `#load "file"`;
- a namespace cannot be declared;
- extension methods are declared right at the top level;
- `await` is allowed without `async`.

## Reference: the Scripting API

| Method | Purpose |
|---|---|
| `EvaluateAsync<T>` | run and return the result |
| `RunAsync` | run and return the state |
| `Create<T>(code, options, globalsType)` | prepare |
| `script.Compile()` | diagnostics without running |
| `script.CreateDelegate()` | a function for repeated calls |
| `script.ContinueWith<T>(code)` | the next step without running |
| `state.GetVariable(name)` | the value of a variable |
| `ScriptOptions.WithReferences`, `AddImports`, `WithFilePath`, `WithEmitDebugInformation` | options |

## Gotchas

- **The first run** is noticeably longer: the compiler itself is loaded. Warm it up at startup.
- **Size:** Roslyn adds tens of megabytes to a program.
- **`globals` is not thread-safe by itself:** pass a new object to every call.
- **Culture:** in a script `1.5` always has a point, but `ToString()` depends on the settings of the process.
- **A debugger** steps into the created method on interception; without `EmitCompilerGeneratedFiles` this is confusing.
- **Two generators intercepted one call:** a build error, and it can be solved only by turning one off.

## Interview questions

<details>
<summary>In what is `CreateDelegate` better than `EvaluateAsync`?</summary>

One compilation and one assembly instead of a new one at every call.

</details>

<details>
<summary>Can C# from a user be run safely?</summary>

Inside the process, no. An allow-list of syntax or an isolated process is needed.

</details>

<details>
<summary>Does a `CancellationToken` stop a script with `while (true)`?</summary>

No, only ending the process does.

</details>

<details>
<summary>How to unload a created assembly?</summary>

A collectible `AssemblyLoadContext`, `Unload()` and no references to its types.

</details>

<details>
<summary>What is an interceptor?</summary>

A method by which the compiler replaces a particular call given in `InterceptsLocation`.

</details>

<details>
<summary>Why are interceptors not written by hand?</summary>

The place holds a checksum of the file: after an edit it is wrong.

</details>

<details>
<summary>What are they used for in ASP.NET Core?</summary>

To replace reflection in minimal APIs and configuration binding with created code for Native AOT.

</details>

<details>
<summary>Can `new Order()` be intercepted?</summary>

No, only calls of ordinary methods.

</details>

<details>
<summary>Does the Scripting API work with Native AOT?</summary>

No: code cannot be created at run time there.

</details>

<details>
<summary>How does an interceptor differ from Harmony and the like?</summary>

It acts at build time, within its own project, and does not change other assemblies.

</details>

## Code review checklist

- The source of the script text is trusted, and this is written down.
- Compilation is cached, the number of different texts is limited.
- Compile errors are shown before saving.
- Exceptions and the running time are taken into account.
- The load context is unloaded, there is a test for it.
- An interceptor keeps the behaviour of the original method.

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Interceptors](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
- [Scripting API samples](https://github.com/dotnet/roslyn/blob/main/docs/wiki/Scripting-API-Samples.md)
- [Assembly unloadability](https://learn.microsoft.com/dotnet/standard/assembly/unloadability)
