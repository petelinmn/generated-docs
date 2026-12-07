---
title: "Упражнения: 18 · Reflect, unsafe и генерация кода"
lang: ru
track: golang
kind: module
doc: exercises
slug: 18-reflection-unsafe-and-codegen
part: 3
tags: [golang, reflection, unsafe, code-generation, build-tags, cgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 18 · Reflect, unsafe и генерация кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Имена из тегов

**Задача:** верните имена экспортированных полей из тега `json`, а без тега — имя поля.

**Ожидаемый результат:** `[id Name]`.

<details><summary>Подсказка</summary>

`IsExported` и `strings.Cut`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"cmp"
	"fmt"
	"reflect"
	"strings"
)

type User struct {
	ID     int `json:"id,omitempty"`
	Name   string
	secret string
}

func names(v any) (out []string) {
	for field := range reflect.TypeOf(v).Fields() {
		if !field.IsExported() {
			continue
		}
		name, _, _ := strings.Cut(field.Tag.Get("json"), ",")
		out = append(out, cmp.Or(name, field.Name))
	}
	return out
}

func main() {
	fmt.Println(names(User{}))
}
```

```text
[id Name]
```

</details>

## 2. Дженерик вместо reflect

**Задача:** напишите `isZero` без `reflect` для сравнимых типов.

**Ожидаемый результат:** `true false true`.

<details><summary>Подсказка</summary>

`var zero T`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

type P struct{ X int }

func isZero[T comparable](v T) bool {
	var zero T
	return v == zero
}

func main() {
	fmt.Println(isZero(0), isZero("a"), isZero(P{}))
}
```

```text
true false true
```

</details>

## 3. Проверка обязательных полей

**Задача:** функция сообщает все пустые поля с тегом `required:"true"`.

**Ожидаемый результат:** `[Name Email]`.

<details><summary>Подсказка</summary>

`value.IsZero()`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"reflect"
)

type Form struct {
	Name  string `required:"true"`
	Email string `required:"true"`
	Note  string
}

func missing(v any) (out []string) {
	for field, value := range reflect.ValueOf(v).Fields() {
		if field.Tag.Get("required") == "true" && value.IsZero() {
			out = append(out, field.Name)
		}
	}
	return out
}

func main() {
	fmt.Println(missing(Form{}))
}
```

```text
[Name Email]
```

</details>
