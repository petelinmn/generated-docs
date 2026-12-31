---
title: "Упражнения: 11 · Надёжность"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Надёжность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ключ идемпотентности

**Задача:** повторный `POST /orders` с тем же `Idempotency-Key` возвращает первый ответ и не создаёт второй заказ, даже если копии пришли одновременно.

<details>
<summary>Подсказка</summary>


`sync.Once` на ключ заставит вторую копию подождать.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
)

type saved struct {
	once   sync.Once
	status int
	body   []byte
}

type Idempotent struct {
	mu      sync.Mutex
	answers map[string]*saved // in production: a table with a unique key and a lifetime
	next    http.Handler
}

func (i *Idempotent) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	key := r.Header.Get("Idempotency-Key")
	if key == "" {
		http.Error(w, "Idempotency-Key is required", http.StatusBadRequest)
		return
	}
	i.mu.Lock()
	answer, found := i.answers[key]
	if !found {
		answer = &saved{}
		i.answers[key] = answer
	}
	i.mu.Unlock()

	answer.once.Do(func() { // a parallel copy of the request waits here
		record := httptest.NewRecorder()
		i.next.ServeHTTP(record, r)
		answer.status, answer.body = record.Code, record.Body.Bytes()
	})
	w.WriteHeader(answer.status)
	w.Write(answer.body)
}

func main() {
	orders := 0
	handler := &Idempotent{answers: map[string]*saved{}, next: http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) {
		orders++
		w.WriteHeader(http.StatusCreated)
		fmt.Fprintf(w, "order %d", orders)
	})}
	for _, key := range []string{"a1", "a1", "b2"} {
		r := httptest.NewRequest("POST", "/orders", nil)
		r.Header.Set("Idempotency-Key", key)
		w := httptest.NewRecorder()
		handler.ServeHTTP(w, r)
		fmt.Println(key, w.Code, w.Body.String())
	}
}
```

```text
a1 201 order 1
a1 201 order 1
b2 201 order 2
```

В рабочей программе ответ хранят в базе: уникальный ключ, пользователь, отпечаток тела (тот же ключ с другим телом — ошибка 422), срок жизни. Ошибки 5xx не запоминают: их нужно уметь повторить.


</details>

## 2. Разные цены запросов

**Задача:** отчёт в десять раз тяжелее списка чаёв. Как учесть это в ограничителе и в пределе параллельности?

<details>
<summary>Решение</summary>


`limiter.AllowN(time.Now(), 10)` забирает десять жетонов. Для параллельности — `semaphore.Weighted` из `golang.org/x/sync`: `TryAcquire(10)` для отчёта и `TryAcquire(1)` для списка. Проще и часто лучше — отдельный предел для отчётов: они не вытеснят остальных.


</details>

## 3. Порядок остановки

**Задача:** у программы есть HTTP, фоновая отправка писем и база. Опишите остановку за 25 секунд.

<details>
<summary>Решение</summary>


Готовность 503 и пауза 5 с. `Shutdown` со сроком 10 с. Отмена контекста фоновых задач и ожидание их `WaitGroup` не дольше 5 с: незаконченные письма остаются в таблице-очереди. Закрыть пул базы. Отправить накопленные трассы. Оставшиеся секунды — запас до `SIGKILL`.


</details>
