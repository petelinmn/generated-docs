---
title: "05 · Ошибки: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 05 · Ошибки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Методы и интерфейсы из [модуля 04](../04-interfaces/basics.ru.md) подготовили почву: `error` — это интерфейс с одним методом. В Go нет исключений, и каждая функция, которая может завершиться неудачей, возвращает ошибку явно. Модуль показывает, как создавать, оборачивать и распознавать ошибки. К концу модуля читатель умеет:

- возвращать и проверять ошибку (`if err != nil`);
- добавлять контекст через `fmt.Errorf` с `%w`;
- находить причину через `errors.Is`, `errors.As` и `errors.AsType`;
- описывать собственные типы ошибок и отличать панику от ошибки.

## Модель: цепочка с записками

**Ошибка (error)** — обычное значение, которое функция возвращает последним результатом. Аналогия: посылка с запиской «не доставлено, потому что…»; каждый перевозчик подклеивает свою записку, не выбрасывая прежние. **Оборачивание (wrapping)** — добавление контекста с сохранением исходной ошибки (`%w`), в итоге получается **цепочка**. **Сентинельная ошибка (sentinel)** — заранее объявленное значение (`io.EOF`), с которым сравнивают через `errors.Is`. **Паника (panic)** — аварийная остановка для невосстановимых нарушений, которую можно перехватить в `defer` через `recover`.

```mermaid
flowchart LR
  A["os.Open: no such file"] -->|"%w"| B["load config: ..."]
  B -->|"%w"| C["start server: ..."]
  C --> D{"errors.Is(err, fs.ErrNotExist)?"}
  D -->|"walks the chain"| E[true]
```

## Ошибка как значение

`error` — это интерфейс с одним методом `Error() string`.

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

Правила: обработать ошибку или вернуть её, но не то и другое (не логировать на каждом уровне). Сообщение — со строчной буквы и без точки, чтобы цепочка читалась слитно.

## Обёртывание и errors.Is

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

`errors.Is` проверяет всю цепочку. Стандартная библиотека объявляет свои sentinel-ошибки: `io.EOF`, `fs.ErrNotExist`, `context.Canceled`, `sql.ErrNoRows`.

## Свой тип ошибки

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

`errors.AsType` не требует заранее объявлять переменную и проверяется компилятором; `errors.As` паникует, если передать неподходящую цель.

## Сценарий: паника, `Join` и `%w` против `%v`

Ошибки — обычные значения, но есть ещё паника для ситуаций, которые нельзя обработать, и два приёма сборки ошибок. Программа показывает, как перехватить панику и чем `%w` отличается от `%v`.

```go
package main

import (
	"errors"
	"fmt"
)

var ErrA = errors.New("a failed")

// safeDiv turns a runtime panic into an ordinary error.
func safeDiv(a, b int) (res int, err error) {
	defer func() {
		if r := recover(); r != nil {
			err = fmt.Errorf("recovered: %v", r)
		}
	}()
	return a / b, nil
}

func main() {
	fmt.Println(safeDiv(6, 3))
	fmt.Println(safeDiv(1, 0))

	joined := errors.Join(ErrA, errors.New("b failed"))
	fmt.Println(joined)
	fmt.Println(errors.Is(joined, ErrA))

	withW := fmt.Errorf("ctx: %w", ErrA)
	withV := fmt.Errorf("ctx: %v", ErrA) // text only, the chain is cut
	fmt.Println(errors.Is(withW, ErrA), errors.Is(withV, ErrA))
}
```

```text
2 <nil>
0 recovered: runtime error: integer divide by zero
a failed
b failed
true
true false
```

### Разбор

- Деление на ноль вызывает панику времени выполнения. `recover()` внутри отложенной функции перехватывает её и записывает ошибку в именованный результат `err`; `safeDiv(1, 0)` возвращает `0` и ошибку. `recover` работает только внутри `defer`.
- `errors.Join` объединяет несколько ошибок: текст — по строке на ошибку, `errors.Is` находит любую из них.
- `%w` сохраняет цепочку, поэтому `errors.Is(withW, ErrA)` истинно; `%v` вставляет только текст, и `errors.Is(withV, ErrA)` ложно.
- Паника — не способ обработки ожидаемых ошибок: её оставляют для нарушений инвариантов (ошибка программиста), а на границе пакета превращают в `error`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| ожидаемый сбой (нет файла, неверный ввод) | возврат `error` | `panic` |
| добавить контекст и сохранить причину | `fmt.Errorf("...: %w", err)` | `%v` (цепочка теряется) |
| вызывающему важно узнать вид ошибки | сентинел и `errors.Is` или тип и `errors.AsType` | сравнение текста сообщения |
| собрать ошибки нескольких операций | `errors.Join` | возврат только первой |
| нарушен инвариант, продолжать нельзя | `panic` и `recover` на границе | игнорирование |

Сравнение с аналогами: В [C#](../../../csharp/modules/08-exceptions/overview.ru.md) и [Python](../../../python/modules/06-exceptions-and-context-managers/overview.ru.md) ошибки — исключения, которые сами разматывают стек; в Go путь ошибки виден в коде (`if err != nil`), и пропустить обработку труднее, но кода больше. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что вернёт `errors.Is(fmt.Errorf("ctx: %v", ErrA), ErrA)`?
2. Что напечатает `fmt.Println(errors.Join(ErrA, errors.New("b failed")))`?
3. Что вернёт `safeDiv(1, 0)` из сценария, если убрать `defer` с `recover`?

<details>
<summary>Ответы</summary>

1. `false`: `%v` вставляет только текст ошибки, цепочка разорвана; для сохранения причины нужен `%w` (в сценарии проверено).
2. Две строки: `a failed` и `b failed`; `errors.Join` разделяет тексты переводом строки.
3. Ничего: программа завершится аварийно с `panic: runtime error: integer divide by zero`, потому что паника никем не перехвачена.

</details>

## Итоги

- Ошибка — значение типа `error`; функция возвращает её последним результатом, а вызывающий проверяет `if err != nil`.
- Контекст добавляют `fmt.Errorf` с `%w`; `%v` только форматирует текст и разрывает цепочку.
- `errors.Is` ищет значение в цепочке, `errors.AsType` (Go 1.26) и `errors.As` достают ошибку нужного типа.
- Ошибку обрабатывают или возвращают, но не оба сразу; сообщения пишут со строчной буквы без точки.
- `panic` — для нарушенных инвариантов; `recover` работает только в `defer`, и на границе пакета панику превращают в `error`.

**Дальше:** как разложить код по пакетам и модулям и управлять зависимостями — в [модуле 06](../06-packages-and-modules/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [03 · Функции, структуры, методы](../../modules/03-functions-structs-methods/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
- [Исключения в Python](../../../python/modules/06-exceptions-and-context-managers/overview.ru.md)

## Источники

- [errors package](https://pkg.go.dev/errors)
- [Working with errors in Go 1.13](https://go.dev/blog/go1.13-errors)
- [Error handling and Go](https://go.dev/blog/error-handling-and-go)
- [Handling panics](https://go.dev/ref/spec#Handling_panics)
- [Defer, panic and recover](https://go.dev/blog/defer-panic-and-recover)
- [Go 1.26 release notes](https://go.dev/doc/go1.26)
