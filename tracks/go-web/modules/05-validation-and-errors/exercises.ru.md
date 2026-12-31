---
title: "Упражнения: 05 · Валидация и ошибки"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Валидация и ошибки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Параметр с границами

**Задача:** функция, читающая числовой параметр запроса со значением по умолчанию и границами.

<details>
<summary>Подсказка</summary>


`url.Values.Get` и `strconv.Atoi`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"net/url"
	"strconv"
)

func intParam(q url.Values, name string, def, min, max int) (int, error) {
	raw := q.Get(name)
	if raw == "" {
		return def, nil
	}
	n, err := strconv.Atoi(raw)
	if err != nil || n < min || n > max {
		return 0, fmt.Errorf("%s must be a number from %d to %d", name, min, max)
	}
	return n, nil
}

func main() {
	for _, query := range []string{"", "limit=50", "limit=500", "limit=ten"} {
		q, _ := url.ParseQuery(query)
		n, err := intParam(q, "limit", 20, 1, 100)
		fmt.Printf("%-10q %d %v\n", query, n, err)
	}
}
```

```text
""         20 <nil>
"limit=50" 50 <nil>
"limit=500" 0 limit must be a number from 1 to 100
"limit=ten" 0 limit must be a number from 1 to 100
```


</details>

## 2. Конфликт

**Задача:** добавьте в тип `handler` ошибку «нет на складе» со статусом 409.

<details>
<summary>Решение</summary>


```go
var ErrOutOfStock = errors.New("out of stock")

case errors.Is(err, ErrOutOfStock):
	body = map[string]any{"status": 409, "title": "Out of stock"}
```


</details>

## 3. Дубликаты позиций

**Задача:** запретите в заказе две позиции с одним товаром средствами `validator`.

<details>
<summary>Решение</summary>


```go
Lines []Line `json:"lines" validate:"required,min=1,unique=Product,dive"`
```


</details>
