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
updated: 2026-12-24
---

# 18 · Reflect, unsafe и генерация кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

До этого модуля код знал типы на этапе компиляции. [Интерфейсы из модуля 04](../04-interfaces/basics.ru.md) и [обобщения из модуля 08](../08-generics-and-iterators/basics.ru.md) дают гибкость, но иногда нужно разобрать значение, тип которого неизвестен заранее: так работают `encoding/json` ([модуль 11](../11-io-and-encoding/basics.ru.md)) и загрузчики настроек. Модуль показывает рефлексию (`reflect`) и размер данных в памяти. К концу модуля читатель умеет:

- узнавать тип и вид значения (`Type`, `Kind`);
- перебирать поля структуры и читать теги;
- менять значения через рефлексию и понимать, когда это паникует;
- оценивать цену рефлексии и размер структур с `unsafe.Sizeof`.

## Модель: чтение документа с обложки

**Рефлексия (reflection)** — способность программы во время выполнения узнать о значении то, что обычно известно компилятору: тип, поля, теги, методы. Аналогия: библиотекарь, который не знает книгу заранее, но читает обложку и оглавление и по ним решает, что делать. Пара понятий: `reflect.Type` — конкретный тип (`main.Celsius`), `Kind` — из чего он состоит (`float64`, `struct`, `ptr`). `reflect.Value` — значение с возможностью читать и менять. **Тег поля (struct tag)** — строка в обратных кавычках (`env:"PORT"`), которую читает чужой код. Три закона рефлексии из документации Go: из интерфейса получают объект рефлексии, из объекта — обратно интерфейс, а менять значение можно только если оно **адресуемо** (получено по указателю).

```mermaid
flowchart LR
  I["interface value (any)"] -->|"reflect.TypeOf / ValueOf"| R["reflect.Type + reflect.Value"]
  R -->|"Kind, Fields, Tag"| X["inspect"]
  R -->|"Elem().Field(i).SetInt"| M["modify (only addressable)"]
  R -->|"Interface()"| I
```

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

## Сценарий: размеры структур и пакет `unsafe`

Рефлексия работает с типами во время выполнения безопасно. Пакет `unsafe` обходит проверки типов и нужен редко: для размеров, выравнивания и работы с памятью без копирования. Программа показывает, как порядок полей меняет размер структуры.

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

### Разбор

- Процессор читает `int64` быстрее, когда его адрес кратен 8, поэтому компилятор вставляет **заполнение (padding)**. В `Padded` два `bool` разделены `int64`, и структура занимает 24 байта; в `Packed` те же поля в другом порядке занимают 16. Полей-значений поровну, но порядок экономит треть памяти, что важно при миллионах экземпляров.
- `Offsetof` показывает смещение поля (8), `Alignof` — выравнивание типа (8).
- `unsafe.Slice(unsafe.StringData(s), len(s))` даёт срез над байтами строки без копирования. Менять такие байты нельзя: строки лежат в памяти только для чтения, запись приведёт к аварийному завершению.
- `unsafe` не охвачен гарантиями совместимости; его используют только после измерений, которые показали выигрыш.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| универсальная сериализация, разбор тегов, заполнение структур | рефлексия | ручной код для каждого типа |
| одинаковая логика для разных типов, известных на этапе компиляции | обобщения ([модуль 08](../08-generics-and-iterators/basics.ru.md)) | рефлексия (медленнее, ошибки на этапе выполнения) |
| горячий путь | кеш разбора типа или кодогенерация (`go generate`) | рефлексия на каждый вызов |
| сравнение значений в тестах | `reflect.DeepEqual`, но помнить о `nil` и пустом срезе | `==` для срезов |
| ужать структуру в памяти | порядок полей, `unsafe.Sizeof` для проверки | `unsafe` для приведения типов |

Сравнение с аналогами: Рефлексия Go проще и беднее, чем в [C#](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md): нет атрибутов со значениями-объектами, только строки-теги, и нельзя создавать новые типы. Вместо исходных генераторов C# в Go принято генерировать код командой `go generate`. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `reflect.TypeOf(Celsius(21.5)).Kind()` для `type Celsius float64`?
2. Почему `reflect.ValueOf(t).Field(0).SetInt(1)` паникует, а `reflect.ValueOf(&t).Elem().Field(0).SetInt(1)` работает?
3. Равны ли по `reflect.DeepEqual` пустой срез `[]int{}` и `nil`-срез?

<details>
<summary>Ответы</summary>

1. `float64`: `Kind` описывает базовое устройство, а `Type` остаётся `main.Celsius`.
2. В первом случае в `ValueOf` передана копия: поле неадресуемо, паника `using unaddressable value`; во втором есть указатель на исходное значение, и `Elem()` даёт адресуемое поле (в разделе про установку значений).
3. Нет: `false` (а `slices.Equal` даёт `true`): `DeepEqual` различает `nil` и пустой срез.

</details>

## Итоги

- `reflect.TypeOf` и `ValueOf` превращают значение в объекты рефлексии; `Kind` — базовое устройство типа, по нему обычно переключаются.
- Теги полей читают `field.Tag.Get` и `Lookup`; так работают JSON, настройки и работа с базами данных.
- Менять значение можно только через адресуемый `Value` (по указателю) и только экспортируемые поля; иначе паника.
- Рефлексия на два порядка дороже прямого доступа (43 нс против 0,6 нс): на горячем пути типы разбирают один раз или генерируют код.
- `unsafe.Sizeof` показывает размер; порядок полей влияет на заполнение (24 против 16 байт); `unsafe` применяют только после измерений.

**Дальше:** как строить программы, которыми приятно пользоваться и сопровождать, — идиомы и проектирование — в [модуле 19](../19-design-and-idioms/basics.ru.md).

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
