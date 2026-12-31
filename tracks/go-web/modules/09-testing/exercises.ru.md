---
title: "Упражнения: 09 · Тестирование"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Исправить разбор цены

**Задача:** перепишите `ParsePrice` так, чтобы фаззинг ничего не находил, а `1.005` считалось ошибкой.

<details>
<summary>Подсказка</summary>


`strconv.ParseUint` не принимает знак.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"strconv"
	"strings"
)

func ParsePrice(text string) (int, error) {
	whole, part, hasPart := strings.Cut(text, ".")
	if hasPart && (len(part) == 0 || len(part) > 2) {
		return 0, fmt.Errorf("price %q: one or two digits after the dot", text)
	}
	euros, err := strconv.ParseUint(whole, 10, 24) // no sign, no overflow
	if err != nil {
		return 0, fmt.Errorf("price %q: %w", text, err)
	}
	cents, err := strconv.ParseUint((part + "00")[:2], 10, 8)
	if err != nil {
		return 0, fmt.Errorf("price %q: %w", text, err)
	}
	return int(euros*100 + cents), nil
}

func main() {
	for _, text := range []string{"4.50", "4.5", "3", "-0.1", "0.-1", "1.005", "99999999999"} {
		fmt.Println(ParsePrice(text))
	}
}
```

```text
450 <nil>
450 <nil>
300 <nil>
0 price "-0.1": strconv.ParseUint: parsing "-0": invalid syntax
0 price "0.-1": strconv.ParseUint: parsing "-1": invalid syntax
0 price "1.005": one or two digits after the dot
0 price "99999999999": strconv.ParseUint: parsing "99999999999": value out of range
```


</details>

## 2. Проверить middleware

**Задача:** проверьте, что middleware без токена отвечает 401 и не вызывает обработчик.

<details>
<summary>Решение</summary>


```go
func TestNoToken(t *testing.T) {
	called := false
	next := http.HandlerFunc(func(http.ResponseWriter, *http.Request) { called = true })
	w := httptest.NewRecorder()
	requireToken(next).ServeHTTP(w, httptest.NewRequest("GET", "/", nil))
	if w.Code != http.StatusUnauthorized || called {
		t.Errorf("status = %d, called = %v", w.Code, called)
	}
}
```


</details>

## 3. Поймать таймаут клиента

**Задача:** проверьте, что клиент из [модуля 08](../08-http-client/basics.ru.md) возвращает ошибку таймаута, не замедляя тесты.

<details>
<summary>Решение</summary>


Подделка `RoundTripper`, которая ждёт `<-r.Context().Done()` и возвращает `r.Context().Err()`, внутри `synctest.Test`. Время прыгнет сразу к сроку, а сеть не нужна. С настоящим сервером задайте клиенту таймаут 10 мс, а обработчику — ждать отмены контекста запроса, а не `Sleep`.


</details>
