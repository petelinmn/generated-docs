---
title: "06 · Packages and modules: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Packages and modules: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Boundaries, versions and local development.

## internal

`main.go`:

```go
package main

import (
	"fmt"

	"learn/store/internal/codec"
)

func main() { fmt.Println(codec.Encode("x")) }
```

`store/internal/codec/codec.go`:

```go
package codec

func Encode(s string) string { return "<" + s + ">" }
```

```console
$ go build ./...
package learn
    main.go:6:2: use of internal package learn/store/internal/codec not allowed
```

A package under `store/internal/` can be imported only by packages under `store/`. The compiler enforces it.

## Import cycles

`a/a.go`:

```go
package a

import "learn/b"

func A() { b.B() }
```

`b/b.go`:

```go
package b

import "learn/a"

func B() { a.A() }
```

```console
$ go build ./...
package learn/a
    imports learn/b from a.go
    imports learn/a from b.go: import cycle not allowed
```

Break a cycle by moving the shared type into a third package, or by declaring an interface on the consumer's side.

## Module versions

Versions are semantic (`v1.4.2`) and are repository tags. If different dependencies need different versions of one module, **the highest of the required ones** is taken (minimal version selection) — but not the newest published. An incompatible version 2 gets a new path, `example.com/lib/v2`, and can coexist with v1.

A pseudo-version like `v0.0.0-20260101120000-abcdef123456` points at an untagged commit.

## replace and workspaces

`go.mod`:

```text
module example.com/app

go 1.27

require example.com/greet v0.0.0

replace example.com/greet => ./greet
```

`main.go`:

```go
package main

import (
	"fmt"

	"example.com/greet"
)

func main() { fmt.Println(greet.Hello("modules")) }
```

`greet/go.mod`:

```text
module example.com/greet

go 1.27
```

`greet/greet.go`:

```go
package greet

func Hello(name string) string { return "hello, " + name }
```

```console
$ go run .
hello, modules
```

`replace` applies only in the main module: those depending on you will not see it. For working on several modules at once `go.work` is better, and it stays out of `go.mod`:

```bash
go work init ./app ./greet
```

> ⚠️ Check: The `go work init` command was not run here.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Basics and tooling](../../modules/01-basics-and-toolchain/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Python packaging](../../../python/modules/16-packaging/overview.en.md)

## Sources

- [Modules reference](https://go.dev/ref/mod)
- [go.mod reference](https://go.dev/doc/modules/gomod-ref)
- [Managing dependencies](https://go.dev/doc/modules/managing-dependencies)
- [Workspaces tutorial](https://go.dev/doc/tutorial/workspaces)
- [Minimal version selection](https://go.dev/ref/mod#minimal-version-selection)
- [Package initialization](https://go.dev/ref/spec#Package_initialization)
