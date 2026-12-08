---
title: "05 · Ошибки: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 05-errors
part: 1
tags: [golang, error-handling, wrapping, panic, recover]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 05 · Ошибки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Метод Is и скрытие причины

```go
package main

import (
	"errors"
	"fmt"
	"strconv"
)

type HTTPError struct{ Code int }

func (e HTTPError) Error() string { return "http " + strconv.Itoa(e.Code) }

var ErrRetryable = errors.New("retryable")

// Is lets one type match a category of errors.
func (e HTTPError) Is(target error) bool { return target == ErrRetryable && e.Code >= 500 }

func main() {
	for _, code := range []int{404, 503} {
		err := fmt.Errorf("call: %w", HTTPError{code})
		fmt.Println(err, "->", errors.Is(err, ErrRetryable))
	}

	original := errors.New("secret detail")
	hidden := fmt.Errorf("storage failed: %v", original) // %v does not wrap
	fmt.Println(hidden, errors.Is(hidden, original))
}
```

```text
call: http 404 -> false
call: http 503 -> true
storage failed: secret detail false
```

Обёртывая через `%w`, вы делаете чужую ошибку частью своего API: вызывающий начнёт на неё полагаться. Если это деталь реализации, используйте `%v` или верните собственную ошибку.

## Три стиля и их цена

| Стиль | Плюс | Минус |
|---|---|---|
| Sentinel (`var ErrX`) | простое сравнение | связывает пакеты, нет данных |
| Тип ошибки | несёт данные | тип становится частью API |
| Проверка поведения (`interface{ Timeout() bool }`) | нет зависимости от пакета | менее очевидно |

На границе системы (HTTP, gRPC) переводите внутренние ошибки в коды ответа и не отдавайте клиенту внутренние подробности.

## Тонкости

- Функция, возвращающая конкретный тип `*MyError` вместо `error`, приводит к ловушке «не-nil интерфейс с nil внутри».
- `recover` действует, только если вызван непосредственно отложенной функцией.
- `panic(nil)` с Go 1.21 превращается в `*runtime.PanicNilError`, так что `recover` не вернёт `nil`.
- Часть сбоев — не паники и не перехватываются: конкурентная запись в `map`, исчерпание памяти, взаимная блокировка всех горутин.
- `os.Exit` и `log.Fatal` не выполняют отложенные функции.
- Стек в ошибках Go не хранится; контекст создаётся обёртыванием.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что такое `error`?</summary>

Интерфейс с методом `Error() string`.

→ [основы](basics.ru.md#ошибка-как-значение)

</details>

<details><summary>2. Зачем `%w`?</summary>

Чтобы причину можно было найти.

→ [основы](basics.ru.md#обёртывание-и-errorsis)

</details>

<details><summary>3. Почему не `err == ErrNotFound`?</summary>

Обёрнутая ошибка — другое значение.

→ [основы](basics.ru.md#обёртывание-и-errorsis)

</details>

<details><summary>4. Чем `AsType` удобнее `As`?</summary>

Возвращает значение и проверяется компилятором.

→ [основы](basics.ru.md#свой-тип-ошибки)

</details>

<details><summary>5. Что вернёт `errors.Join()` без ошибок?</summary>

`nil`.

→ [продвинутая](advanced.ru.md#объединение-ошибок)

</details>

<details><summary>6. Когда уместна паника?</summary>

Программная ошибка или невозможный старт.

→ [продвинутая](advanced.ru.md#panic-и-recover)

</details>

<details><summary>7. Поймает ли `recover` в `main` панику горутины?</summary>

Нет.

→ [продвинутая](advanced.ru.md#recover-не-пересекает-горутины)

</details>

<details><summary>8. Когда использовать `%v` вместо `%w`?</summary>

Чтобы не делать причину частью API.

→ [эксперт](expert.ru.md#метод-is-и-скрытие-причины)

</details>

<details><summary>9. Что отдавать клиенту HTTP?</summary>

Код и безопасное сообщение.

→ [эксперт](expert.ru.md#три-стиля-и-их-цена)

</details>

<details><summary>10. Выполнятся ли `defer` при `os.Exit`?</summary>

Нет.

→ [эксперт](expert.ru.md#тонкости)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
