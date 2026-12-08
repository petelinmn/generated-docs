---
title: "14 · Logging and configuration: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 14-logging-and-configuration
part: 2
tags: [golang, logging, configuration, structured-logging, build]
versions: "Go 1.27; log/slog; flag"
status: draft
updated: 2026-12-08
---

# 14 · Logging and configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Reference and operations.

## slog reference

| Means | Purpose |
|---|---|
| `slog.SetDefault` | the default logger; package `log` goes there too |
| `LogAttrs` | a record from `Attr` values only, fewer allocations |
| `Enabled` | skip computing expensive arguments |
| `HandlerOptions.AddSource` | file and line |
| `LogValuer` | a custom representation and lazy computation |
| `slog.NewMultiHandler` | several destinations (Go 1.26) |
| `slog.DiscardHandler` | a logger that drops everything |

Levels: `Debug` (-4), `Info` (0), `Warn` (4), `Error` (8).

> ⚠️ Check: Only the default level behaviour and `LogValuer` from the table were run.

## What to log

- An event and identifiers rather than a glued sentence: `"order failed", "orderId", id`.
- Log an error once, at the boundary that handles it.
- No passwords, tokens, personal data or whole request bodies.
- A request or trace id in every record.
- In a container write to stdout: collection and rotation belong to the platform.
- Pass user input as attributes, not in the message: handlers escape it.

## Build options

| Option | Effect |
|---|---|
| `-ldflags "-X pkg.var=v"` | set a string variable |
| `-ldflags "-s -w"` | no symbol table or debug data |
| `-trimpath` | remove local paths from the file |
| `-tags` | include files with build tags |
| `-pgo` | profile-guided optimization |
| `-race`, `-cover` | instrumented builds |
| `go version -m app` | modules and build settings inside the file |

`debug.ReadBuildInfo` gives the same information from inside the program, including the VCS revision when built from a repository.

> ⚠️ Check: `-s -w`, `-race`, `go version -m` and the VCS revision were not run here.

## Interview questions

<details><summary>1. What does `slog` add over `log`?</summary>

Levels and structured fields.

→ [basics](basics.en.md#structured-logging)

</details>

<details><summary>2. What catches a key without a value?</summary>

`go vet`.

→ [basics](basics.en.md#key-value-pairs)

</details>

<details><summary>3. Where does flag parsing stop?</summary>

At the first non-flag argument or `--`.

→ [basics](basics.en.md#flags)

</details>

<details><summary>4. How is `LookupEnv` different?</summary>

It tells empty from missing.

→ [basics](basics.en.md#environment-variables)

</details>

<details><summary>5. When to validate configuration?</summary>

At startup, all errors at once.

→ [advanced](advanced.en.md#loading-configuration)

</details>

<details><summary>6. How to hide a secret?</summary>

A type with `LogValue`.

→ [advanced](advanced.en.md#levels-and-secrets)

</details>

<details><summary>7. What must a handler wrapper override?</summary>

`Handle`, `WithAttrs`, `WithGroup`.

→ [advanced](advanced.en.md#a-custom-handler)

</details>

<details><summary>8. How to build for Linux arm64?</summary>

`GOOS=linux GOARCH=arm64 go build`.

→ [advanced](advanced.en.md#building-and-shipping)

</details>

<details><summary>9. Where to log an error?</summary>

Where it is handled, once.

→ [expert](expert.en.md#what-to-log)

</details>

<details><summary>10. Why `-trimpath`?</summary>

To remove local paths.

→ [expert](expert.en.md#build-options)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Configuration and logging in .NET](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [log/slog](https://pkg.go.dev/log/slog)
- [Structured logging with slog](https://go.dev/blog/slog)
- [flag](https://pkg.go.dev/flag)
- [os](https://pkg.go.dev/os#LookupEnv)
- [Command go: build flags](https://pkg.go.dev/cmd/go#hdr-Compile_packages_and_dependencies)
- [Command link](https://pkg.go.dev/cmd/link)
