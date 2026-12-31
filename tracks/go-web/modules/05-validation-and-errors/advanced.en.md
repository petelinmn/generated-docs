---
title: "05 · Validation and errors: advanced"
lang: en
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

# 05 · Validation and errors: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## The `validator` library

Rules are written in struct tags.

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

- `RegisterTagNameFunc` makes fields be called by their JSON names.
- `dive` checks every element of a slice; `required_if` links fields.
- `RegisterValidation` adds your own rule.
- The library returns codes (`tag` and parameter), and the application composes the texts for the client — handy for translation.

A `validator` instance is created once and reused: it caches struct parsing and is safe for goroutines.

## Which rules where

| Layer | What it checks |
|---|---|
| handler | format and presence of fields |
| domain | business rules: stock, order status |
| database | uniqueness, references, `CHECK` |

## Related materials

- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [Errors in Go](../../../golang/modules/05-errors/overview.en.md)

## Sources

- [validator](https://pkg.go.dev/github.com/go-playground/validator/v10)
- [Baked-in validations](https://pkg.go.dev/github.com/go-playground/validator/v10#readme-baked-in-validations)
