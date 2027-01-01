---
title: "11 · Interceptors and scripting"
lang: en
track: roslyn
kind: module
doc: overview
slug: 11-interceptors-and-scripting
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, interceptors, scripting, runtime-compilation, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp.Scripting 5.13"
status: draft
updated: 2027-01-01
---

# 11 · Interceptors and scripting

🌐 [Русский](overview.ru.md) · **English**

> The compiler can work inside a program and run code from a string. And a generator can replace an already written call without touching the source file.

## In brief

The module is about two extreme abilities of Roslyn: the Scripting API and compiling in memory, where code appears at run time, and interceptors, where a call is replaced at build time.

## Key ideas

- `CSharpScript` compiles and runs a string of C#; data is passed by a `globals` object.
- A script is compiled once and run many times.
- A script has all the rights of the program: untrusted code must not be run this way.
- `Emit` and `AssemblyLoadContext` give an assembly in memory that can be unloaded.
- An interceptor is a created method with `InterceptsLocation` that replaces one particular call.

## Minimal example

```csharp
#:package Microsoft.CodeAnalysis.CSharp.Scripting@5.13.0
#:property PublishAot=false
using Microsoft.CodeAnalysis.CSharp.Scripting;

Console.WriteLine(await CSharpScript.EvaluateAsync<int>("var prices = new[] { 300, 450 }; int sum = 0; foreach (var p in prices) sum += p; return sum;"));
```

```text
750
```

## When to use it and when not

| Situation | Solution |
|---|---|
| formulas changed by your own administrators | the Scripting API |
| plugins from source code | `Emit` and an unloadable context |
| formulas from outsiders | a small language of your own or a ready expression evaluator |
| speed up a library call without changes in the code | an interceptor in a generator |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | formulas from a string at run time and replacing a call at build time |
| [2. Advanced](advanced.en.md) | script state, compiling in memory, unloading, the price of a run |
| [3. Expert](expert.en.md) | security, the rules of interception, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 11-interceptors-and-scripting level 5` |
| 6. Tests | not created yet — `/learn roslyn 11-interceptors-and-scripting level 6` |

## Related materials

- [01 · The compiler as a library](../01-compiler-pipeline/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
