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

## CodeFixProvider

<!-- match: `CodeFixProvider` -->

An extension that offers a ready edit for a diagnostic. [More](modules/06-code-fixes/basics.en.md)

## CodeAction

<!-- match: `CodeAction` -->

An action in the menu of an editor: a title and a function that creates a change. [More](modules/06-code-fixes/basics.en.md)

## Workspace

<!-- match: `Workspace`, `AdhocWorkspace`, `MSBuildWorkspace` -->

Keeps a solution with projects and documents and accepts changes. [More](modules/06-code-fixes/expert.en.md)

## Simplifier

<!-- match: `Simplifier` -->

Shortens full names and superfluous parentheses in marked nodes. [More](modules/06-code-fixes/advanced.en.md)

## FixAllProvider

<!-- match: `FixAllProvider`, `BatchFixer` -->

Applies a fix to all places of a document, a project or a solution. [More](modules/06-code-fixes/advanced.en.md)

## equivalenceKey

<!-- match: `equivalenceKey` -->

A string by which "fix all" recognises the same kind of edit. [More](modules/06-code-fixes/advanced.en.md)

## Analyzer

<!-- match: `DiagnosticAnalyzer`, analyzer, analyzers -->

An extension of the compiler that checks code and reports diagnostics. [More](modules/05-analyzers/basics.en.md)

## DiagnosticDescriptor

<!-- match: `DiagnosticDescriptor` -->

The description of a rule: an id, a title, a text, a category and a severity. [More](modules/05-analyzers/basics.en.md)

## .editorconfig

<!-- match: `.editorconfig` -->

A file of editor settings and analysis rules; it applies to a folder and the nested ones. [More](modules/05-analyzers/basics.en.md)

## AD0001

<!-- match: `AD0001` -->

A compiler warning about an exception inside an analyzer. [More](modules/05-analyzers/expert.en.md)

## AdditionalFiles

<!-- match: `AdditionalFiles` -->

Files of a project that are passed to analyzers and generators. [More](modules/05-analyzers/advanced.en.md)

## Incremental generator

<!-- match: `IIncrementalGenerator`, incremental generator, generator, generators -->

An extension of the compiler that adds source code to a project and repeats only the changed work. [More](modules/07-source-generators/basics.en.md)

## ForAttributeWithMetadataName

<!-- match: `ForAttributeWithMetadataName` -->

A fast selection of declarations marked with an attribute of a given full name. [More](modules/07-source-generators/basics.en.md)

## CS8785

<!-- match: `CS8785` -->

A warning: a generator ended with an exception and created nothing. [More](modules/07-source-generators/expert.en.md)

## EmitCompilerGeneratedFiles

<!-- match: `EmitCompilerGeneratedFiles` -->

A project property: save the created files to disk. [More](modules/07-source-generators/basics.en.md)

## Test markup

<!-- match: markup -->

Brackets `[\|…\|]` in the text of a sample that mark the place of an expected diagnostic. [More](modules/08-testing/basics.en.md)

## Snapshot

<!-- match: snapshot, snapshots -->

An expected result in a file accepted once by a human; a test compares a new one with it. [More](modules/08-testing/advanced.en.md)

## ReferenceAssemblies

<!-- match: `ReferenceAssemblies` -->

Assemblies and packages a sample in a test is compiled with. [More](modules/08-testing/basics.en.md)

## TrackedSteps

<!-- match: `TrackedSteps` -->

Recorded steps of a generator with the reason each one ran. [More](modules/08-testing/expert.en.md)

## EquatableArray

<!-- match: `EquatableArray` -->

A wrapper over an array that compares elements and not the reference; generator projects write it themselves. [More](modules/09-performance/advanced.en.md)

## ReportAnalyzer

<!-- match: `ReportAnalyzer` -->

A build property: show the time of every analyzer and generator. [More](modules/09-performance/basics.en.md)

## CompilationProvider

<!-- match: `CompilationProvider` -->

A data source of a generator with the whole compilation; changes with every edit. [More](modules/09-performance/advanced.en.md)

## .globalconfig

<!-- match: `.globalconfig`, `is_global`, `global_level` -->

A file of rule settings for a whole project; weaker than `.editorconfig`, convenient to ship in a package. [More](modules/10-packaging/basics.en.md)

## CS9057

<!-- match: `CS9057` -->

A warning: an analyzer is built for a newer compiler and is not loaded. [More](modules/10-packaging/advanced.en.md)

## DevelopmentDependency

<!-- match: `DevelopmentDependency` -->

A mark of a package that is needed only during development and is not passed further. [More](modules/10-packaging/basics.en.md)

## Interceptor

<!-- match: interceptor, interceptors, `InterceptsLocation` -->

A method by which the compiler replaces one particular call at build time. [More](modules/11-interceptors-and-scripting/basics.en.md)

## Scripting API

<!-- match: Scripting API, `CSharpScript` -->

A Roslyn library that compiles and runs a string of C# inside a program. [More](modules/11-interceptors-and-scripting/basics.en.md)

## AssemblyLoadContext

<!-- match: `AssemblyLoadContext` -->

A scope of loading assemblies; a collectible one can be unloaded. [More](modules/11-interceptors-and-scripting/advanced.en.md)

## SymbolFinder

<!-- match: `SymbolFinder` -->

A search for references, implementations and descendants of a symbol over a whole solution. [More](modules/12-tooling/basics.en.md)

## TryApplyChanges

<!-- match: `TryApplyChanges` -->

Writes a new snapshot of a solution to disk; `false` if the solution has changed meanwhile. [More](modules/12-tooling/basics.en.md)

## Design-time build

<!-- match: design-time build, design-time builds -->

Running MSBuild targets without compiling to learn the files, references and options of a project. [More](modules/12-tooling/expert.en.md)
