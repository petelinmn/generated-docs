---
title: "Go"
lang: en
track: golang
kind: track
doc: overview
slug: golang
tags: [golang, concurrency, goroutines, backend]
versions: "Go 1.27"
default_level: 4
status: draft
updated: 2026-12-28
---

# Go

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Go (golang) is a statically typed, compiled, garbage-collected language created at Google. It is deliberately small: few constructs, one formatting style, and build, test and profiling tools in the box. Concurrency is part of the language: goroutines and channels. A program builds into a single executable, which suits services, containers and command-line tools.

**Prerequisites:** any programming language and a command line. Comparing with [C#](../csharp/overview.en.md) and [Python](../python/overview.en.md) helps.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | Go 1.27 (`go version`) |
| Editor | VS Code with the Go extension (the `gopls` server) |
| Formatting and checks | `gofmt`, `go vet`, `go fix` |
| Module code | levels 1–4 without `code/`: examples inside the documents |
| Level 6 tests | the standard `testing` package, `go test ./...` in `code/` |
| Run an example | save it as `main.go`, then `go mod init learn` and `go run .` |

> Examples in the documents are complete programs: copy one into `main.go` and run it. The output shown was produced by running on Go 1.27 under Windows.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Basics and tooling](modules/01-basics-and-toolchain/overview.en.md) — `go` and `go.mod`, variables, types, constants, control flow
- [02 · Slices, maps and strings](modules/02-slices-maps-strings/overview.en.md) — arrays, `append`, shared memory, `map`, runes and UTF-8
- [03 · Functions, structs and methods](modules/03-functions-structs-methods/overview.en.md) — multiple results, `defer`, closures, pointers, receivers
- [04 · Interfaces](modules/04-interfaces/overview.en.md) — implicit satisfaction, embedding, type switches, nil in interfaces
- [05 · Errors](modules/05-errors/overview.en.md) — error values, wrapping, `errors.Is` and `AsType`, `panic` and `recover`
- [06 · Packages and modules](modules/06-packages-and-modules/overview.en.md) — exports, `internal`, versioning, `go.sum`, workspaces
- [07 · Testing](modules/07-testing/overview.en.md) — table tests, benchmarks, fuzzing, coverage, `synctest`

### Part 2. Advanced topics

- [08 · Generics and iterators](modules/08-generics-and-iterators/overview.en.md) — type parameters, constraints, generic methods, range over functions
- [09 · Goroutines and channels](modules/09-goroutines-and-channels/overview.en.md) — starting, channels, `select`, pipelines, leaks
- [10 · Synchronization and context](modules/10-synchronization-and-context/overview.en.md) — `Mutex`, `WaitGroup`, `Once`, atomics, cancellation and timeouts
- [11 · I/O and encoding](modules/11-io-and-encoding/overview.en.md) — `io.Reader` and `Writer`, files, JSON, time
- [12 · HTTP services](modules/12-http-services/overview.en.md) — `net/http`, routing, middleware, the client, timeouts, shutdown
- [13 · Databases](modules/13-databases/overview.en.md) — `database/sql`, the pool, transactions, `NULL`, injection
- [14 · Logging and configuration](modules/14-logging-and-configuration/overview.en.md) — `log/slog`, flags, environment, building and shipping

### Part 3. Expert topics

- [15 · Memory and garbage collection](modules/15-memory-and-gc/overview.en.md) — stack and heap, escape analysis, `GOGC`, `GOMEMLIMIT`
- [16 · Scheduler and memory model](modules/16-scheduler-and-memory-model/overview.en.md) — G, M, P, preemption, happens-before, the race detector
- [17 · Performance and profiling](modules/17-performance-and-profiling/overview.en.md) — benchmarks, `pprof`, tracing, PGO
- [18 · Reflection, unsafe and code generation](modules/18-reflection-unsafe-and-codegen/overview.en.md) — `reflect`, tags, `unsafe`, `go generate`, build tags, cgo
- [19 · Design and idioms](modules/19-design-and-idioms/overview.en.md) — project layout, dependencies, package APIs, common mistakes

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [Go: web services](../go-web/overview.en.md) — child track
- [Go: databases](../go-databases/overview.en.md) — child track
- [Kubernetes operators in Go](../kubernetes-operators/overview.en.md) — child track
- [C#](../csharp/overview.en.md) and [Python](../python/overview.en.md) — a different approach to errors, types and concurrency
- [Docker](../docker/overview.en.md) and [Kubernetes](../kubernetes/overview.en.md) — both written in Go; containerizing Go services
- [System Design](../system-design/overview.en.md) — the services Go is often used to write
- [PostgreSQL](../postgresql/overview.en.md) — a database for services
- [Go: concurrency](../go-concurrency/overview.en.md) — child track
- [Go: microservices](../go-microservices/overview.en.md) — child track

## Sources

- [The Go Programming Language Specification](https://go.dev/ref/spec)
- [Effective Go](https://go.dev/doc/effective_go)
- [Standard library](https://pkg.go.dev/std)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
