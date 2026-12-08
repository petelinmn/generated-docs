---
title: "05 · Errors: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 05 · Errors: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Several errors, panic and common mistakes.

## Joining errors

```go
package main

import (
	"errors"
	"fmt"
	"strings"
)

var (
	ErrName  = errors.New("name is required")
	ErrEmail = errors.New("email is invalid")
)

func validate(name, email string) error {
	var errs []error
	if name == "" {
		errs = append(errs, ErrName)
	}
	if !strings.Contains(email, "@") {
		errs = append(errs, ErrEmail)
	}
	return errors.Join(errs...) // nil when there are none
}

func main() {
	err := validate("", "x")
	fmt.Println(err)
	fmt.Println(errors.Is(err, ErrName), errors.Is(err, ErrEmail))
	fmt.Println(validate("a", "a@b") == nil)
}
```

```text
name is required
email is invalid
true true
true
```

`fmt.Errorf` with several `%w` verbs does the same.

## panic and recover

```go
package main

import "fmt"

func safe(f func()) (err error) {
	defer func() {
		if r := recover(); r != nil {
			err = fmt.Errorf("recovered: %v", r)
		}
	}()
	f()
	return nil
}

func main() {
	fmt.Println(safe(func() {
		var items []int
		_ = items[3]
	}))
	fmt.Println(safe(func() {
		var m map[string]int
		m["a"] = 1
	}))
	fmt.Println(safe(func() {}))
}
```

```text
recovered: runtime error: index out of range [3] with length 0
recovered: assignment to entry in nil map
<nil>
```

An unhandled panic ends the program with code 2 and a stack trace (`go run` reports `exit status 2`):

```go
package main

import "fmt"

func main() {
	defer fmt.Println("deferred calls still run")
	panic("configuration is missing")
}
```

```text
deferred calls still run
panic: configuration is missing
exit status 2
```

A panic suits a programmer error or an impossible start-up. Libraries should not let a panic escape their API.

## recover does not cross goroutines

```go
package main

import (
	"fmt"
	"time"
)

func main() {
	defer func() { fmt.Println("recovered:", recover()) }()

	done := make(chan struct{})
	go func() {
		defer close(done)
		panic("in another goroutine")
	}()
	<-done
	time.Sleep(time.Second)
}
```

```text
panic: in another goroutine
exit status 2
```

The `recover` in `main` did not catch another goroutine's panic, and the process ended. Every goroutine you start is responsible for its own panics.

## Not losing errors

```go
package main

import (
	"errors"
	"fmt"
	"io"
)

type failing struct{}

func (failing) Close() error { return errors.New("flush failed") }

func write(c io.Closer) (err error) {
	defer func() {
		err = errors.Join(err, c.Close()) // do not lose the Close error
	}()
	return nil
}

func main() {
	fmt.Println(write(failing{}))
}
```

```text
flush failed
```

Ignoring the `Close` error when writing is dangerous: data may not have been flushed. When reading it usually does not matter.

## Related materials

- [Expert theory](expert.en.md)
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
