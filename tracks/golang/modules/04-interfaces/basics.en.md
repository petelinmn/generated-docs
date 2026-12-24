---
title: "04 · Interfaces: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 04 · Interfaces: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In [module 03](../03-functions-structs-methods/basics.en.md) methods were bound to concrete types. But functions such as `total(shapes ...)` or `Fprintf(w, ...)` must work with any type that can do the needed action. The module shows Go interfaces — a way to describe behavior without binding to a type. By the end of the module the reader can:

- declare an interface and use it in function parameters;
- explain that a type implements an interface implicitly;
- recognize the standard interfaces `error`, `fmt.Stringer`, `io.Reader`, `io.Writer`;
- determine the type of a value with `switch x := v.(type)` and avoid the trap of `nil` inside an interface.

## The model: a socket and a plug

An **interface** is a set of methods a type must have. An analogy: a standard socket: it does not matter whose appliance is plugged in as long as the plug fits. In Go nobody writes "type X implements interface Y": if a type has all the methods of an interface it implements it (**implicit implementation**, structural typing). That is why an interface is usually declared by whoever uses it and is small (one or two methods). An interface value holds a pair: a **dynamic type** and a value.

```mermaid
flowchart LR
  I["Shape interface: Area()"] --- R["Rect: Area()"]
  I --- C["Circle: Area()"]
  F["func total(shapes ...Shape)"] --> I
  R -.->|"no 'implements' declaration"| I
```

## Implicit satisfaction

```go
package main

import (
	"fmt"
	"math"
)

type Shape interface {
	Area() float64
}

type Rect struct{ W, H float64 }
type Circle struct{ R float64 }

func (r Rect) Area() float64   { return r.W * r.H }
func (c Circle) Area() float64 { return math.Pi * c.R * c.R }

// Nothing declares "Rect implements Shape": having the method is enough.
func total(shapes ...Shape) (sum float64) {
	for _, s := range shapes {
		sum += s.Area()
	}
	return
}

func main() {
	fmt.Printf("%.2f\n", total(Rect{2, 3}, Circle{1}))
}
```

```text
9.14
```

## Standard interfaces

| Interface | Method | Used by |
|---|---|---|
| `error` | `Error() string` | error handling |
| `fmt.Stringer` | `String() string` | printing |
| `io.Reader` | `Read([]byte) (int, error)` | anything that reads |
| `io.Writer` | `Write([]byte) (int, error)` | anything that writes |

```go
package main

import (
	"bytes"
	"fmt"
	"io"
	"os"
)

type Temperature float64

// fmt uses this method automatically.
func (t Temperature) String() string { return fmt.Sprintf("%.1f°C", float64(t)) }

type upper struct{ w io.Writer }

// upper is an io.Writer that decorates another one.
func (u upper) Write(p []byte) (int, error) {
	if _, err := u.w.Write(bytes.ToUpper(p)); err != nil {
		return 0, err
	}
	return len(p), nil
}

func main() {
	fmt.Println(Temperature(21.456))
	fmt.Fprintf(upper{os.Stdout}, "copied from %s\n", "a reader")
}
```

```text
21.5°C
COPIED FROM A READER
```

## Inspecting the type

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
	"time"
)

func describe(v any) string {
	switch x := v.(type) {
	case nil:
		return "nil"
	case int:
		return fmt.Sprintf("int %d", x*2)
	case string:
		return "string of length " + strconv.Itoa(len(x))
	case fmt.Stringer:
		return "stringer " + x.String()
	case error:
		return "error " + x.Error()
	default:
		return fmt.Sprintf("other %T", x)
	}
}

func main() {
	for _, v := range []any{nil, 21, "go", 3 * time.Second, errors.New("boom"), 2.5} {
		fmt.Println(describe(v))
	}

	var v any = "text"
	n, ok := v.(int) // checked assertion
	fmt.Println(n, ok)
}
```

```text
nil
int 42
string of length 2
stringer 3s
error boom
other float64
0 false
```

A type assertion without `ok` — `v.(int)` — panics on mismatch. Branch order in a type switch matters: the first match wins.

## A scenario: two interface traps

An interface value is a pair (a dynamic type, a value). Two traps follow: "nil inside an interface" and the method set of a pointer.

```go
package main

import "fmt"

type MyErr struct{}

func (*MyErr) Error() string { return "my error" }

// find returns a typed nil pointer wrapped into the error interface.
func find(fail bool) error {
	var e *MyErr
	if fail {
		e = &MyErr{}
	}
	return e
}

type Saver interface{ Save() string }

type Doc struct{}

func (d *Doc) Save() string { return "saved" }

func main() {
	err := find(false)
	fmt.Println(err == nil, err != nil)
	fmt.Printf("%T %v\n", err, err == (*MyErr)(nil))

	var s Saver = &Doc{} // a pointer has the method Save
	fmt.Println(s.Save())
}
```

```text
false true
*main.MyErr true
saved
```

If a value is assigned instead of a pointer, the program does not compile (`var s Saver = Doc{}`):

```text
# learn
.\main.go:9:16: cannot use Doc{} (value of struct type Doc) as Saver value in variable declaration: Doc does not implement Saver (method Save has pointer receiver)
```

### Walkthrough

- `find(false)` returned an `error` that holds a nil pointer of type `*MyErr`. An interface equals `nil` only when both the type and the value are empty so `err == nil` is false though the pointer inside is `nil`. `%T` shows `*main.MyErr`.
- That is why functions returning an error return the literal `nil` and not a variable of a concrete type.
- A method with a pointer receiver belongs to the method set of `*Doc` but not of `Doc`: the value `Doc{}` does not implement `Saver` and the compiler reports `method Save has pointer receiver`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a function must work with different types with one behavior | a small interface in a parameter | a concrete type |
| substitute a dependency in a test | an interface on the consumer side | a direct dependency on the implementation |
| accept and hand over any data as a stream | `io.Reader` / `io.Writer` | the whole `[]byte` in memory |
| a single implementation, no extension planned | a concrete type | an interface "just in case" |
| a value of any type (for example in `fmt.Println`) | `any` with a type check | `any` everywhere instead of types |

Comparison with analogues: In [C#](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) a type declares the interfaces it implements explicitly; in Go it does not and an interface can be introduced after the type appeared. The duck typing of [Python](../../../python/modules/05-oop/overview.en.md) is checked at run time while in Go it is checked by the compiler. The principle "depend on abstractions" is in [SOLID](../../../software-design/modules/01-solid/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Does `Doc{}` implement the interface `Saver` with the method `func (d *Doc) Save() string`? And `&Doc{}`?
2. What does `var v any = "text"; n, ok := v.(int); fmt.Println(n, ok)` print?
3. What happens with `n := v.(int)` for the same variable?

<details>
<summary>Answers</summary>

1. `Doc{}` — no (a method with a pointer receiver belongs to the method set of `*Doc` only), `&Doc{}` — yes; the compiler reports `method Save has pointer receiver`.
2. `0 false`: a checked type assertion does not panic and returns the zero value and `false`.
3. A panic `interface conversion: interface {} is string, not int`: an assertion without `ok` fails on a type mismatch.

</details>

## Summary

- An interface is a set of methods; a type implements it implicitly and the link does not have to be declared.
- An interface is usually declared by the consumer and kept small; the standard ones are `error`, `fmt.Stringer`, `io.Reader`, `io.Writer`.
- `switch x := v.(type)` determines the dynamic type; the first matching branch wins so the order of branches matters.
- An assertion `v.(T)` without `ok` panics on a mismatch; with `ok` it returns the zero value and `false`.
- An interface equals `nil` only if both the type and the value are empty: a nil pointer inside an interface gives `!= nil`.

**Next:** how to return and inspect errors — `error` values, wrapping and `errors.Is` — in [module 05](../05-errors/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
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
