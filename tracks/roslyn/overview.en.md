---
title: "Roslyn"
lang: en
track: roslyn
kind: track
doc: overview
slug: roslyn
tags: [csharp, roslyn, analyzers, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis"
default_level: 4
status: draft
updated: 2026-12-31
---

# Roslyn

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Roslyn is the [C#](../csharp/overview.en.md) compiler available as a library: syntax trees, a semantic model and extension points. Analyzers, code fixes and source generators are written on it.

**Prerequisites:** C#: modules 01–12, 20.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is a set of rules and generators for the code of an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 11 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | a console project with the `Microsoft.CodeAnalysis.CSharp` package; analyzers and generators are a `netstandard2.0` library |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The compiler as a library](modules/01-compiler-pipeline/overview.en.md) — compilation stages, `Compilation`, diagnostics
- [02 · Syntax trees](modules/02-syntax-trees/overview.en.md) — nodes, tokens, trivia, traversal
- [03 · The semantic model](modules/03-semantic-model/overview.en.md) — symbols, types, name binding
- [04 · Rewriting code](modules/04-rewriting-code/overview.en.md) — immutable trees, `SyntaxRewriter`, `SyntaxFactory`

### Part 2. Advanced topics

- [05 · Analyzers](modules/05-analyzers/overview.en.md) — `DiagnosticAnalyzer`, registering actions, rule configuration
- [06 · Code fixes](modules/06-code-fixes/overview.en.md) — `CodeFixProvider`, fix all
- [07 · Incremental generators](modules/07-source-generators/overview.en.md) — the pipeline, `ForAttributeWithMetadataName`, emitting files
- [08 · Testing](modules/08-testing/overview.en.md) — testing analyzers and generators, snapshots

### Part 3. Expert topics

- [09 · Performance](modules/09-performance/overview.en.md) — caching in generators, model equality, memory
- [10 · Packaging and distribution](modules/10-packaging/overview.en.md) — NuGet, `.editorconfig`, compiler and IDE versions
- [11 · Interceptors and scripting](modules/11-interceptors-and-scripting/overview.en.md) — interceptors, the Scripting API, in-memory compilation
- [12 · Tools over a solution](modules/12-tooling/overview.en.md) — `MSBuildWorkspace`, bulk refactoring

## Related tracks

- [C#](../csharp/overview.en.md)

## Sources

- [The .NET Compiler Platform SDK](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/)
- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
