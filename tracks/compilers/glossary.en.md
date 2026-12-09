---
title: "Glossary: Compilers and programming languages"
lang: en
track: compilers
kind: track
doc: glossary
slug: compilers
tags: [compiler, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Compilers and programming languages

🌐 [Русский](glossary.ru.md) · **English**

## Compiler

<!-- match: compiler, compilers, compilation, compile -->

A program that translates code from one language into another, most often into machine code or bytecode. [More](modules/01-pipeline-and-interpreters/basics.en.md)

## Interpreter

<!-- match: interpreter, interpreters, interpretation -->

A program that executes code at once without producing a separate compilation result. In practice it is often combined with compilation to bytecode. [More](modules/01-pipeline-and-interpreters/basics.en.md)

## Token

<!-- match: token, tokens -->

The smallest meaningful unit of program text: a number, a name, an operator. Tokens are produced by the lexer. [More](modules/01-pipeline-and-interpreters/basics.en.md)

## AST

<!-- match: AST, abstract syntax tree -->

An abstract syntax tree: nodes are operations, leaves are values; parentheses and punctuation are discarded. [More](modules/01-pipeline-and-interpreters/basics.en.md)

## Bytecode

<!-- match: bytecode -->

A compact instruction set for a virtual machine; the result of compilation that is executed in a loop. [More](modules/01-pipeline-and-interpreters/advanced.en.md)

## AOT and JIT

<!-- match: AOT, JIT -->

AOT compiles the program before running, JIT compiles during the run, hot spots first. [More](modules/01-pipeline-and-interpreters/advanced.en.md)

## Transpiler

<!-- match: transpiler, transpilers, transpilation -->

A compiler whose output is source code in another high-level language. [More](modules/01-pipeline-and-interpreters/advanced.en.md)

## Front end and back end

<!-- match: front end, back end -->

The front end of a compiler depends on the language (lexer, parser, types), the back end on the target machine (instructions, registers). [More](modules/01-pipeline-and-interpreters/advanced.en.md)

## Lexer

<!-- match: lexer, lexers, lexing, lexical analysis, scanner -->

The stage that splits source text into tokens, discarding whitespace and comments and remembering positions. [More](modules/02-lexing/basics.en.md)

## Lexeme

<!-- match: lexeme, lexemes -->

A concrete string from the source text from which a token is made (`3.5`, `+`). [More](modules/02-lexing/expert.en.md)

## Maximal munch

<!-- match: maximal munch, longest match -->

A lexer rule: of several matching tokens the longest is chosen (`<=`, not `<`). [More](modules/02-lexing/advanced.en.md)
