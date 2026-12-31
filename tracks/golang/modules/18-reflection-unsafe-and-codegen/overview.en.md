---
title: "18 · Reflection, unsafe and code generation"
lang: en
track: golang
kind: module
doc: overview
slug: 18-reflection-unsafe-and-codegen
part: 3
levels: [1, 2, 3, 4]
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 18 · Reflection, unsafe and code generation

🌐 [Русский](overview.ru.md) · **English**

> Three ways past the ordinary type system: `reflect` inspects values at run time, code generation does it ahead of time, and `unsafe` switches the checks off.

## In short

`reflect`, `go generate`, `unsafe` and build tags were checked by running Go 1.27. cgo examples were not executed: the machine has no C compiler.

## Key ideas

- Interfaces and generics first, `reflect` later.
- `reflect` can only modify what was reached through a pointer.
- `reflect` mistakes are run-time panics.
- Generated code is committed to the repository.
- `unsafe` breaks the language's guarantees.

## Minimal example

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

## When to use and when not

| Task | Means |
|---|---|
| One algorithm for several types | generics |
| Different behaviour | interfaces |
| A library for arbitrary structs | `reflect` |
| Speed and compile-time checks | code generation |
| Low-level memory integration | `unsafe`, with tests |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | reflect and struct tags, go generate |
| [2. Advanced theory](advanced.en.md) | unsafe, build tags, cgo |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 18-reflection-unsafe-and-codegen level 5` |
| 6. Tests | not created yet — `/learn golang 18-reflection-unsafe-and-codegen level 6` |

## Related materials

- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [08 · Generics and iterators](../../modules/08-generics-and-iterators/overview.en.md)
- [11 · I/O and encoding](../../modules/11-io-and-encoding/overview.en.md)
- [Reflection and source generators in C#](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- [Rust macros](../../../rust/modules/17-macros/overview.en.md)
- [Rust unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [05 · sqlc (Go databases)](../../../go-databases/modules/05-sqlc/overview.en.md)
