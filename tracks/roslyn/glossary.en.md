---
title: "Glossary: Roslyn"
lang: en
track: roslyn
kind: track
doc: glossary
slug: roslyn
tags: [roslyn, glossary]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Glossary: Roslyn

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Roslyn

<!-- match: Roslyn -->

The C# and Visual Basic compiler available as a library. [More](modules/01-compiler-pipeline/basics.en.md)

## Compilation

<!-- match: `Compilation`, `CSharpCompilation` -->

The whole program: all files, references and options. Immutable. [More](modules/01-compiler-pipeline/basics.en.md)

## Diagnostic

<!-- match: `Diagnostic`, diagnostic, diagnostics -->

A message of the compiler or an analyzer: an id, a severity, a place and a text. [More](modules/01-compiler-pipeline/basics.en.md)

## Binding

<!-- match: binding -->

The stage at which the names in the code are connected with types, methods and variables. [More](modules/01-compiler-pipeline/basics.en.md)

## Emit

<!-- match: `Emit` -->

Emitting an assembly: creating the IL and debug information. [More](modules/01-compiler-pipeline/basics.en.md)

## Lowering

<!-- match: lowering -->

An internal stage: complex language constructs are rewritten through simple ones. [More](modules/01-compiler-pipeline/expert.en.md)

## Syntax tree

<!-- match: `SyntaxTree`, syntax tree, syntax trees -->

A parsed file: nested constructs of the language together with spaces and comments. [More](modules/02-syntax-trees/basics.en.md)

## Node

<!-- match: `SyntaxNode`, node, nodes -->

A construct of the language in the tree: a method, a call, an expression. [More](modules/02-syntax-trees/basics.en.md)

## Token

<!-- match: `SyntaxToken`, token, tokens -->

A leaf of the tree: a word, a sign or a literal. [More](modules/02-syntax-trees/basics.en.md)

## Trivia

<!-- match: trivia, `SyntaxTrivia` -->

Spaces, line breaks, comments and directives attached to tokens. [More](modules/02-syntax-trees/basics.en.md)

## SyntaxWalker

<!-- match: `CSharpSyntaxWalker`, walker -->

A class for traversing a tree: a `Visit…` method for every kind of node. [More](modules/02-syntax-trees/advanced.en.md)

## Red and green nodes

<!-- match: green nodes, red nodes -->

Two layers of a tree: the green one without positions is reused, the red one adds a parent and a place. [More](modules/02-syntax-trees/expert.en.md)

## SyntaxRewriter

<!-- match: `CSharpSyntaxRewriter`, `SyntaxRewriter` -->

A walker whose methods return a node: the same one or a replacement. [More](modules/04-rewriting-code/basics.en.md)

## SyntaxFactory

<!-- match: `SyntaxFactory` -->

Methods for creating nodes: from parts or by parsing a text. [More](modules/04-rewriting-code/basics.en.md)

## NormalizeWhitespace

<!-- match: `NormalizeWhitespace` -->

Puts standard spaces in a node, replacing the former layout. [More](modules/04-rewriting-code/advanced.en.md)

## SyntaxAnnotation

<!-- match: `SyntaxAnnotation` -->

An invisible mark of a node that survives edits of the tree. [More](modules/04-rewriting-code/expert.en.md)

## Semantic model

<!-- match: `SemanticModel`, semantic model -->

Answers of the compiler about the meaning of nodes: a symbol, a type, a conversion. [More](modules/03-semantic-model/basics.en.md)

## Symbol

<!-- match: `ISymbol`, symbol, symbols -->

A type, a method, a property or a variable as a thing common to all its mentions. [More](modules/03-semantic-model/basics.en.md)

## SymbolEqualityComparer

<!-- match: `SymbolEqualityComparer` -->

Comparison of symbols by essence and not by reference. [More](modules/03-semantic-model/basics.en.md)

## IOperation

<!-- match: `IOperation`, `IInvocationOperation` -->

A description of the meaning of code after binding, the same for different notations. [More](modules/03-semantic-model/advanced.en.md)

## OriginalDefinition

<!-- match: `OriginalDefinition` -->

The original declaration of a generic type or method without substituted types. [More](modules/03-semantic-model/expert.en.md)
