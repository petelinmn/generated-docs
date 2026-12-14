---
title: "18 · Reflect, unsafe и генерация кода: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 18 · Reflect, unsafe и генерация кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Рефлексия.

## Тип и вид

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

`Type` — конкретный тип (`main.Celsius`), `Kind` — его устройство (`float64`). Код на `reflect` обычно ветвится по `Kind`.

## Поля и теги структур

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

Так устроены `encoding/json` и многие библиотеки конфигурации и баз данных. `Value.Fields()` — итератор из Go 1.26; раньше писали цикл по `NumField()`.

## Изменение значений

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

## Вызовы и стоимость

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

Рефлексия заметно дороже прямого обращения. Если путь горячий, кэшируйте разбор типа или сгенерируйте код.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [08 · Дженерики и итераторы](../../modules/08-generics-and-iterators/overview.ru.md)
- [11 · Ввод-вывод и кодирование](../../modules/11-io-and-encoding/overview.ru.md)
- [Рефлексия и генераторы кода в C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [reflect](https://pkg.go.dev/reflect)
- [The Laws of Reflection](https://go.dev/blog/laws-of-reflection)
- [unsafe](https://pkg.go.dev/unsafe)
- [Generating code](https://go.dev/blog/generate)
- [Build constraints](https://pkg.go.dev/cmd/go#hdr-Build_constraints)
- [Command cgo](https://pkg.go.dev/cmd/cgo)
