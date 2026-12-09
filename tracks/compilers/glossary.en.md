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

## Parser

<!-- match: parser, parsing, syntax analysis -->

A program that turns a token stream into a tree (AST) according to a grammar and reports syntax errors. [More](modules/03-parsing/overview.en.md)

## Grammar

<!-- match: grammar, grammars, EBNF -->

A set of rules describing the structure of a language; usually written in EBNF. [More](modules/03-parsing/basics.en.md)

## Recursive descent

<!-- match: recursive descent -->

A way to write a parser: one grammar rule, one function; nesting becomes calls. [More](modules/03-parsing/basics.en.md)

## Pratt parser

<!-- match: Pratt parser, precedence climbing -->

An expression-parsing method driven by a table of operator binding powers: it sets precedence and associativity. [More](modules/03-parsing/advanced.en.md)

## LL(1)

<!-- match: LL(1), FIRST, FOLLOW -->

A class of grammars where the alternative can be chosen with one token of lookahead; checked with FIRST sets. [More](modules/03-parsing/advanced.en.md)

## Left recursion

<!-- match: left recursion, left-recursive -->

A rule that starts with itself; in recursive descent it causes infinite recursion and is replaced by a loop. [More](modules/03-parsing/advanced.en.md)

## Error recovery

<!-- match: error recovery, panic mode -->

Continuing to parse after a syntax error (for example skipping to `;`) to report several errors at once. [More](modules/03-parsing/basics.en.md)

## Tree-walking interpreter

<!-- match: tree-walking interpreter, tree-walk interpreter -->

An interpreter that runs a program by recursively walking the AST, with no intermediate bytecode. [More](modules/04-tree-walking-interpreter/overview.en.md)

## Environment

<!-- match: environment, environments -->

A table of variables linked to an outer environment; a chain of environments gives scopes. [More](modules/04-tree-walking-interpreter/basics.en.md)

## Scope

<!-- match: scope, scopes, shadowing -->

The rule of where a name is valid; an inner variable can shadow an outer one with the same name. [More](modules/04-tree-walking-interpreter/basics.en.md)

## Closure

<!-- match: closure, closures -->

A function together with the environment in which it is defined; the basis of lexical scope. [More](modules/04-tree-walking-interpreter/advanced.en.md)

## Visitor

<!-- match: visitor, singledispatch, dispatch -->

A technique where operations over tree nodes are kept outside the nodes and chosen by node type. [More](modules/04-tree-walking-interpreter/advanced.en.md)

## Semantic analysis

<!-- match: semantic analysis -->

The compilation stage that checks the meaning of a program: declarations, types, scopes. [More](modules/05-semantic-analysis-and-types/overview.en.md)

## Symbol table

<!-- match: symbol table, symbol tables -->

A mapping of names to information about them (type, scope, declaration); for nested scopes, a stack of dictionaries. [More](modules/05-semantic-analysis-and-types/basics.en.md)

## Type inference

<!-- match: type inference, Hindley–Milner -->

Automatic discovery of types from how values are used, without annotations. [More](modules/05-semantic-analysis-and-types/advanced.en.md)

## Unification

<!-- match: unification, occurs check -->

Solving equations between types by substituting types for type variables. [More](modules/05-semantic-analysis-and-types/advanced.en.md)

## Constant folding

<!-- match: constant folding -->

Evaluating constant expressions at compile time. [More](modules/05-semantic-analysis-and-types/advanced.en.md)

## Virtual machine

<!-- match: virtual machine, VM -->

A program that executes bytecode in a "fetch an instruction, execute it" loop. [More](modules/06-bytecode-and-vm/overview.en.md)

## Stack machine

<!-- match: stack machine, postfix order -->

A VM model where operands implicitly sit on the stack and an expression is written in postfix order. [More](modules/06-bytecode-and-vm/basics.en.md)

## Register machine

<!-- match: register machine, three-address code -->

A VM model where instructions name their operand registers explicitly; fewer instructions than in a stack machine. [More](modules/06-bytecode-and-vm/advanced.en.md)

## Back-patching

<!-- match: back-patching, backpatching -->

Filling in a jump address after it has become known, for example after compiling a loop body. [More](modules/06-bytecode-and-vm/basics.en.md)

## Disassembler

<!-- match: disassembler, disassembly -->

A tool that shows bytecode or machine code in readable form. [More](modules/06-bytecode-and-vm/basics.en.md)

## Peephole optimization

<!-- match: peephole optimization, peephole -->

Replacing short patterns of neighboring instructions with shorter ones; requires recomputing jump addresses. [More](modules/06-bytecode-and-vm/advanced.en.md)

## Intermediate representation

<!-- match: intermediate representation, IR -->

A form of a program between the source language and the target (for example three-address code), on which optimizations are done. [More](modules/07-intermediate-representation/overview.en.md)

## Three-address code

<!-- match: three-address code, TAC -->

A linear IR where each instruction has a destination and at most two operands. [More](modules/07-intermediate-representation/basics.en.md)

## Basic block

<!-- match: basic block, basic blocks, leader -->

A straight-line stretch of code with one entry at the start and one exit at the end. [More](modules/07-intermediate-representation/basics.en.md)

## Control-flow graph

<!-- match: control-flow graph, CFG -->

A graph whose nodes are basic blocks and whose edges are possible transfers of control. [More](modules/07-intermediate-representation/basics.en.md)

## SSA

<!-- match: SSA, phi function, phi functions, static single assignment -->

An IR form where each name is defined once; phi functions are inserted where branches merge. [More](modules/07-intermediate-representation/advanced.en.md)

## Dead code elimination

<!-- match: dead code elimination, dead code, DCE -->

An optimization that removes computations whose result nobody reads; side effects stay. [More](modules/07-intermediate-representation/advanced.en.md)

## Common subexpression

<!-- match: common subexpression, common subexpressions, CSE -->

An expression computed again with the same operands; the optimization replaces the repeat with the result of the first computation. [More](modules/07-intermediate-representation/advanced.en.md)
