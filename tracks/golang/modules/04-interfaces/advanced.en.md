---
title: "04 · Interfaces: advanced"
lang: en
track: golang
kind: module
doc: advanced
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 04 · Interfaces: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Traps and design.

## nil inside an interface

An interface value is a pair (dynamic type, value). It equals `nil` only when both parts are empty.

```go
package main

import "fmt"

type MyError struct{}

func (*MyError) Error() string { return "my error" }

func broken() error {
	var e *MyError // nil pointer
	return e       // a NON-nil interface holding a nil pointer
}

func fixed() error { return nil }

func main() {
	err := broken()
	fmt.Println(err == nil, fixed() == nil)
	fmt.Printf("type=%T value=%v\n", err, err.(*MyError) == nil)
}
```

```text
false true
type=*main.MyError value=true
```

So from a function returning `error` return a literal `nil`, not a variable of a concrete error type.

## Receivers and method sets

```go
package main

type Saver interface{ Save() }

type Doc struct{}

func (d *Doc) Save() {}

func main() {
	var s Saver = Doc{}
	s.Save()
}
```

```text
.\main.go:10:16: cannot use Doc{} (value of struct type Doc) as Saver value in variable declaration: Doc does not implement Saver (method Save has pointer receiver)
```

The method has receiver `*Doc`, so `*Doc` satisfies the interface, not `Doc`.

## Composing interfaces

```go
package main

import (
	"fmt"
	"strings"
)

type Reader interface{ Read() string }
type Writer interface{ Write(string) }

type ReadWriter interface {
	Reader
	Writer
}

type buffer struct{ data []string }

func (b *buffer) Read() string   { return strings.Join(b.data, ",") }
func (b *buffer) Write(s string) { b.data = append(b.data, s) }

// Compile-time check that *buffer satisfies the interface.
var _ ReadWriter = (*buffer)(nil)

func main() {
	var rw ReadWriter = &buffer{}
	rw.Write("a")
	rw.Write("b")
	var r Reader = rw // a wider interface converts to a narrower one
	fmt.Println(r.Read())
	if w, ok := r.(Writer); ok { // and an assertion can widen it again
		w.Write("c")
	}
	fmt.Println(r.Read())
}
```

```text
a,b
a,b,c
```

## Consumer-side interfaces

```go
package main

import (
	"errors"
	"fmt"
)

type User struct{ Name string }

// Declared by the consumer, with only what it needs.
type userFinder interface {
	Find(id int) (User, error)
}

type Greeter struct{ users userFinder }

func (g Greeter) Greet(id int) (string, error) {
	u, err := g.users.Find(id)
	if err != nil {
		return "", fmt.Errorf("greet: %w", err)
	}
	return "hello, " + u.Name, nil
}

// A test double is a few lines.
type fakeUsers map[int]User

func (f fakeUsers) Find(id int) (User, error) {
	if u, ok := f[id]; ok {
		return u, nil
	}
	return User{}, errors.New("no such user")
}

func main() {
	g := Greeter{users: fakeUsers{1: {"Ann"}}}
	fmt.Println(g.Greet(1))
	fmt.Println(g.Greet(2))
}
```

```text
hello, Ann <nil>
 greet: no such user
```

The implementing package returns a concrete type and need not know which interfaces it will be used through.

## Related materials

- [Expert theory](expert.en.md)
- [03 · Functions, structs and methods](../../modules/03-functions-structs-methods/overview.en.md)
- [C# interfaces](../../../csharp/modules/05-interfaces-structs-records/overview.en.md)
- [Python OOP](../../../python/modules/05-oop/overview.en.md)
- [SOLID](../../../software-design/modules/01-solid/overview.en.md)

## Sources

- [Interface types](https://go.dev/ref/spec#Interface_types)
- [Effective Go: interfaces](https://go.dev/doc/effective_go#interfaces)
- [Why is my nil error value not equal to nil](https://go.dev/doc/faq#nil_error)
- [Type assertions](https://go.dev/ref/spec#Type_assertions)
- [Go code review comments: interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
