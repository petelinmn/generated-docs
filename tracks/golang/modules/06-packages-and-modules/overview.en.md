---
title: "06 · Packages and modules"
lang: en
track: golang
kind: module
doc: overview
slug: 06-packages-and-modules
part: 1
levels: [1, 2, 3, 4]
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-04
---

# 06 · Packages and modules

🌐 [Русский](overview.ru.md) · **English**

> A package is a folder and the unit of encapsulation; a module is a tree of packages with a `go.mod` and a version. Dependencies are selected predictably, and `internal` closes off what must not become API.

## In short

Package initialization, the `internal` rule, the cycle ban, adding an external dependency and `replace` were checked with Go 1.27 commands.

## Key ideas

- Upper case means exported; there are no other modifiers.
- Import cycles are forbidden.
- `internal/` is visible only within the parent tree.
- The minimal sufficient version is selected, not the newest.
- Major version 2 and above is part of the module path.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| Hide implementation within a module | `internal/` |
| Several commands in one repository | `cmd/<name>/main.go` |
| Edit a dependency together with the app | `go.work` |
| Temporarily substitute a module | `replace` |
| A private repository | `GOPRIVATE` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | packages, exports, go.mod, dependencies |
| [2. Advanced theory](advanced.en.md) | internal, versions, replace, workspaces |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 06-packages-and-modules level 5` |
| 6. Tests | not created yet — `/learn golang 06-packages-and-modules level 6` |

## Related materials

- [01 · Basics and tooling](../../modules/01-basics-and-toolchain/overview.en.md)
- [Python modules and packages](../../../python/modules/04-modules-and-packages/overview.en.md)
- [The .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md)
- [Python packaging](../../../python/modules/16-packaging/overview.en.md)
- [Go logging and configuration](../14-logging-and-configuration/overview.en.md)
- [Go design and idioms](../19-design-and-idioms/overview.en.md)
- [Rust modules and crates](../../../rust/modules/06-modules-and-crates/overview.en.md)
