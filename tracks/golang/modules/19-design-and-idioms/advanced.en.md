---
title: "19 · Design and idioms: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 19 · Design and idioms: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Package APIs and common mistakes.

## A useful zero value

```go
package main

import (
	"fmt"
	"maps"
	"sync"
)

// Counter is usable as its zero value: the map is created on first use.
type Counter struct {
	mu     sync.Mutex
	counts map[string]int
}

func (c *Counter) Add(key string) {
	c.mu.Lock()
	defer c.mu.Unlock()
	if c.counts == nil {
		c.counts = map[string]int{}
	}
	c.counts[key]++
}

// Snapshot returns a copy so callers cannot touch the guarded map.
func (c *Counter) Snapshot() map[string]int {
	c.mu.Lock()
	defer c.mu.Unlock()
	return maps.Clone(c.counts)
}

func main() {
	var c Counter // no constructor
	c.Add("a")
	snap := c.Snapshot()
	snap["a"] = 100
	fmt.Println(c.Snapshot())
}
```

```text
map[a:1]
```

## Functional options

```go
package main

import (
	"fmt"
	"time"
)

type Server struct {
	addr    string
	timeout time.Duration
	retries int
}

type Option func(*Server) error

func WithTimeout(d time.Duration) Option {
	return func(s *Server) error {
		if d <= 0 {
			return fmt.Errorf("timeout must be positive, got %v", d)
		}
		s.timeout = d
		return nil
	}
}

func WithRetries(n int) Option {
	return func(s *Server) error { s.retries = n; return nil }
}

// New takes required values as parameters and the rest as options.
func New(addr string, opts ...Option) (*Server, error) {
	s := &Server{addr: addr, timeout: 30 * time.Second}
	for _, opt := range opts {
		if err := opt(s); err != nil {
			return nil, err
		}
	}
	return s, nil
}

func main() {
	s, err := New(":8000")
	fmt.Printf("%+v %v\n", *s, err)
	s, err = New(":8000", WithTimeout(time.Second), WithRetries(3))
	fmt.Printf("%+v %v\n", *s, err)
	_, err = New(":8000", WithTimeout(0))
	fmt.Println(err)
}
```

```text
{addr::8000 timeout:30000000000 retries:0} <nil>
{addr::8000 timeout:1000000000 retries:3} <nil>
timeout must be positive, got 0s
```

Options pay off when there are many optional settings and the set grows. For two or three a `Config` struct is simpler.

## The typed nil

```go
package main

import "fmt"

type ValidationError struct{ Field string }

func (e *ValidationError) Error() string { return "invalid " + e.Field }

func validate(name string) error {
	var err *ValidationError
	if name == "" {
		err = &ValidationError{"name"}
	}
	return err // a nil pointer inside a non-nil interface
}

func main() {
	err := validate("Ann")
	fmt.Println(err == nil)
}
```

```text
false
```

Declare the result as `error` and return a literal `nil`.

## Variable shadowing

```go
package main

import (
	"errors"
	"fmt"
)

func load() (string, error) { return "", errors.New("not found") }

func run(retry bool) (err error) {
	value := "default"
	if retry {
		value, err := load() // := declares new variables inside the block
		_, _ = value, err
	}
	fmt.Println("value:", value)
	return err
}

func main() {
	fmt.Println("error:", run(true))
}
```

```text
value: default
error: <nil>
```

The error and the value were lost: inside the block `:=` created new variables.

## defer in a loop

```go
package main

import "fmt"

type file struct{ name string }

func (f file) Close() { fmt.Println("close", f.name) }

func bad(names []string) {
	for _, n := range names {
		f := file{n}
		defer f.Close() // runs when the function returns, not the iteration
		fmt.Println("use", n)
	}
}

func good(names []string) {
	for _, n := range names {
		func() {
			f := file{n}
			defer f.Close()
			fmt.Println("use", n)
		}()
	}
}

func main() {
	bad([]string{"a", "b"})
	fmt.Println("---")
	good([]string{"a", "b"})
}
```

```text
use a
use b
close b
close a
---
use a
close a
use b
close b
```

## Related materials

- [Expert theory](expert.en.md)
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
