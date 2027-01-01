---
title: "11 · Надёжность"
lang: ru
track: go-web
kind: module
doc: overview
slug: 11-reliability
part: 3
levels: [1, 2, 3, 4]
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Надёжность

🌐 **Русский** · [English](overview.en.md)

> Надёжный сервер не тот, что никогда не перегружен, а тот, что при перегрузке отвечает «позже» и остаётся жив.

## Коротко

Модуль ограничивает частоту и параллельность запросов, задаёт сроки, размыкает цепь к упавшему поставщику и останавливает сервер, не теряя заказов.

## Ключевые идеи

- Лишний запрос дешевле отклонить сразу, чем держать в очереди.
- 429 — слишком часто спрашивает этот клиент; 503 — перегружен сервер.
- Срок передаётся через `context` до самой базы.
- Остановка: снять готовность, дождаться начатых, закрыть остальное.
- Повтор `POST` безопасен только с ключом идемпотентности.

## Минимальный пример

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"sync"
	"time"
)

// atMost lets a limited number of requests in; the rest wait briefly and are refused.
func atMost(places int, patience time.Duration, next http.Handler) http.Handler {
	seats := make(chan struct{}, places)
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		timer := time.NewTimer(patience)
		defer timer.Stop()
		select {
		case seats <- struct{}{}:
			defer func() { <-seats }()
			next.ServeHTTP(w, r)
		case <-timer.C:
			w.Header().Set("Retry-After", "1")
			http.Error(w, "overloaded", http.StatusServiceUnavailable)
		case <-r.Context().Done():
		}
	})
}

func main() {
	heavy := http.HandlerFunc(func(w http.ResponseWriter, _ *http.Request) { time.Sleep(100 * time.Millisecond) })
	handler := atMost(10, 20*time.Millisecond, heavy)

	var mu sync.Mutex
	counts := map[int]int{}
	var group sync.WaitGroup
	for range 50 {
		group.Go(func() {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", "/report", nil))
			mu.Lock()
			counts[w.Code]++
			mu.Unlock()
		})
	}
	group.Wait()
	fmt.Println(counts)
}
```

```text
map[200:10 503:40]
```

## Когда использовать и когда нет

| Угроза | Средство |
|---|---|
| один клиент шлёт слишком много | ограничение частоты |
| всплеск у всех сразу | предел параллельности |
| медленная база | срок и контекст |
| упавший поставщик | размыкатель |
| выкладка новой версии | корректная остановка |
| атака с тысяч адресов | защита на краю сети, не в программе |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ограничение частоты, сброс нагрузки, сроки, остановка |
| [2. Продвинутая теория](advanced.ru.md) | размыкатель, несколько копий, таймауты сервера |
| [3. Экспертная теория](expert.ru.md) | устройство `Shutdown`, алгоритмы, паника, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 11-reliability level 5` |
| 6. Тесты | пока не создан — `/learn go-web 11-reliability level 6` |

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Надёжность в Rust](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Проектирование систем](../../../system-design/overview.ru.md)
- [07 · Устойчивость (Go microservices)](../../../go-microservices/modules/07-resilience/overview.ru.md)
