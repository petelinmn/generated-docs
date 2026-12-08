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
updated: 2026-12-08
---

# 05 · Errors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Returning, checking and recognizing errors.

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
