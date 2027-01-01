---
title: "11 · Native AOT and trimming"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 11-native-aot-and-trimming
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT and trimming

🌐 [Русский](overview.ru.md) · **English**

> Trimming throws away unused code, Native AOT also turns the rest into machine code before the start. The price: everything a program learns about types only at run time has to be known in advance.

## In brief

The module is about when to build a program ahead of time, what breaks then and how to read `IL…` warnings.

## Key ideas

- Trimming keeps only the code that can be reached from `Main`.
- Native AOT = trimming + compilation before the start: no JIT, no IL, one file.
- Reflection by a type name does not find everything after trimming.
- An `IL` warning is a promise of a failure and not a quibble.
- Reflection is replaced by code generators and explicit lists.

## Minimal example

`app.cs`:

```csharp
Console.WriteLine("tea");
```

```bash
size() { du -sm --apparent-size $1 | cut -f1; }
dotnet publish app.cs -p:PublishAot=false --no-self-contained -o a > log.txt; echo "needs .NET: $(size a) MB, files $(ls a | wc -l)"
dotnet publish app.cs -p:PublishAot=false --self-contained -o b > log.txt; echo "with .NET inside: $(size b) MB, files $(ls b | wc -l)"
dotnet publish app.cs -p:PublishAot=false -p:PublishTrimmed=true --self-contained -o c > log.txt; echo "trimmed: $(size c) MB, files $(ls c | wc -l)"
dotnet publish app.cs -p:PublishAot=false -p:PublishTrimmed=true -p:PublishSingleFile=true --self-contained -o d > log.txt; echo "trimmed, one file: $(size d) MB, files $(ls d | grep -vc pdb)"
```

```text
needs .NET: 1 MB, files 5
with .NET inside: 84 MB, files 200
trimmed: 21 MB, files 27
trimmed, one file: 14 MB, files 1
```

One line on the screen and four ways to deliver it. The last two do not need .NET installed.

## When to use it and when not

| Situation | What to choose |
|---|---|
| a command-line utility, a cloud function | Native AOT |
| a service that runs for weeks | an ordinary build with the JIT |
| WPF, Windows Forms, plug-ins | an ordinary build |
| one file without installing .NET is needed | self-contained, trimming if possible |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what trimming and AOT are, size, warnings |
| [2. Advanced](advanced.en.md) | replacing reflection, JSON, annotations |
| [3. Expert](expert.en.md) | code generation, guards, a library for AOT, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 11-native-aot-and-trimming level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 11-native-aot-and-trimming level 6` |

## Related materials

- [JIT compilation](../04-jit/overview.en.md)
- [Assemblies and loading](../02-assembly-loading/overview.en.md)
- [Source generators](../../../roslyn/modules/07-source-generators/overview.en.md)
- [Docker](../../../docker/overview.en.md)
