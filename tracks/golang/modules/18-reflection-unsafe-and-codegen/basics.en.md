---
title: "18 · Reflection, unsafe and code generation: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 18 · Reflection, unsafe and code generation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Before this module code knew types at compile time. [Interfaces from module 04](../04-interfaces/basics.en.md) and [generics from module 08](../08-generics-and-iterators/basics.en.md) give flexibility but sometimes a value whose type is unknown in advance must be parsed: this is how `encoding/json` ([module 11](../11-io-and-encoding/basics.en.md)) and settings loaders work. The module shows reflection (`reflect`) and the size of data in memory. By the end of the module the reader can:

- find out the type and kind of a value (`Type`, `Kind`);
- iterate struct fields and read tags;
- change values through reflection and understand when it panics;
- estimate the cost of reflection and the size of structs with `unsafe.Sizeof`.

## The model: reading a document by its cover

**Reflection** is the ability of a program to find out at run time about a value what is normally known to the compiler: a type, fields, tags, methods. An analogy: a librarian who does not know the book in advance but reads the cover and the contents and decides what to do. A pair of concepts: `reflect.Type` is the concrete type (`main.Celsius`) and `Kind` is what it is made of (`float64`, `struct`, `ptr`). `reflect.Value` is a value that can be read and changed. A **struct tag** is a string in backticks (`env:"PORT"`) that foreign code reads. The three laws of reflection from the Go documentation: from an interface one gets a reflection object, from an object one gets an interface back and a value can be changed only if it is **addressable** (obtained through a pointer).

```mermaid
flowchart LR
  I["interface value (any)"] -->|"reflect.TypeOf / ValueOf"| R["reflect.Type + reflect.Value"]
  R -->|"Kind, Fields, Tag"| X["inspect"]
  R -->|"Elem().Field(i).SetInt"| M["modify (only addressable)"]
  R -->|"Interface()"| I
```

## Type and kind

```go
package main

import (
	"fmt"
	"reflect"
)

type Celsius float64

type User struct {
	Name string
	Age  int
}

func main() {
	for _, v := range []any{42, Celsius(21.5), User{"Ann", 30}, &User{}, []int{1}, nil} {
		t := reflect.TypeOf(v)
		if t == nil {
			fmt.Println("nil has no type")
			continue
		}
		fmt.Printf("%-12v kind=%v\n", t, t.Kind())
	}
}
```

```text
int          kind=int
main.Celsius kind=float64
main.User    kind=struct
*main.User   kind=ptr
[]int        kind=slice
nil has no type
```

`Type` is the concrete type (`main.Celsius`), `Kind` is what it is made of (`float64`). Reflective code usually switches on `Kind`.

## Fields and struct tags

```go
package main

import (
	"fmt"
	"reflect"
	"strconv"
)

type Config struct {
	Host string `env:"HOST" default:"localhost"`
	Port int    `env:"PORT" default:"8000"`
	note string
}

// fill sets exported fields from the environment lookup or their default tag.
func fill(target any, lookup func(string) (string, bool)) error {
	v := reflect.ValueOf(target)
	if v.Kind() != reflect.Pointer || v.Elem().Kind() != reflect.Struct {
		return fmt.Errorf("want a pointer to a struct, got %T", target)
	}
	v = v.Elem()
	for field, value := range v.Fields() {
		name, ok := field.Tag.Lookup("env")
		if !ok {
			continue
		}
		raw, found := lookup(name)
		if !found {
			raw = field.Tag.Get("default")
		}
		switch value.Kind() {
		case reflect.String:
			value.SetString(raw)
		case reflect.Int:
			n, err := strconv.Atoi(raw)
			if err != nil {
				return fmt.Errorf("%s: %w", name, err)
			}
			value.SetInt(int64(n))
		default:
			return fmt.Errorf("%s: unsupported kind %v", name, value.Kind())
		}
	}
	return nil
}

func main() {
	env := map[string]string{"PORT": "9000"}
	lookup := func(k string) (string, bool) { v, ok := env[k]; return v, ok }

	var cfg Config
	fmt.Println(fill(&cfg, lookup))
	fmt.Printf("%+v\n", cfg)
	fmt.Println(fill(cfg, lookup))
}
```

```text
<nil>
{Host:localhost Port:9000 note:}
want a pointer to a struct, got main.Config
```

This is how `encoding/json` and many configuration and database libraries work. `Value.Fields()` is an iterator from Go 1.26; earlier code loops over `NumField()`.

## Setting values

```go
package main

import (
	"fmt"
	"reflect"
)

type T struct {
	Public  int
	private int
}

func try(name string, f func()) {
	defer func() {
		if r := recover(); r != nil {
			fmt.Println(name, "panic:", r)
		}
	}()
	f()
	fmt.Println(name, "ok")
}

func main() {
	var t T
	try("copy", func() { reflect.ValueOf(t).Field(0).SetInt(1) })
	try("pointer", func() { reflect.ValueOf(&t).Elem().Field(0).SetInt(1) })
	try("private", func() { reflect.ValueOf(&t).Elem().Field(1).SetInt(1) })
	fmt.Println(t.Public, reflect.ValueOf(t).Field(0).CanSet())
}
```

```text
copy panic: reflect: reflect.Value.SetInt using unaddressable value
pointer ok
private panic: reflect: reflect.Value.SetInt using value obtained using unexported field
1 false
```

## Calls and cost

```go
package main

import (
	"fmt"
	"reflect"
	"slices"
)

type Greeter struct{}

func (Greeter) Hello(name string) string { return "hello, " + name }

func main() {
	method := reflect.ValueOf(Greeter{}).MethodByName("Hello")
	out := method.Call([]reflect.Value{reflect.ValueOf("Ann")})

	text, ok := reflect.TypeAssert[string](out[0]) // no boxing through Interface()
	fmt.Println(text, ok)
	fmt.Println(reflect.DeepEqual([]int{}, []int(nil)), slices.Equal([]int{}, []int(nil)))
}
```

```text
hello, Ann true
false true
```

`cost_test.go`:

```go
package cost

import (
	"reflect"
	"testing"
)

type User struct{ Name string }

var sink string

func BenchmarkDirect(b *testing.B) {
	u := User{"Ann"}
	for b.Loop() {
		sink = u.Name
	}
}

func BenchmarkReflect(b *testing.B) {
	u := User{"Ann"}
	for b.Loop() {
		sink = reflect.ValueOf(u).FieldByName("Name").String()
	}
}
```

```console
$ go test -bench=. -benchmem
goos: windows
goarch: amd64
BenchmarkDirect-12         1000000000             0.6211 ns/op           0 B/op           0 allocs/op
BenchmarkReflect-12        26503932            43.15 ns/op           0 B/op           0 allocs/op
```

Reflection is far more expensive than direct access. On a hot path cache the type analysis or generate code.

## A scenario: struct sizes and the `unsafe` package

Reflection works with types at run time safely. The `unsafe` package bypasses type checks and is needed rarely: for sizes, alignment and work with memory without copying. The program shows how the order of fields changes the size of a struct.

```go
package main

import (
	"fmt"
	"unsafe"
)

type Padded struct {
	A bool  // 1 byte + 7 bytes padding
	B int64 // 8 bytes, must be 8-aligned
	C bool  // 1 byte + 7 bytes padding
}

type Packed struct {
	B int64
	A bool
	C bool // 6 bytes of padding at the end
}

func main() {
	fmt.Println("Padded:", unsafe.Sizeof(Padded{}), "Packed:", unsafe.Sizeof(Packed{}))
	fmt.Println("offset of B in Padded:", unsafe.Offsetof(Padded{}.B), "align:", unsafe.Alignof(int64(0)))

	// A read-only view of a string's bytes without copying.
	s := "hello"
	b := unsafe.Slice(unsafe.StringData(s), len(s))
	fmt.Println(b[1], string(b))
	// b[0] = 'J' would crash: string data is read-only memory
}
```

```text
Padded: 24 Packed: 16
offset of B in Padded: 8 align: 8
101 hello
```

### Walkthrough

- A processor reads an `int64` faster when its address is a multiple of 8 so the compiler inserts **padding**. In `Padded` two `bool` fields are separated by an `int64` and the struct takes 24 bytes; in `Packed` the same fields in another order take 16. The number of fields is the same but the order saves a third of the memory which matters with millions of instances.
- `Offsetof` shows the offset of a field (8) and `Alignof` the alignment of a type (8).
- `unsafe.Slice(unsafe.StringData(s), len(s))` gives a slice over the bytes of a string without copying. Such bytes must not be changed: strings live in read-only memory and a write crashes the program.
- `unsafe` is not covered by compatibility guarantees; it is used only after measurements showed a gain.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| universal serialization, parsing tags, filling structs | reflection | hand-written code for every type |
| the same logic for different types known at compile time | generics ([module 08](../08-generics-and-iterators/basics.en.md)) | reflection (slower, errors at run time) |
| a hot path | a cache of type analysis or code generation (`go generate`) | reflection on every call |
| comparing values in tests | `reflect.DeepEqual`, but remember `nil` and an empty slice | `==` for slices |
| shrink a struct in memory | field order, `unsafe.Sizeof` to check | `unsafe` for type conversion |

Comparison with analogues: Go reflection is simpler and poorer than in [C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md): there are no attributes with object values, only string tags, and new types cannot be created. Instead of C# source generators Go practice is to generate code with `go generate`. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `reflect.TypeOf(Celsius(21.5)).Kind()` return for `type Celsius float64`?
2. Why does `reflect.ValueOf(t).Field(0).SetInt(1)` panic while `reflect.ValueOf(&t).Elem().Field(0).SetInt(1)` works?
3. Are an empty slice `[]int{}` and a `nil` slice equal by `reflect.DeepEqual`?

<details>
<summary>Answers</summary>

1. `float64`: `Kind` describes the basic structure and `Type` stays `main.Celsius`.
2. In the first case a copy was passed to `ValueOf`: the field is unaddressable and the panic is `using unaddressable value`; in the second there is a pointer to the original value and `Elem()` gives an addressable field (in the section on setting values).
3. No: `false` (while `slices.Equal` gives `true`): `DeepEqual` distinguishes `nil` from an empty slice.

</details>

## Summary

- `reflect.TypeOf` and `ValueOf` turn a value into reflection objects; `Kind` is the basic structure of a type and is what is usually switched on.
- Field tags are read with `field.Tag.Get` and `Lookup`; this is how JSON, settings and database libraries work.
- A value can be changed only through an addressable `Value` (via a pointer) and only exported fields; otherwise a panic.
- Reflection is two orders of magnitude more expensive than direct access (43 ns against 0.6 ns): on a hot path types are analysed once or code is generated.
- `unsafe.Sizeof` shows size; field order affects padding (24 against 16 bytes); `unsafe` is used only after measurements.

**Next:** how to build programs that are pleasant to use and maintain — idioms and design — in [module 19](../19-design-and-idioms/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [08 · Generics and iterators](../../modules/08-generics-and-iterators/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [Reflection and source generators in C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [reflect](https://pkg.go.dev/reflect)
- [The Laws of Reflection](https://go.dev/blog/laws-of-reflection)
- [unsafe](https://pkg.go.dev/unsafe)
- [Generating code](https://go.dev/blog/generate)
- [Build constraints](https://pkg.go.dev/cmd/go#hdr-Build_constraints)
- [Command cgo](https://pkg.go.dev/cmd/cgo)
