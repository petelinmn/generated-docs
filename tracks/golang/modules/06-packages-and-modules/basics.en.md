---
title: "06 · Packages and modules: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Packages and modules: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Packages, modules and dependencies.

## Packages

All files in one folder belong to one package and see each other's names. A package name is short, lower case, without underscores; outside it is written before the name: `config.Port`. Hence not `config.ConfigPort`.

`main.go`:

```go
package main

import (
	"fmt"

	"learn/config"
)

func main() {
	fmt.Println("main:", config.Port)
}
```

`config/config.go`:

```go
// Package config holds settings.
package config

import "fmt"

var Port = defaultPort() // package variables are initialized first

func defaultPort() int {
	fmt.Println("config: variables")
	return 8080
}

func init() {
	fmt.Println("config: init")
}
```

```console
$ go run .
config: variables
config: init
main: 8080
```

Imported packages are initialized first: variables, then `init()`. An `_ "path"` import exists only for that side effect (registering a driver, for example).

## go.mod and dependencies

`main.go`:

```go
package main

import (
	"fmt"

	"golang.org/x/sync/errgroup"
)

func main() {
	var group errgroup.Group
	group.Go(func() error { return nil })
	group.Go(func() error { return fmt.Errorf("second task failed") })
	fmt.Println(group.Wait())
}
```

`go.mod`:

```text
module example.com/app

go 1.27

require golang.org/x/sync v0.25.0
```

```console
$ go run .
second task failed
```

`go get path@version` adds or changes a requirement; `go mod tidy` removes the unused and adds the missing. `go.sum` holds checksums; commit both files.

## Why is this dependency here

```console
$ go mod why -m golang.org/x/sync
# golang.org/x/sync
example.com/app
golang.org/x/sync/errgroup
```

Also useful: `go list -m all` (every module in the build), `go mod graph`, and `go list -m -u all` (available updates).

## Related materials

- [Advanced theory](advanced.en.md)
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
