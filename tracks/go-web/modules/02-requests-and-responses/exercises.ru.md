---
title: "Упражнения: 02 · Запросы и ответы"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Упражнения: 02 · Запросы и ответы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Постраничность

**Задача:** функция читает `limit` (1–100, по умолчанию 20) и `offset` (≥0).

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

func page(query url.Values) (limit, offset int, err error) {
	limit, offset = 20, 0
	for _, p := range []struct {
		name     string
		dst      *int
		min, max int
	}{{"limit", &limit, 1, 100}, {"offset", &offset, 0, 1_000_000}} {
		raw := query.Get(p.name)
		if raw == "" {
			continue
		}
		n, err := strconv.Atoi(raw)
		if err != nil || n < p.min || n > p.max {
			return 0, 0, fmt.Errorf("%s must be %d..%d", p.name, p.min, p.max)
		}
		*p.dst = n
	}
	return limit, offset, nil
}

func main() {
	for _, raw := range []string{"", "limit=5&offset=10", "limit=500"} {
		query, _ := url.ParseQuery(raw)
		limit, offset, err := page(query)
		fmt.Println(limit, offset, err)
	}
}
```

```text
20 0 <nil>
5 10 <nil>
0 0 limit must be 1..100
```


</details>

## 2. Обобщённый разбор

**Задача:** функция `Decode[T any](w, r) (T, error)` с лимитом 1 МБ.

<details>
<summary>Подсказка</summary>


Обобщённый тип и `MaxBytesReader`.


</details>

<details>
<summary>Решение</summary>


```go
func Decode[T any](w http.ResponseWriter, r *http.Request) (T, error) {
	var value T
	r.Body = http.MaxBytesReader(w, r.Body, 1<<20)
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	err := decoder.Decode(&value)
	return value, err
}
```


</details>

## 3. Частичное обновление

**Задача:** PATCH меняет только присланные поля.

<details>
<summary>Подсказка</summary>


Поля-указатели.


</details>

<details>
<summary>Решение</summary>


```go
type Patch struct {
	Name  *string `json:"name"`
	Price *int    `json:"price"`
}

func apply(p *Product, patch Patch) {
	if patch.Name != nil {
		p.Name = *patch.Name
	}
	if patch.Price != nil {
		p.Price = *patch.Price
	}
}
```


</details>

## 4. Безопасный ответ

**Задача:** `writeJSON`, который при ошибке кодирования отвечает 500.

<details>
<summary>Подсказка</summary>


Кодировать в `bytes.Buffer`.


</details>

<details>
<summary>Решение</summary>


```go
func writeJSON(w http.ResponseWriter, status int, value any) {
	var buf bytes.Buffer
	if err := json.NewEncoder(&buf).Encode(value); err != nil {
		http.Error(w, "internal error", http.StatusInternalServerError)
		return
	}
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(status)
	buf.WriteTo(w)
}
```


</details>
