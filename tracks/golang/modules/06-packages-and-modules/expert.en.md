---
title: "06 · Packages and modules: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 06 · Packages and modules: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). The supply chain and the build.

## Proxy, checksums and private modules

| Variable | Purpose | Default |
|---|---|---|
| `GOPROXY` | where modules are downloaded from | `https://proxy.golang.org,direct` |
| `GOSUMDB` | the checksum database | `sum.golang.org` |
| `GOPRIVATE` | paths bypassing the proxy and sumdb | empty |
| `GOFLAGS` | default flags for `go` commands | empty |
| `GOMODCACHE` | the module cache | `$GOPATH/pkg/mod` |

`go mod verify` checks the cache against `go.sum`; `go mod vendor` copies dependencies into the repository. A published version cannot be "rewritten": the proxy and sumdb remember the first. A bad version is withdrawn with a `retract` directive in a new release. `govulncheck` finds known vulnerabilities.

> ⚠️ Check: `govulncheck`, `retract` and `vendor` were not run in this module.

## go.mod directives

| Directive | Effect |
|---|---|
| `module` | the module path |
| `go` | language version and minimum toolchain |
| `toolchain` | the preferred toolchain |
| `require` | dependencies; `// indirect` means not imported directly |
| `replace`, `exclude` | substituting and banning versions, main module only |
| `retract` | withdrawing your own versions |
| `tool` | development tools run with `go tool` |
| `godebug` | behaviour settings |
| `ignore` | directories left out of patterns like `./...` (Go 1.25) |

## Build information

`main.go`:

```go
package main

import (
	"fmt"
	"runtime/debug"
)

var version = "dev" // overridden at build time

func main() {
	fmt.Println("version:", version)
	if info, ok := debug.ReadBuildInfo(); ok {
		fmt.Println("module:", info.Main.Path, "built with", info.GoVersion)
	}
}
```

```console
$ go run -ldflags "-X main.version=1.4.2" .
version: 1.4.2
module: learn built with go1.27.0
```

`debug.ReadBuildInfo` knows dependency versions, and when building from a repository `go build` also records the VCS revision. Inspect a finished file with `go version -m app`.

## Interview questions

<details><summary>1. Package versus module?</summary>

A folder of code versus a versioned tree of packages.

→ [basics](basics.en.md#packages)

</details>

<details><summary>2. What is the initialization order?</summary>

Imports, variables, `init`, then `main`.

→ [basics](basics.en.md#packages)

</details>

<details><summary>3. What is in `go.sum`?</summary>

Module checksums.

→ [basics](basics.en.md#gomod-and-dependencies)

</details>

<details><summary>4. Who can import `a/internal/x`?</summary>

Packages under `a/`.

→ [advanced](advanced.en.md#internal)

</details>

<details><summary>5. How to break an import cycle?</summary>

A third package or a consumer-side interface.

→ [advanced](advanced.en.md#import-cycles)

</details>

<details><summary>6. What is minimal version selection?</summary>

The highest required version is taken.

→ [advanced](advanced.en.md#module-versions)

</details>

<details><summary>7. What changes in the path for v2?</summary>

`/v2` is appended.

→ [advanced](advanced.en.md#module-versions)

</details>

<details><summary>8. Do dependents see your `replace`?</summary>

No.

→ [advanced](advanced.en.md#replace-and-workspaces)

</details>

<details><summary>9. What is `GOPRIVATE` for?</summary>

Private modules bypassing proxy and sumdb.

→ [expert](expert.en.md#proxy-checksums-and-private-modules)

</details>

<details><summary>10. How to set a version at build time?</summary>

`-ldflags "-X main.version=..."`.

→ [expert](expert.en.md#build-information)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
