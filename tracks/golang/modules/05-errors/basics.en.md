---
title: "05 · Errors: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 05 · Errors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The methods and interfaces from [module 04](../04-interfaces/basics.en.md) prepared the ground: `error` is an interface with one method. Go has no exceptions and every function that can fail returns an error explicitly. The module shows how to create, wrap and recognize errors. By the end of the module the reader can:

- return and check an error (`if err != nil`);
- add context with `fmt.Errorf` and `%w`;
- find the cause with `errors.Is`, `errors.As` and `errors.AsType`;
- describe custom error types and tell a panic from an error.

## The model: a chain with notes

An **error** is an ordinary value that a function returns as the last result. An analogy: a parcel with a note "not delivered because…"; each carrier attaches their own note without throwing away the previous ones. **Wrapping** is adding context while keeping the original error (`%w`) and a **chain** results. A **sentinel error** is a predeclared value (`io.EOF`) compared with via `errors.Is`. A **panic** is an emergency stop for unrecoverable violations that can be caught in `defer` through `recover`.

```mermaid
flowchart LR
  A["os.Open: no such file"] -->|"%w"| B["load config: ..."]
  B -->|"%w"| C["start server: ..."]
  C --> D{"errors.Is(err, fs.ErrNotExist)?"}
  D -->|"walks the chain"| E[true]
```

## Errors as values

`error` is an interface with the single method `Error() string`.

```go
package main

import (
	"fmt"
	"strconv"
)

func parsePort(s string) (int, error) {
	n, err := strconv.Atoi(s)
	if err != nil {
		return 0, fmt.Errorf("port %q: %w", s, err) // add context, keep the cause
	}
	if n < 1 || n > 65535 {
		return 0, fmt.Errorf("port %d out of range", n)
	}
	return n, nil
}

func main() {
	for _, s := range []string{"8080", "http", "70000"} {
		port, err := parsePort(s)
		if err != nil {
			fmt.Println("error:", err)
			continue
		}
		fmt.Println("port:", port)
	}
}
```

```text
port: 8080
error: port "http": strconv.Atoi: parsing "http": invalid syntax
error: port 70000 out of range
```

Rules: handle the error or return it, not both (do not log at every level). Messages start with a lower-case letter and have no full stop, so that a chain reads as one sentence.

## Wrapping and errors.Is

```go
package main

import (
	"errors"
	"fmt"
	"io/fs"
	"os"
)

var ErrNotFound = errors.New("not found") // a sentinel error

func find(id int) error {
	return fmt.Errorf("user %d: %w", id, ErrNotFound)
}

func load(id int) error {
	if err := find(id); err != nil {
		return fmt.Errorf("load profile: %w", err)
	}
	return nil
}

func main() {
	err := load(7)
	fmt.Println(err)
	fmt.Println(err == ErrNotFound)          // the wrapper is a different value
	fmt.Println(errors.Is(err, ErrNotFound)) // Is walks the chain
	fmt.Println(errors.Unwrap(errors.Unwrap(err)) == ErrNotFound)

	_, err = os.Open("no-such-file")
	fmt.Println(errors.Is(err, fs.ErrNotExist))
}
```

```text
load profile: user 7: not found
false
true
true
true
```

`errors.Is` checks the whole chain. The standard library declares its own sentinels: `io.EOF`, `fs.ErrNotExist`, `context.Canceled`, `sql.ErrNoRows`.

## A custom error type

```go
package main

import (
	"errors"
	"fmt"
)

type ValidationError struct {
	Field string
}

func (e *ValidationError) Error() string { return "invalid " + e.Field }

func save(name string) error {
	if name == "" {
		return fmt.Errorf("save: %w", &ValidationError{Field: "name"})
	}
	return nil
}

func main() {
	err := save("")

	if ve, ok := errors.AsType[*ValidationError](err); ok { // Go 1.26+
		fmt.Println("AsType:", ve.Field)
	}

	var target *ValidationError
	if errors.As(err, &target) { // the older form
		fmt.Println("As:", target.Field)
	}
}
```

```text
AsType: name
As: name
```

`errors.AsType` needs no pre-declared variable and is checked by the compiler; `errors.As` panics when given an unsuitable target.

## A scenario: panic, `Join` and `%w` against `%v`

Errors are ordinary values but there is also panic for situations that cannot be handled and two ways of assembling errors. The program shows how to catch a panic and how `%w` differs from `%v`.

```go
package main

import (
	"errors"
	"fmt"
)

var ErrA = errors.New("a failed")

// safeDiv turns a runtime panic into an ordinary error.
func safeDiv(a, b int) (res int, err error) {
	defer func() {
		if r := recover(); r != nil {
			err = fmt.Errorf("recovered: %v", r)
		}
	}()
	return a / b, nil
}

func main() {
	fmt.Println(safeDiv(6, 3))
	fmt.Println(safeDiv(1, 0))

	joined := errors.Join(ErrA, errors.New("b failed"))
	fmt.Println(joined)
	fmt.Println(errors.Is(joined, ErrA))

	withW := fmt.Errorf("ctx: %w", ErrA)
	withV := fmt.Errorf("ctx: %v", ErrA) // text only, the chain is cut
	fmt.Println(errors.Is(withW, ErrA), errors.Is(withV, ErrA))
}
```

```text
2 <nil>
0 recovered: runtime error: integer divide by zero
a failed
b failed
true
true false
```

### Walkthrough

- Division by zero causes a run-time panic. `recover()` inside a deferred function catches it and writes an error to the named result `err`; `safeDiv(1, 0)` returns `0` and an error. `recover` works only inside `defer`.
- `errors.Join` combines several errors: the text is one line per error and `errors.Is` finds any of them.
- `%w` keeps the chain so `errors.Is(withW, ErrA)` is true; `%v` inserts only the text and `errors.Is(withV, ErrA)` is false.
- Panic is not a way to handle expected errors: it is kept for violated invariants (a programmer's mistake) and at a package boundary it is turned into an `error`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an expected failure (no file, invalid input) | returning an `error` | `panic` |
| add context and keep the cause | `fmt.Errorf("...: %w", err)` | `%v` (the chain is lost) |
| the caller needs to know the kind of error | a sentinel and `errors.Is` or a type and `errors.AsType` | comparing the message text |
| collect errors of several operations | `errors.Join` | returning only the first one |
| an invariant is violated and continuing is impossible | `panic` and `recover` at a boundary | ignoring |

Comparison with analogues: In [C#](../../../csharp/modules/08-exceptions/overview.en.md) and [Python](../../../python/modules/06-exceptions-and-context-managers/overview.en.md) errors are exceptions that unwind the stack themselves; in Go the path of an error is visible in the code (`if err != nil`) and skipping handling is harder but there is more code. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `errors.Is(fmt.Errorf("ctx: %v", ErrA), ErrA)` return?
2. What does `fmt.Println(errors.Join(ErrA, errors.New("b failed")))` print?
3. What does `safeDiv(1, 0)` from the scenario return if the `defer` with `recover` is removed?

<details>
<summary>Answers</summary>

1. `false`: `%v` inserts only the text of the error and the chain is broken; keeping the cause needs `%w` (checked in the scenario).
2. Two lines: `a failed` and `b failed`; `errors.Join` separates the texts with a newline.
3. Nothing: the program crashes with `panic: runtime error: integer divide by zero` because the panic is caught by no one.

</details>

## Summary

- An error is a value of type `error`; a function returns it as the last result and the caller checks `if err != nil`.
- Context is added with `fmt.Errorf` and `%w`; `%v` only formats text and breaks the chain.
- `errors.Is` looks for a value in the chain, `errors.AsType` (Go 1.26) and `errors.As` extract an error of the needed type.
- An error is handled or returned but not both; messages are written in lower case without a full stop.
- `panic` is for violated invariants; `recover` works only in `defer` and at a package boundary a panic is turned into an `error`.

**Next:** how to lay out code in packages and modules and manage dependencies — in [module 06](../06-packages-and-modules/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
