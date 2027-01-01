---
title: "Compilers and programming languages"
lang: en
track: compilers
kind: track
doc: overview
slug: compilers
tags: [computer-science, compiler, parsing, interpreter]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Compilers and programming languages

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A compiler translates a program from one language into another, an interpreter runs it right away. Inside, both have a similar pipeline: parsing text, building a tree, checking meaning, transforming and generating code. The track walks through this pipeline with a small teaching language and explains how real runtimes do it.

**Prerequisites:** confident programming and recursion; [algorithms](../algorithms/overview.en.md) help.

Unfamiliar terms are explained in the [glossary](glossary.en.md): on the site they are highlighted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.12+ |
| Project manager | [uv](https://docs.astral.sh/uv/) |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |
| Run one example | `uv run python examples/ex01_name.py` |

## Roadmap

Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The compiler and interpreter pipeline](modules/01-pipeline-and-interpreters/overview.en.md) — stages, compilation and interpretation, AOT and JIT
- [02 · Lexical analysis](modules/02-lexing/overview.en.md) — tokens, regular expressions, positions and errors
- [03 · Parsing](modules/03-parsing/overview.en.md) — grammars, recursive descent, Pratt parser, AST
- [04 · Tree-walking interpreter](modules/04-tree-walking-interpreter/overview.en.md) — environments, scopes, closures

### Part 2. Advanced topics

- [05 · Semantic analysis and types](modules/05-semantic-analysis-and-types/overview.en.md) — symbol tables, type checking, type inference
- [06 · Bytecode and virtual machines](modules/06-bytecode-and-vm/overview.en.md) — stack and register machines, dispatch loop
- [07 · Intermediate representation and optimizations](modules/07-intermediate-representation/overview.en.md) — control-flow graph, SSA, constant folding, inlining

### Part 3. Expert topics

- [08 · Code generation](modules/08-code-generation/overview.en.md) — instruction selection, register allocation, LLVM
- [09 · Runtime and garbage collection](modules/09-runtime-and-gc/overview.en.md) — object layout, reference counting, tracing collectors
- [10 · JIT compilation](modules/10-jit/overview.en.md) — tiered compilation, speculation, deoptimization

## Related tracks

- [Theory of computation](../theory-of-computation/overview.en.md) — automata and grammars behind parsing
- [Computer architecture](../computer-architecture/overview.en.md) — the target machine of code generation
- [C# / .NET](../csharp/overview.en.md) — Roslyn, IL and JIT in practice
- [Unity](../unity/overview.en.md)
- [02 · Syntax trees (Roslyn)](../roslyn/modules/02-syntax-trees/overview.en.md)

## Sources

- [Crafting Interpreters](https://craftinginterpreters.com/contents.html)
- [LLVM Language Reference](https://llvm.org/docs/LangRef.html)
- [Python: ast](https://docs.python.org/3/library/ast.html)
