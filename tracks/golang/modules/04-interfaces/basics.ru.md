---
title: "04 · Интерфейсы: базовая теория"
lang: ru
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

# 04 · Интерфейсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 03](../03-functions-structs-methods/basics.ru.md) методы привязаны к конкретным типам. Но функции `total(shapes ...)` или `Fprintf(w, ...)` должны работать с любым типом, который умеет нужное действие. Модуль показывает интерфейсы Go — способ описать поведение без привязки к типу. К концу модуля читатель умеет:

- объявлять интерфейс и использовать его в параметрах функций;
- объяснять, что тип реализует интерфейс неявно;
- узнавать стандартные интерфейсы `error`, `fmt.Stringer`, `io.Reader`, `io.Writer`;
- определять тип значения через `switch x := v.(type)` и избегать ловушки с `nil` внутри интерфейса.

## Модель: розетка и вилка

**Интерфейс (interface)** — набор методов, которые должен иметь тип. Аналогия: розетка стандарта: ей всё равно, чей прибор вставлен, важно, чтобы вилка подходила. В Go нигде не пишут «тип X реализует интерфейс Y»: если у типа есть все методы интерфейса, он его реализует (**неявная реализация**, structural typing). Поэтому интерфейс обычно объявляет тот, кто его использует, и он маленький (один–два метода). Значение интерфейса хранит пару: **динамический тип** и значение.

```mermaid
flowchart LR
  I["Shape interface: Area()"] --- R["Rect: Area()"]
  I --- C["Circle: Area()"]
  F["func total(shapes ...Shape)"] --> I
  R -.->|"no 'implements' declaration"| I
```

## Неявная реализация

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

## Стандартные интерфейсы

| Интерфейс | Метод | Кто использует |
|---|---|---|
| `error` | `Error() string` | обработка ошибок |
| `fmt.Stringer` | `String() string` | печать |
| `io.Reader` | `Read([]byte) (int, error)` | всё, что читает |
| `io.Writer` | `Write([]byte) (int, error)` | всё, что пишет |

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

## Проверка типа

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

Утверждение типа без `ok` — `v.(int)` — паникует при несовпадении. Порядок веток type switch важен: берётся первая подходящая.

## Сценарий: два подвоха интерфейсов

Интерфейсное значение состоит из пары (динамический тип, значение). Из этого вытекают два подвоха: «nil внутри интерфейса» и набор методов указателя.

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

Если присвоить значение вместо указателя, программа не скомпилируется (`var s Saver = Doc{}`):

```text
# learn
.\main.go:9:16: cannot use Doc{} (value of struct type Doc) as Saver value in variable declaration: Doc does not implement Saver (method Save has pointer receiver)
```

### Разбор

- `find(false)` вернул `error`, внутри которого лежит нулевой указатель типа `*MyErr`. Интерфейс равен `nil` только когда пусты и тип, и значение, поэтому `err == nil` ложно, хотя указатель внутри `nil`. Сообщение `%T` показывает `*main.MyErr`.
- Из-за этого функции, возвращающие ошибку, возвращают литеральный `nil`, а не переменную конкретного типа.
- Метод с получателем-указателем входит в набор методов типа `*Doc`, но не `Doc`: значение `Doc{}` интерфейс `Saver` не реализует, и компилятор сообщает `method Save has pointer receiver`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| функция должна работать с разными типами с одним поведением | маленький интерфейс в параметре | конкретный тип |
| подменить зависимость в тесте | интерфейс на стороне потребителя | прямая зависимость от реализации |
| принять и отдать любые данные потоком | `io.Reader` / `io.Writer` | `[]byte` целиком в памяти |
| единственная реализация, расширять не планируется | конкретный тип | интерфейс «на всякий случай» |
| значение любого типа (например, в `fmt.Println`) | `any` с проверкой типа | `any` везде вместо типов |

Сравнение с аналогами: В [C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md) тип объявляет реализуемые интерфейсы явно, в Go — нет, и интерфейс можно ввести после появления типа. Утиная типизация [Python](../../../python/modules/05-oop/overview.ru.md) проверяется во время выполнения, а в Go — компилятором. Принцип «зависеть от абстракций» — в [SOLID](../../../software-design/modules/01-solid/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Реализует ли `Doc{}` интерфейс `Saver` с методом `func (d *Doc) Save() string`? А `&Doc{}`?
2. Что выведет `var v any = "text"; n, ok := v.(int); fmt.Println(n, ok)`?
3. Что произойдёт при `n := v.(int)` для той же переменной?

<details>
<summary>Ответы</summary>

1. `Doc{}` — нет (метод с получателем-указателем входит в набор методов только `*Doc`), `&Doc{}` — да; компилятор сообщает `method Save has pointer receiver`.
2. `0 false`: проверенное приведение типа не вызывает паники и возвращает нулевое значение и `false`.
3. Паника `interface conversion: interface {} is string, not int`: приведение без `ok` падает при несовпадении типа.

</details>

## Итоги

- Интерфейс — набор методов; тип реализует его неявно, объявлять связь не нужно.
- Интерфейс принято объявлять у потребителя и делать маленьким; стандартные: `error`, `fmt.Stringer`, `io.Reader`, `io.Writer`.
- `switch x := v.(type)` определяет динамический тип; первая подходящая ветка выигрывает, порядок веток важен.
- Приведение `v.(T)` без `ok` паникует при несовпадении; с `ok` возвращает нулевое значение и `false`.
- Интерфейс равен `nil`, только если пусты и тип, и значение: нулевой указатель внутри интерфейса даёт `!= nil`.

**Дальше:** как возвращать и разбирать ошибки — значения `error`, оборачивание и `errors.Is`, — в [модуле 05](../05-errors/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Интерфейсы в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [ООП в Python](../../../python/modules/05-oop/overview.ru.md)
- [SOLID](../../../software-design/modules/01-solid/overview.ru.md)

## Источники

- [Interface types](https://go.dev/ref/spec#Interface_types)
- [Effective Go: interfaces](https://go.dev/doc/effective_go#interfaces)
- [Why is my nil error value not equal to nil](https://go.dev/doc/faq#nil_error)
- [Type assertions](https://go.dev/ref/spec#Type_assertions)
- [Go code review comments: interfaces](https://go.dev/wiki/CodeReviewComments#interfaces)
- [Go 1.27 release notes](https://go.dev/doc/go1.27)
