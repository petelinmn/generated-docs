---
title: "Glossary: .NET internals"
lang: en
track: dotnet-internals
kind: track
doc: glossary
slug: dotnet-internals
tags: [dotnet-internals, glossary]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Glossary: .NET internals

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## CLR

<!-- match: =CLR -->

The .NET runtime: loads assemblies, compiles methods, manages memory and exceptions. [More](modules/01-runtime-and-il/basics.en.md)

## IL

<!-- match: =IL -->

Intermediate language: commands over a stack, the same for all processors. [More](modules/01-runtime-and-il/basics.en.md)

## Metadata

<!-- match: metadata -->

The inventory of types, methods and fields inside an assembly. [More](modules/01-runtime-and-il/basics.en.md)

## Metadata token

<!-- match: metadata token, method token -->

A number made of a table and a row by which IL refers to a type or a method. [More](modules/01-runtime-and-il/expert.en.md)

## Load context

<!-- match: load context, `AssemblyLoadContext` -->

A separate set of loaded assemblies; one assembly in two contexts gives different types. [More](modules/02-assembly-loading/advanced.en.md)

## Shared framework

<!-- match: shared framework -->

The .NET libraries installed on a machine once for all programs. [More](modules/02-assembly-loading/basics.en.md)

## Lazy assembly loading

<!-- match: loading is lazy -->

An assembly is loaded when a method that needs its type is compiled. [More](modules/02-assembly-loading/basics.en.md)

## JIT

<!-- match: =JIT -->

The part of the runtime that translates the IL of a method to machine code at run time. [More](modules/04-jit/basics.en.md)

## Tiered compilation

<!-- match: tiered compilation, tier 0, tier 1 -->

First quick code without optimizations, then improved code for frequent methods. [More](modules/04-jit/basics.en.md)

## Inlining

<!-- match: inlining -->

Putting the body of a method in place of a call. [More](modules/04-jit/basics.en.md)

## PGO

<!-- match: =PGO -->

Profile-guided optimization: the JIT takes into account which types and branches occurred. [More](modules/04-jit/advanced.en.md)

## ReadyToRun

<!-- match: ReadyToRun -->

Machine code prepared at publishing and lying next to IL. [More](modules/04-jit/basics.en.md)

## OSR

<!-- match: =OSR -->

Replacing the code of a method in the middle of a running loop. [More](modules/04-jit/expert.en.md)

## Escape analysis

<!-- match: escape analysis -->

A check whether an object leaves a method; if not, the heap is not needed. [More](modules/04-jit/expert.en.md)

## Object header

<!-- match: object header -->

Service bytes before an object: a lock, a hash code or the number of a sync block. [More](modules/03-type-system-and-layout/expert.en.md)

## Method table

<!-- match: method table, type pointer -->

The description of a type in memory: size, methods, parent, map of references. Every object points to it. [More](modules/03-type-system-and-layout/basics.en.md)

## Boxing

<!-- match: boxing -->

Copying a struct value into a new heap object. [More](modules/03-type-system-and-layout/basics.en.md)

## Alignment

<!-- match: alignment -->

Placing a field at an address divisible by its size; creates gaps. [More](modules/03-type-system-and-layout/basics.en.md)

## False sharing

<!-- match: false sharing -->

Threads write to different data of one cache line and hinder each other. [More](modules/03-type-system-and-layout/advanced.en.md)

## Sync block

<!-- match: sync block -->

A separate runtime record for an object whose header is not enough. [More](modules/03-type-system-and-layout/expert.en.md)
