---
title: "05 · Валидация и ошибки: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# 05 · Валидация и ошибки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Библиотека `validator`

Правила пишутся в тегах структуры.

```go
package main

import (
	"errors"
	"fmt"
	"reflect"
	"strings"

	"github.com/go-playground/validator/v10"
)

type Line struct {
	Product  string `json:"product" validate:"required,sku"`
	Quantity int    `json:"quantity" validate:"gte=1,lte=20"`
}

type Order struct {
	Email    string `json:"email" validate:"required,email"`
	Delivery string `json:"delivery" validate:"oneof=courier pickup"`
	Address  string `json:"address" validate:"required_if=Delivery courier"`
	Lines    []Line `json:"lines" validate:"required,min=1,dive"`
}

func newValidator() *validator.Validate {
	v := validator.New(validator.WithRequiredStructEnabled())
	v.RegisterTagNameFunc(func(f reflect.StructField) string {
		name, _, _ := strings.Cut(f.Tag.Get("json"), ",")
		return name
	})
	v.RegisterValidation("sku", func(fl validator.FieldLevel) bool {
		return strings.HasPrefix(fl.Field().String(), "tea-")
	})
	return v
}

func main() {
	order := Order{Email: "anna", Delivery: "courier", Lines: []Line{{Product: "sencha", Quantity: 50}}}

	err := newValidator().Struct(order)
	var invalid validator.ValidationErrors
	if errors.As(err, &invalid) {
		for _, f := range invalid {
			_, path, _ := strings.Cut(f.Namespace(), ".")
			fmt.Printf("%-18s %s %s\n", path, f.Tag(), f.Param())
		}
	}
}
```

```text
email              email 
address            required_if Delivery courier
lines[0].product   sku 
lines[0].quantity  lte 20
```

- `RegisterTagNameFunc` заставляет называть поля именами из JSON.
- `dive` проверяет каждый элемент среза; `required_if` связывает поля.
- `RegisterValidation` добавляет своё правило.
- Библиотека возвращает коды (`tag` и параметр), а тексты для клиента составляет приложение — это удобно для перевода.

Экземпляр `validator` создают один раз и переиспользуют: он кэширует разбор структур и безопасен для горутин.

## Где какие правила

| Слой | Что проверяет |
|---|---|
| обработчик | формат и обязательность полей |
| предметная область | правила бизнеса: остаток, статус заказа |
| база | уникальность, ссылки, `CHECK` |

## Связанные материалы

- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Аутентификация и безопасность](../06-authentication/overview.ru.md)
- [Ошибки в Go](../../../golang/modules/05-errors/overview.ru.md)

## Источники

- [validator](https://pkg.go.dev/github.com/go-playground/validator/v10)
- [Baked-in validations](https://pkg.go.dev/github.com/go-playground/validator/v10#readme-baked-in-validations)
