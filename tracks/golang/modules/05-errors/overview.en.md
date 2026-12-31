---
title: "05 · Errors"
lang: en
track: golang
kind: module
doc: overview
slug: 05-errors
part: 1
levels: [1, 2, 3, 4]
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 05 · Errors

🌐 [Русский](overview.ru.md) · **English**

> An error in Go is an ordinary value that is returned and checked. Context is added by wrapping with `%w`, causes are found with `errors.Is` and `errors.AsType`, and `panic` is kept for programming mistakes.

## In short

Every technique, including a crash from a panic in another goroutine, is shown by running on Go 1.27.

## Key ideas

- No exceptions: an error is a return value.
- `if err != nil` is an explicit control path.
- `%w` keeps the cause, `%v` hides it.
- Compare with `errors.Is`, not `==`.
- `recover` works only in a deferred function of the same goroutine.

## Minimal example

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

## When to use and when not

| Need | Means |
|---|---|
| Just report | `errors.New`, `fmt.Errorf` |
| The caller must recognize the case | a sentinel and `errors.Is` |
| Data about the error is needed | a custom type and `errors.AsType` |
| Several errors at once | `errors.Join` |
| A program invariant is broken | `panic` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | error values, checking, wrapping |
| [2. Advanced theory](advanced.en.md) | custom types, Is and AsType, panic and recover |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 05-errors level 5` |
| 6. Tests | not created yet — `/learn golang 05-errors level 6` |

## Related materials

- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [03 · Functions, structs and methods](../../modules/03-functions-structs-methods/overview.en.md)
- [C# exceptions](../../../csharp/modules/08-exceptions/overview.en.md)
- [Python exceptions](../../../python/modules/06-exceptions-and-context-managers/overview.en.md)
- [Testing in Go](../07-testing/overview.en.md)
- [Go I/O and encoding](../11-io-and-encoding/overview.en.md)
- [Go design and idioms](../19-design-and-idioms/overview.en.md)
- [Rust error handling](../../../rust/modules/05-error-handling/overview.en.md)
- [05 · Validation and errors (Go web)](../../../go-web/modules/05-validation-and-errors/overview.en.md)
