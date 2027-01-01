---
title: "10 · Синхронизация и context"
lang: ru
track: golang
kind: module
doc: overview
slug: 10-synchronization-and-context
part: 2
levels: [1, 2, 3, 4]
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# 10 · Синхронизация и context

🌐 **Русский** · [English](overview.en.md)

> Когда несколько горутин трогают одни данные, нужна синхронизация: мьютекс, атомики или передача владения. `context` несёт отмену и сроки через всю цепочку вызовов.

## Коротко

Потерянные обновления, отмена, `OnceValue`, атомики, `errgroup` и замечание `go vet` о копировании мьютекса получены запуском на Go 1.27. Детектор гонок не запускался.

## Ключевые идеи

- Гонка данных — это ошибка, даже если «обычно работает».
- Мьютекс охраняет данные, а не код.
- `defer cancel()` после каждого создания контекста.
- `context.Context` — первый параметр, не поле структуры.
- Структуру с мьютексом нельзя копировать.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func work(ctx context.Context, name string, d time.Duration) error {
	select {
	case <-time.After(d):
		fmt.Println(name, "finished")
		return nil
	case <-ctx.Done():
		fmt.Println(name, "cancelled")
		return ctx.Err()
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 100*time.Millisecond)
	defer cancel() // always: releases the timer

	fmt.Println(work(ctx, "short", 10*time.Millisecond))
	err := work(ctx, "long", time.Second)
	fmt.Println(err, errors.Is(err, context.DeadlineExceeded))
}
```

```text
short finished
<nil>
long cancelled
context deadline exceeded true
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Составное состояние | `sync.Mutex` |
| Счётчик или флаг | `sync/atomic` |
| Ленивая инициализация | `sync.OnceValue` |
| Задачи с ошибками и отменой | `errgroup` |
| Таймаут запроса | `context.WithTimeout` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | гонки, Mutex, WaitGroup, отмена |
| [2. Продвинутая теория](advanced.ru.md) | Once, атомики, причины отмены, errgroup |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 10-synchronization-and-context level 5` |
| 6. Тесты | пока не создан — `/learn golang 10-synchronization-and-context level 6` |

## Связанные материалы

- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Примитивы синхронизации в C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [HTTP-сервисы на Go](../12-http-services/overview.ru.md)
- [Базы данных в Go](../13-databases/overview.ru.md)
- [Планировщик и модель памяти Go](../16-scheduler-and-memory-model/overview.ru.md)
- [Async и Tokio в Rust](../../../rust/modules/13-async-and-tokio/overview.ru.md)
- [Справочник механизмов синхронизации C#](../../../csharp/modules/18b-synchronization-catalog/overview.ru.md)
- [03 · Пул и context (Go databases)](../../../go-databases/modules/03-pool-and-context/overview.ru.md)
- [02 · client-go (Kubernetes operators)](../../../kubernetes-operators/modules/02-client-go/overview.ru.md)
- [05 · Таймауты и остановка (Rust async)](../../../rust-async/modules/05-timeouts-and-shutdown/overview.ru.md)
- [03 · Отмена и сроки (Go concurrency)](../../../go-concurrency/modules/03-cancellation/overview.ru.md)
