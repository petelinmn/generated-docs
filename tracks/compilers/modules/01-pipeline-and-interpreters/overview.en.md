---
title: "The compiler pipeline and interpreters"
lang: en
track: compilers
kind: module
doc: overview
slug: 01-pipeline-and-interpreters
part: 1
levels: [1, 2, 3, 4]
tags: [compiler, interpreter, pipeline, ast, bytecode, jit, aot, transpiler, lexer, parser]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# The compiler pipeline and interpreters

🌐 [Русский](overview.ru.md) · **English**

## In short

A **compiler** translates a program from one language into another (most often from source into machine code or bytecode); an **interpreter** executes the program right away. Both have a similar **pipeline** inside: text → **tokens** (lexical analysis) → a **parse tree** or **AST** (syntactic analysis) → checking meaning (semantic analysis) → an intermediate representation and optimisations → code generation or execution. The first stages are called the **front end**, the last the **back end**. The line between "compiler" and "interpreter" is blurred: CPython first compiles to bytecode and then interprets it; Java and .NET add JIT compilation.

## Key ideas

- The pipeline consists of stages, each turning one representation of the program into another: text, tokens, AST, bytecode or machine code.
- Errors are divided by stage: syntax errors are found before running, type errors (in statically checked languages) during analysis, the rest at run time.
- Operator precedence is not "wired into" evaluation: it follows from the levels of the grammar.
- A tree-walking interpreter is the simplest but walks the tree again on every run; bytecode and a virtual machine move this work into a one-time compilation.
- AOT (ahead of time) compilation translates everything before running, JIT (just in time) translates hot spots while running.
- A transpiler is a compiler whose output is also high-level source code.
- The whole pipeline can be written in a few dozen lines; the track builds it on one toy language.

## Minimal example

The same pipeline inside Python: tokens, a tree, compilation to bytecode and execution:

```python
import ast
import io
import tokenize

source = "x = 1 + 2"
print([tokenize.tok_name[t.type] for t in tokenize.generate_tokens(io.StringIO(source).readline)])
print(ast.dump(ast.parse(source)))
code = compile(source, "<demo>", "exec")        # AST -> bytecode in a code object
namespace = {}
exec(code, namespace)                           # the bytecode runs on CPython's virtual machine
print(namespace["x"], code.co_consts)
```

```text
['NAME', 'OP', 'NUMBER', 'OP', 'NUMBER', 'NEWLINE', 'ENDMARKER']
Module(body=[Assign(targets=[Name(id='x', ctx=Store())], value=BinOp(left=Constant(value=1), op=Add(), right=Constant(value=2)))], type_ignores=[])
3 (3, None)
```

The source string turned into tokens, then into an assignment tree, then into code that the virtual machine executed. A complete mini pipeline (lexer, parser, interpreter and stack machine) is written from scratch in the [basics](basics.en.md).

## When to use and when not

- ✅ Understanding the pipeline is needed for writing languages, DSLs, configurators, linters, formatters and code analysers.
- ✅ Knowing the stages helps in reading error messages and understanding a language's performance.
- ❌ For simple data formats (JSON, YAML) use ready-made parsers rather than writing your own.
- ❌ Do not write a compiler to machine code if transpilation or an interpreter is enough.

## Levels of this material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | pipeline stages, compilation and interpretation, a mini language with a lexer, parser and VM |
| [2. Advanced theory](advanced.en.md) | AOT, JIT and hybrids, bytecode, transpilation, front end and back end, error handling |
| [3. Expert theory](expert.en.md) | reference of real implementations, gotchas (precedence, three kinds of errors), interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 01-pipeline-and-interpreters level 5` |
| 6. Tests | not generated yet — `/learn compilers 01-pipeline-and-interpreters level 6` |

## Related materials

- Next: [lexical analysis](../02-lexing/overview.en.md) and the other modules of the [roadmap](../../overview.en.md)
- Prerequisites: [recursion](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md)
- In other tracks: [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md) (IL and JIT), [automata](../../../theory-of-computation/modules/06-finite-automata/overview.en.md) and [context-free languages](../../../theory-of-computation/modules/07-context-free-languages/overview.en.md), [assembly and calls](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)
- More on JIT: [JIT compilation](../10-jit/overview.en.md)
