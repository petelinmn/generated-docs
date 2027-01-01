---
title: "07 · Устойчивость"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 07-resilience
part: 2
levels: [1, 2, 3, 4]
tags: [go, microservices, resilience, timeout, retry, circuit-breaker, rate-limiting]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 07 · Устойчивость

🌐 **Русский** · [English](overview.en.md)

> Сосед однажды замолчит. Устойчивый сервис ждёт недолго, повторяет разумно, перестаёт стучать в закрытую дверь и не берёт больше работы, чем сделает.

## Коротко

Модуль о том, как сервис заказов переживает медленный банк и наплыв покупателей.

## Ключевые идеи

- У каждого сетевого вызова есть предел времени.
- Повторяют только временные сбои, с растущей случайной паузой.
- Предохранитель (circuit breaker) прекращает вызовы больного соседа.
- Лучше быстро отказать части, чем медленно — всем.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"net/http"
	"net/http/httptest"
	"time"
)

func main() {
	bank := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(3 * time.Second): // the bank hangs
			fmt.Fprintln(w, "paid")
		case <-r.Context().Done():
		}
	}))
	defer bank.Close()

	pay := func(ctx context.Context) error {
		ctx, cancel := context.WithTimeout(ctx, 200*time.Millisecond) // not more than this for the bank
		defer cancel()
		req, err := http.NewRequestWithContext(ctx, http.MethodPost, bank.URL, nil)
		if err != nil {
			return err
		}
		resp, err := http.DefaultClient.Do(req)
		if err != nil {
			return err
		}
		defer resp.Body.Close()
		_, err = io.Copy(io.Discard, resp.Body)
		return err
	}

	start := time.Now()
	err := pay(context.Background())
	fmt.Println("timeout:", errors.Is(err, context.DeadlineExceeded), "after", time.Since(start).Round(100*time.Millisecond))

	customer, cancel := context.WithTimeout(context.Background(), 50*time.Millisecond) // less is left for everything
	defer cancel()
	start = time.Now()
	pay(customer)
	fmt.Println("the smaller limit wins:", time.Since(start) < 150*time.Millisecond)
}
```

```text
timeout: true after 200ms
the smaller limit wins: true
```

## Когда применять и когда нет

| Средство | Когда |
|---|---|
| таймаут | всегда |
| повтор | сбой временный и действие безопасно повторить |
| предохранитель | сосед падает надолго |
| ограничение нагрузки | всегда на входе |
| запасной ответ | старые данные лучше, чем никакие |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таймаут, повтор, предохранитель |
| [2. Продвинутая теория](advanced.ru.md) | ограничение нагрузки, отсеки |
| [3. Экспертная теория](expert.ru.md) | бюджет повторов, второй запрос, запасной ответ, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 07-resilience level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 07-resilience level 6` |

## Связанные материалы

- [Саги](../06-sagas/overview.ru.md)
- [Наблюдаемость](../08-observability/overview.ru.md)
- [Обратное давление](../../../go-concurrency/modules/06-backpressure/overview.ru.md)
- [Устойчивость микросервисов](../../../microservices/modules/06-resilience/overview.ru.md)
