---
title: "05 · Errors: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 05 · Errors: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Designing errors.

## An Is method and hiding the cause

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
)

type HTTPError struct{ Code int }

func (e HTTPError) Error() string { return "http " + strconv.Itoa(e.Code) }

var ErrRetryable = errors.New("retryable")

// Is lets one type match a category of errors.
func (e HTTPError) Is(target error) bool { return target == ErrRetryable && e.Code >= 500 }

func main() {
	for _, code := range []int{404, 503} {
		err := fmt.Errorf("call: %w", HTTPError{code})
		fmt.Println(err, "->", errors.Is(err, ErrRetryable))
	}

	original := errors.New("secret detail")
	hidden := fmt.Errorf("storage failed: %v", original) // %v does not wrap
	fmt.Println(hidden, errors.Is(hidden, original))
}
```

```text
call: http 404 -> false
call: http 503 -> true
storage failed: secret detail false
```

By wrapping with `%w` you make a foreign error part of your API: callers will start depending on it. If it is an implementation detail, use `%v` or return your own error.

## Three styles and their price

| Style | Upside | Downside |
|---|---|---|
| Sentinel (`var ErrX`) | simple comparison | couples packages, carries no data |
| Error type | carries data | the type becomes API |
| Behaviour check (`interface{ Timeout() bool }`) | no package dependency | less obvious |

At a system boundary (HTTP, gRPC) translate internal errors into response codes and do not hand internal details to the client.

## Subtleties

- A function returning the concrete type `*MyError` instead of `error` leads to the "non-nil interface holding nil" trap.
- `recover` works only when called directly by a deferred function.
- Since Go 1.21 `panic(nil)` becomes a `*runtime.PanicNilError`, so `recover` does not return `nil`.
- Some failures are not panics and cannot be recovered: concurrent map writes, running out of memory, all goroutines deadlocked.
- `os.Exit` and `log.Fatal` do not run deferred functions.
- Go errors carry no stack; context is built by wrapping.

> ⚠️ Check: The points about `panic(nil)`, unrecoverable failures and `os.Exit` were not verified by running in this module.

## Interview questions

<details><summary>1. What is `error`?</summary>

An interface with `Error() string`.

→ [basics](basics.en.md#errors-as-values)

</details>

<details><summary>2. Why `%w`?</summary>

So the cause can be found.

→ [basics](basics.en.md#wrapping-and-errorsis)

</details>

<details><summary>3. Why not `err == ErrNotFound`?</summary>

A wrapped error is a different value.

→ [basics](basics.en.md#wrapping-and-errorsis)

</details>

<details><summary>4. Why is `AsType` handier than `As`?</summary>

It returns the value and is type-checked.

→ [basics](basics.en.md#a-custom-error-type)

</details>

<details><summary>5. What does `errors.Join()` with no errors return?</summary>

`nil`.

→ [advanced](advanced.en.md#joining-errors)

</details>

<details><summary>6. When is a panic appropriate?</summary>

A programming error or an impossible start-up.

→ [advanced](advanced.en.md#panic-and-recover)

</details>

<details><summary>7. Will `recover` in `main` catch a goroutine's panic?</summary>

No.

→ [advanced](advanced.en.md#recover-does-not-cross-goroutines)

</details>

<details><summary>8. When `%v` instead of `%w`?</summary>

To keep the cause out of your API.

→ [expert](expert.en.md#an-is-method-and-hiding-the-cause)

</details>

<details><summary>9. What to send an HTTP client?</summary>

A code and a safe message.

→ [expert](expert.en.md#three-styles-and-their-price)

</details>

<details><summary>10. Do deferred calls run on `os.Exit`?</summary>

No.

→ [expert](expert.en.md#subtleties)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [03 · Functions, structs and methods](../../modules/03-functions-structs-methods/overview.en.md)
- [C# exceptions](../../../csharp/modules/08-exceptions/overview.en.md)
- [Python exceptions](../../../python/modules/06-exceptions-and-context-managers/overview.en.md)

## Sources

- [errors package](https://pkg.go.dev/errors)
- [Working with errors in Go 1.13](https://go.dev/blog/go1.13-errors)
- [Error handling and Go](https://go.dev/blog/error-handling-and-go)
- [Handling panics](https://go.dev/ref/spec#Handling_panics)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
