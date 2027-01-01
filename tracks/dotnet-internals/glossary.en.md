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

## Generation

<!-- match: generation, generations -->

A group of objects of one age; the young are checked more often than the old. [More](modules/05-gc/basics.en.md)

## Roots

<!-- match: roots -->

Variables, static fields and other places from which the collector starts walking live objects. [More](modules/05-gc/basics.en.md)

## LOH

<!-- match: =LOH -->

The large object heap, from 85,000 bytes; cleaned only by a full collection. [More](modules/05-gc/advanced.en.md)

## POH

<!-- match: =POH -->

The heap of objects that must not be moved. [More](modules/05-gc/advanced.en.md)

## Write barrier

<!-- match: write barrier, card table -->

Code run when a reference is written that remembers where old objects point to young ones. [More](modules/05-gc/expert.en.md)

## Background collection

<!-- match: background collection, background GC -->

A full collection during which the program works almost all the time. [More](modules/05-gc/expert.en.md)

## Memory leak

<!-- match: leak, memory leak -->

Objects are no longer needed but can be reached by references, and the collector keeps them. [More](modules/06-memory-problems/basics.en.md)

## Dump

<!-- match: dump -->

A copy of a process's memory in a file to study without the process itself. [More](modules/06-memory-problems/basics.en.md)

## Finalizer

<!-- match: finalizer, finalizers -->

A method the runtime calls before removing an object; delays the removal by one collection. [More](modules/06-memory-problems/advanced.en.md)

## Array pool

<!-- match: array pool, `ArrayPool` -->

A store of buffers that are taken and returned instead of creating new ones. [More](modules/06-memory-problems/advanced.en.md)

## Weak table

<!-- match: weak table, `ConditionalWeakTable` -->

Links data to an object without holding it in memory. [More](modules/06-memory-problems/expert.en.md)

## Thread pool

<!-- match: thread pool -->

A permanent set of threads with a queue of short jobs. [More](modules/07-threads-and-thread-pool/basics.en.md)

## Pool starvation

<!-- match: starvation -->

All pool threads are waiting, and new jobs stand in the queue while the processor is free. [More](modules/07-threads-and-thread-pool/basics.en.md)

## Deadlock

<!-- match: deadlock -->

Threads hold one lock each and wait for the other's. [More](modules/07-threads-and-thread-pool/advanced.en.md)

## Memory barrier

<!-- match: full barrier -->

A ban on moving reads and writes across this point. [More](modules/07-threads-and-thread-pool/expert.en.md)

## State machine

<!-- match: state machine, the machine -->

The struct into which the compiler turns an `async` method: a step number and variables. [More](modules/08-async-internals/basics.en.md)

## Continuation

<!-- match: continuation, continuations -->

The rest of a method after `await`, run when the operation ends. [More](modules/08-async-internals/basics.en.md)

## Synchronization context

<!-- match: synchronization context, `SynchronizationContext` -->

Says where to return code after `await`, for example to the window thread. [More](modules/08-async-internals/advanced.en.md)

## ExecutionContext

<!-- match: ExecutionContext -->

Data of a logical chain of calls that moves between threads; `AsyncLocal` rests on it. [More](modules/08-async-internals/advanced.en.md)

## Runtime async

<!-- match: runtime async -->

The .NET 11 mode in which the runtime itself manages stopping and continuing `async` methods. [More](modules/08-async-internals/expert.en.md)

## Stack unwinding

<!-- match: unwinding -->

The second pass of an exception: methods end one after another, `finally` blocks run. [More](modules/09-exceptions-and-stacks/basics.en.md)

## Exception filter

<!-- match: `when` filter, filter -->

The `when` condition of a `catch`; runs before the stack is unwound. [More](modules/09-exceptions-and-stacks/basics.en.md)

## Crash dump

<!-- match: crash dump -->

A copy of memory the runtime saves when a process crashes. [More](modules/09-exceptions-and-stacks/expert.en.md)

## EventPipe

<!-- match: EventPipe -->

The runtime mechanism that passes events and stacks to tools on any system. [More](modules/10-diagnostics-tools/expert.en.md)

## Trace

<!-- match: trace -->

A record of a program's events and stacks over several seconds. [More](modules/10-diagnostics-tools/basics.en.md)

## Runtime counter

<!-- match: counters, counter -->

A number the runtime updates constantly: load, allocations, pauses. [More](modules/10-diagnostics-tools/basics.en.md)

## Diagnostic port

<!-- match: diagnostic port -->

The channel through which tools connect to a .NET process. [More](modules/10-diagnostics-tools/expert.en.md)

## Trimming

<!-- match: trimming -->

Removing the code that cannot be reached from the entry point. [More](modules/11-native-aot-and-trimming/basics.en.md)

## Native AOT

<!-- match: Native AOT, AOT -->

Compiling a .NET program into a native executable before the start, without the JIT. [More](modules/11-native-aot-and-trimming/basics.en.md)

## False trail

<!-- match: false trail, false trails -->

A striking sign that is not connected with the reason of an accident. [More](modules/12-investigations/advanced.en.md)
