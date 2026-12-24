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
updated: 2026-12-24
---

# 06 · Packages and modules: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

All programs so far fit in one file. When code grows it is split into packages and projects with dependencies are assembled into modules. In [module 05](../05-errors/basics.en.md) errors were returned from functions of one package; here code is laid out into folders and questions of visibility and versions appear. By the end of the module the reader can:

- create packages and import them by the module path;
- explain what is exported (an uppercase first letter) and what is hidden;
- restrict the public API with the `internal` folder;
- add dependencies and read `go.mod`, `go.sum`, `go mod why`.

## The model: a building, floors and a pass

A **package** is a folder where all `.go` files have one package name and see each other's names. A **module** is a tree of packages with a shared `go.mod` file; a module is versioned as a whole. An analogy: a module is a building, packages are floors and visibility is a pass: an uppercase letter allows entry from outside and a lowercase one keeps the name inside the floor. The `internal` folder is service rooms closed to other buildings. A **dependency** is another module in `go.mod` with a version; `go.sum` keeps checksums so that the build gets exactly the same files.

```mermaid
flowchart TB
  subgraph M["module example.com/shop"]
    MAIN["main"] --> SHOP["shop (public)"]
    MAIN --> ST["internal/store"]
    SHOP --> ST
  end
  EXT["another module"] -->|"import shop: ok"| SHOP
  EXT -.->|"import internal/store: error"| ST
  M -->|"go.mod + go.sum"| DEP["golang.org/x/sync v0.25.0"]
```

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

## A scenario: your own package, `internal` and visibility

A shop project made of three parts: the root `main`, the public package `shop` and the internal `internal/store`. The structure and files (module `example.com/shop`, Go 1.27):

```text
shop/
├── go.mod                  module example.com/shop
├── main.go
├── shop/shop.go            package shop (public)
└── internal/store/store.go package store (only for this module)
```

`main.go`:

```go
package main

import (
	"fmt"

	"example.com/shop/internal/store"
	"example.com/shop/shop"
)

func main() {
	s := store.New()
	s.Add("apple", 3)
	fmt.Println(shop.Describe(s), s.Count())
}
```

`internal/store/store.go`:

```go
// Package store keeps item counts.
package store

type Store struct {
	items map[string]int // lower case: not visible outside the package
}

func New() *Store { return &Store{items: map[string]int{}} }

func (s *Store) Add(name string, n int) { s.items[name] += n }

func (s *Store) Count() int {
	total := 0
	for _, n := range s.items {
		total += n
	}
	return total
}
```

`shop/shop.go`:

```go
// Package shop describes a store.
package shop

import (
	"fmt"

	"example.com/shop/internal/store"
)

func Describe(s *store.Store) string { return fmt.Sprintf("store with %d items", s.Count()) }
```

```console
$ go run .
store with 3 items 3
```

If the package `main` touches the unexported field (`store.New().items`) the build fails:

```text
.\bad.go:5:41: store.New().items undefined (cannot refer to unexported field items)
```

Another module cannot import `internal`:

```text
main.go:3:8: use of internal package example.com/shop/internal/store not allowed
```

### Walkthrough

- Visibility is set by the case of the first letter: `Describe`, `New`, `Add` are exported and `items` is not. So the field cannot be changed bypassing the methods.
- The `internal` folder restricts import: packages inside it are available only to code inside the parent tree (here the module `example.com/shop`). It is a way not to turn every package into a public API.
- An import path is the module path plus a folder (`example.com/shop/internal/store`) and not the package name.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| code is needed only inside the project | a package in `internal/` | a public package (any name must be maintained later) |
| reuse code in other projects | a separate public module with versions | copying files |
| hide implementation details | lowercase names of fields and functions | export everything |
| several related modules on one machine | a `go.work` workspace | `replace` in every `go.mod` |
| find out why a dependency is needed | `go mod why -m` | deleting at random |

Comparison with analogues: Go packages are closer to namespaces of [C#](../../../csharp/modules/01-dotnet-platform/overview.en.md) but visibility is set by case and not by the keywords `public` and `internal`. Unlike [Python](../../../python/modules/04-modules-and-packages/overview.en.md) there is no `__init__.py` and cyclic imports are forbidden. Dependency versions in `go.mod` are like those of [Python packages](../../../python/modules/16-packaging/overview.en.md) but the minimal suitable version is selected. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What happens if the function `Describe` is renamed to `describe` and called from `main`?
2. What happens if package `a` imports package `b` and `b` imports `a`?
3. What does `go mod tidy` do?

<details>
<summary>Answers</summary>

1. The build fails: `undefined: shop.describe (but have Describe)`: a lowercase name is visible only inside the package `shop`.
2. The build fails with `import cycle not allowed`: cyclic imports are forbidden in Go; the shared part is moved to a third package.
3. It removes unused dependencies from `go.mod` and adds the missing ones, based on the imports in the code.

</details>

## Summary

- A package is a folder with one package name; the name is short, lowercase, without underscores and in a call it stands before the name (`config.Port`).
- A name is exported if it starts with an uppercase letter; lowercase names are hidden inside the package.
- Packages inside `internal/` can be imported only by code from the parent tree.
- Imported packages are initialized first: variables and then `init()`.
- `go.mod` holds the module name and dependencies, `go.sum` holds checksums; `go mod tidy` puts them in order and `go mod why` explains a dependency.

**Next:** how to check that code works — table tests, benchmarks and fuzzing — in [module 07](../07-testing/basics.en.md).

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
