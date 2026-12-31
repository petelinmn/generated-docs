---
title: "11 · Надёжность: продвинутая теория"
lang: ru
track: go-web
kind: module
doc: advanced
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# 11 · Надёжность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Размыкатель

Поставщик упал, и каждый запрос лавки ждёт его пять секунд. **Размыкатель** (circuit breaker) после нескольких ошибок подряд перестаёт звонить:

```go
package main

import (
	"errors"
	"fmt"
	"sync"
	"time"
)

var ErrOpen = errors.New("circuit is open")

type Breaker struct {
	mu       sync.Mutex
	failures int
	limit    int
	pause    time.Duration
	until    time.Time
	probing  bool
}

func (b *Breaker) Do(call func() error) error {
	b.mu.Lock()
	if b.failures >= b.limit {
		if time.Now().Before(b.until) || b.probing {
			b.mu.Unlock()
			return ErrOpen
		}
		b.probing = true // one request checks whether the service has recovered
	}
	b.mu.Unlock()

	err := call()

	b.mu.Lock()
	defer b.mu.Unlock()
	b.probing = false
	if err == nil {
		b.failures = 0
		return nil
	}
	if b.failures++; b.failures >= b.limit {
		b.until = time.Now().Add(b.pause)
	}
	return err
}

func main() {
	breaker := &Breaker{limit: 3, pause: 50 * time.Millisecond}
	calls, broken := 0, true
	supplier := func() error {
		calls++
		if broken {
			return errors.New("supplier is down")
		}
		return nil
	}
	for range 6 {
		fmt.Println(breaker.Do(supplier))
	}
	fmt.Println("calls:", calls)

	broken = false
	time.Sleep(60 * time.Millisecond)
	fmt.Println(breaker.Do(supplier), breaker.Do(supplier), "calls:", calls)
}
```

```text
supplier is down
supplier is down
supplier is down
circuit is open
circuit is open
circuit is open
calls: 3
<nil> <nil> calls: 5
```

Из шести вызовов до поставщика дошли три, остальные отклонены мгновенно. После паузы проходит один пробный: успех возвращает обычную работу. Что ответить покупателю, решает лавка: цена из кэша, «уточняется», 503. Ошибки, в которых виноват запрос (404, 422), сбоем не считают. Готовые библиотеки, например `sony/gobreaker`, считают долю ошибок за окно времени.

## Предел на несколько копий

Ограничитель в памяти считает для одной копии: при пяти копиях клиент получит пятикратный предел. Общий счёт ведут в [Redis](../../../redis/overview.ru.md) или на шлюзе. Если Redis недоступен, решите заранее: пропускать всех или никого. Для обычного API пропускают, для входа по паролю — нет.

## Таймауты сервера

| Поле `http.Server` | От чего защищает |
|---|---|
| `ReadHeaderTimeout` | клиент присылает заголовки по байту |
| `ReadTimeout` | медленная отправка тела |
| `WriteTimeout` | клиент не забирает ответ, обработчик завис |
| `IdleTimeout` | свободные соединения |
| `MaxHeaderBytes` | огромные заголовки, по умолчанию 1 МБ |

По умолчанию сроки не заданы. `WriteTimeout` не отменяет `r.Context()`: обработчик узнает о нём только при записи, поэтому срок в контексте нужен отдельно.

## Сроки по цепочке

Внешний срок больше внутренних: запрос 2 с, внутри база 500 мс и поставщик 1 с. Каждый следующий вызов получает не больше оставшегося — `context` делает это сам.

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Надёжность в Rust](../../../rust-web/modules/10-reliability/overview.ru.md)
- [Проектирование систем](../../../system-design/overview.ru.md)

## Источники

- [Google SRE: Handling overload](https://sre.google/sre-book/handling-overload/)
- [Circuit Breaker](https://martinfowler.com/bliki/CircuitBreaker.html)
