---
title: "04 · Ошибки репозитория"
lang: ru
track: golang
kind: code-review
doc: task
slug: 04-user-errors
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 04 · Ошибки репозитория 🟢

🌐 **Русский** · [English](04-user-errors.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Слой доступа к данным. Требования:

- `Find` возвращает имя пользователя; нет записи — ошибка, которую вызывающий распознаёт через `errors.Is(err, ErrNotFound)`.
- `Status` переводит ошибку в HTTP-код: не найдено — 404, ошибка проверки — 400, прочее — 500, нет ошибки — 200.
- `Validate` возвращает `nil` для правильного имени.

## Код

`usererrors.go`:

```go
package usererrors

import (
	"errors"
	"fmt"
)

var ErrNotFound = errors.New("not found")

type ValidationError struct{ Field string }

func (e *ValidationError) Error() string { return "invalid " + e.Field }

func Find(users map[int]string, id int) (string, error) {
	name, ok := users[id]
	if !ok {
		return "", fmt.Errorf("user %d: %v", id, ErrNotFound)
	}
	return name, nil
}

func Validate(name string) error {
	var problem *ValidationError
	if name == "" {
		problem = &ValidationError{Field: "name"}
	}
	return problem
}

func Status(err error) int {
	if err == ErrNotFound {
		return 404
	}
	if _, ok := err.(*ValidationError); ok {
		return 400
	}
	if err != nil {
		return 500
	}
	return 200
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 17 · блокер · `%v` разрывает цепочку ошибок**

`%v` подставляет только текст. `errors.Is(err, ErrNotFound)` не сработает, клиент получит 500 вместо 404. Оборачивай через `%w`.

**Комментарий к PR:** «Блокер: нужен `%w`»

</details>

<details><summary>Проблема 2</summary>

**Строка 27 · блокер · типизированный `nil` не равен `nil`**

Интерфейс `error` хранит пару «тип и значение». `nil`-указатель типа `*ValidationError` даёт интерфейс с типом, и `err != nil`. Любое правильное имя выглядит как ошибка. Возвращай буквальный `nil`.

**Комментарий к PR:** «Блокер: `Validate` всегда возвращает ошибку»

</details>

<details><summary>Проблема 3</summary>

**Строка 31 · важно · сравнение через `==` не видит обёрнутых ошибок**

Как только кто-то добавит контекст через `%w`, сравнение перестанет работать. Используй `errors.Is`.

**Комментарий к PR:** «`errors.Is` вместо `==`»

</details>

<details><summary>Проблема 4</summary>

**Строка 34 · важно · приведение типа вместо `errors.As`**

Утверждение типа смотрит только на внешнюю ошибку. `errors.As` проходит по всей цепочке.

**Комментарий к PR:** «`errors.As`, иначе обёрнутые дают 500»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 12.** Метод объявлен на указателе, поэтому `error` реализует именно `*ValidationError`. Это обычная практика: в `errors.As` передаётся указатель на переменную этого типа.

</details>

<details><summary>Замечания вне счёта</summary>

Коды состояния лучше брать из `net/http` (`http.StatusNotFound`). `ValidationError` не говорит, что именно не так с полем.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/usererrors/usererrors.go](code/fixed/usererrors/usererrors.go), [code/tests/usererrors/usererrors_test.go](code/tests/usererrors/usererrors_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/usererrors
```

</details>

<details><summary>Связанные материалы</summary>

- [05 · Ошибки](../modules/05-errors/overview.ru.md)
- [04 · Интерфейсы](../modules/04-interfaces/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Working with Errors in Go 1.13](https://go.dev/blog/go1.13-errors)
- [Why is my nil error value not equal to nil?](https://go.dev/doc/faq#nil_error)

</details>
