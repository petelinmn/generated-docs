---
title: "Glossary: Go"
lang: en
track: golang
kind: track
doc: glossary
slug: golang
tags: [golang, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-09
---

# Glossary: Go

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Toolchain

<!-- match: toolchain, тулчейн, тулчейна -->

The compiler and the tools of the `go` command: build, test, format, modules. [More](modules/01-basics-and-toolchain/basics.en.md)

## gofmt

<!-- match: gofmt, `go fmt` -->

The standard Go code formatter. [More](modules/01-basics-and-toolchain/basics.en.md)

## Zero value

<!-- match: zero value, zero values -->

The default of a declared variable: `0`, `""`, `false`, `nil`. [More](modules/01-basics-and-toolchain/basics.en.md)

## Slice

<!-- match: slice, slices -->

A window onto an array: pointer, length and capacity. A copied slice sees the same data. [More](modules/02-slices-maps-strings/basics.en.md)

## Rune

<!-- match: rune, runes -->

A Unicode code point of type `int32`. A string holds UTF-8 bytes, not runes. [More](modules/02-slices-maps-strings/basics.en.md)

## Receiver

<!-- match: receiver, receivers -->
<!-- in: modules/03-functions-structs-methods, modules/04-interfaces -->

The value a method is called on; a value receiver gets a copy, a pointer receiver the object itself. [More](modules/03-functions-structs-methods/basics.en.md)

## Embedding

<!-- match: embedding -->

An unnamed field: the embedded type's methods become available on the outer one. [More](modules/03-functions-structs-methods/basics.en.md)

## defer

<!-- match: `defer` -->

Postpones a call until the function returns; deferred calls run in reverse order. [More](modules/05-errors/basics.en.md)

## panic and recover

<!-- match: `panic`, `recover`, паника, паники, панику -->

`panic` unwinds the stack, and `recover` inside a `defer` can stop it. [More](modules/05-errors/basics.en.md)

## Interface

<!-- match: interface, interfaces -->

A set of methods; a type implements it implicitly by having them. [More](modules/04-interfaces/basics.en.md)

## Error wrapping

<!-- match: wrapping, error wrapping, `%w`, errors.Is, errors.As -->

An error carrying its cause (`%w`); `errors.Is` and `errors.As` find it. [More](modules/05-errors/basics.en.md)

## Module and package

<!-- match: go.mod, `go.sum`, go.sum -->

A package is a directory of code; a module is a versioned set of packages declared in `go.mod`. [More](modules/06-packages-and-modules/basics.en.md)

## Table-driven tests

<!-- match: table-driven -->

One test looping over a list of input and expected result cases. [More](modules/07-testing/basics.en.md)

## Generics

<!-- match: generics, generic -->

Functions and types with type parameters and constraints on them. [More](modules/08-generics-and-iterators/basics.en.md)

## Iterator

<!-- match: iterator, iterators, iter.Seq -->

A function that hands elements to a `for range` loop one at a time. [More](modules/08-generics-and-iterators/basics.en.md)

## Goroutine

<!-- match: goroutine, goroutines -->

A lightweight thread managed by the Go runtime, started with `go`. [More](modules/09-goroutines-and-channels/basics.en.md)

## Channel

<!-- match: channel, channels -->

A typed conduit for passing values between goroutines. [More](modules/09-goroutines-and-channels/basics.en.md)

## select

<!-- match: `select` -->

Waits until one of several channel operations is ready. [More](modules/09-goroutines-and-channels/basics.en.md)

## Goroutine leak

<!-- match: goroutine leak, goroutine leaks -->

A goroutine blocked forever, never releasing its memory. [More](modules/09-goroutines-and-channels/basics.en.md)

## Context

<!-- match: context.Context, `context`, `ctx` -->

Carries cancellation, deadlines and request values along a call chain. [More](modules/10-synchronization-and-context/basics.en.md)

## Mutex

<!-- match: mutex, sync.Mutex -->

A lock: one goroutine at a time runs the protected section. [More](modules/10-synchronization-and-context/basics.en.md)

## WaitGroup

<!-- match: WaitGroup, sync.WaitGroup -->

A counter for waiting until a group of goroutines finishes. [More](modules/10-synchronization-and-context/basics.en.md)

## Data race

<!-- match: data race, race detector, `-race` -->

Unsynchronized concurrent access with at least one write; the `-race` flag detects it. [More](modules/10-synchronization-and-context/basics.en.md)

## Middleware

<!-- match: middleware -->

A wrapper around an HTTP handler with shared logic. [More](modules/12-http-services/basics.en.md)

## Escape analysis

<!-- match: escape analysis, escapes to the heap -->

The compiler decides whether a value can stay on the stack or must live on the heap. [More](modules/15-memory-and-gc/basics.en.md)

## Garbage collector

<!-- match: garbage collector, garbage collection, GC, GOGC -->

Reclaims unreachable objects concurrently with the program. [More](modules/15-memory-and-gc/basics.en.md)

## Scheduler

<!-- match: scheduler, GOMAXPROCS -->

The runtime part that spreads goroutines over OS threads. [More](modules/16-scheduler-and-memory-model/basics.en.md)

## Memory model

<!-- match: memory model, happens-before -->

The rules for when one goroutine's write is guaranteed visible to another. [More](modules/16-scheduler-and-memory-model/basics.en.md)

## pprof

<!-- match: pprof -->

Go's profiler for CPU, memory and blocking. [More](modules/17-performance-and-profiling/basics.en.md)

## Benchmark

<!-- match: benchmark, benchmarks -->

Measuring a function's speed with the `testing` package. [More](modules/17-performance-and-profiling/basics.en.md)

## Reflection

<!-- match: reflection, reflect -->

Inspecting and changing values by their type at run time. [More](modules/18-reflection-unsafe-and-codegen/basics.en.md)

## cgo

<!-- match: cgo -->

The mechanism for calling C code from Go. [More](modules/18-reflection-unsafe-and-codegen/basics.en.md)
