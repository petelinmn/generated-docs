---
title: "19 · Design and idioms: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 19 · Design and idioms: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Guidelines and a review checklist.

## Naming and documentation

- A package name is short, lower-case, without underscores; a use reads `http.Client`, not `http.HTTPClient`.
- No `Get` prefix on getters: `u.Name()`.
- A one-method interface takes an `-er` suffix: `Reader`, `Notifier`.
- Initialisms keep one case: `userID`, `ServeHTTP`.
- The shorter the scope, the shorter the name.
- The comment of an exported name starts with that name; `go doc` shows it.
- Sentinel errors are `ErrXxx`, error types `XxxError`; error strings start lower-case with no period.

## API contracts

- "Accept interfaces, return concrete types".
- `context.Context` is the first parameter, not a struct field.
- A library does not call `os.Exit` or `log.Fatal` and does not panic on expected errors.
- A library starts no goroutine without a way to stop it; whoever starts it waits for it.
- Prefer synchronous functions: the caller can add concurrency.
- Document whether a type is goroutine-safe and who owns a passed slice or map.
- Adding a method to an exported interface, or a field to a struct built without field names, breaks other people's code.
- No mutable global state and no work in `init`.

## Review checklist

| Check | Tool |
|---|---|
| Formatting | `gofmt` |
| Suspicious constructs | `go vet` |
| Deeper static analysis | `staticcheck`, `golangci-lint` |
| Races | `go test -race` |
| Vulnerable dependencies | `govulncheck` |
| Outdated idioms | `go fix` |
| Errors not ignored, goroutines finish, resources closed | your eyes |

Style references are Effective Go and Go Code Review Comments. The popular "standard layouts" from third-party repositories are not official: the official module layout guide is go.dev/doc/modules/layout.

> ⚠️ Check: `staticcheck`, `golangci-lint`, `govulncheck` and `go test -race` were not run here.

## Interview questions

<details><summary>1. Why `internal`?</summary>

To hide packages from outside imports.

→ [basics](basics.en.md#a-service-layout)

</details>

<details><summary>2. How to split into packages?</summary>

By domain.

→ [basics](basics.en.md#a-service-layout)

</details>

<details><summary>3. Is a DI container needed?</summary>

Usually not.

→ [basics](basics.en.md#test-doubles)

</details>

<details><summary>4. Are import cycles allowed?</summary>

No.

→ [basics](basics.en.md#import-cycles)

</details>

<details><summary>5. What is a useful zero value?</summary>

The type works without a constructor.

→ [advanced](advanced.en.md#a-useful-zero-value)

</details>

<details><summary>6. When are functional options useful?</summary>

With many optional settings.

→ [advanced](advanced.en.md#functional-options)

</details>

<details><summary>7. Why is `err != nil` with a nil pointer?</summary>

The interface holds a type.

→ [advanced](advanced.en.md#the-typed-nil)

</details>

<details><summary>8. When does `defer` run?</summary>

When the function returns.

→ [advanced](advanced.en.md#defer-in-a-loop)

</details>

<details><summary>9. Where does `context` go?</summary>

As the first parameter.

→ [expert](expert.en.md#api-contracts)

</details>

<details><summary>10. May a library call `log.Fatal`?</summary>

It should not.

→ [expert](expert.en.md#api-contracts)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [06 · Packages and modules](../../modules/06-packages-and-modules/overview.en.md)
- [07 · Testing](../../modules/07-testing/overview.en.md)
- [Dependency injection](../../../software-design/modules/07-dependency-injection/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [Architecture in C#](../../../csharp/modules/21-architecture/overview.en.md)

## Sources

- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [Effective Go](https://go.dev/doc/effective_go)
- [Go Code Review Comments](https://go.dev/wiki/CodeReviewComments)
- [Package names](https://go.dev/blog/package-names)
- [Go doc comments](https://go.dev/doc/comment)
- [Frequently asked questions: nil error](https://go.dev/doc/faq#nil_error)
