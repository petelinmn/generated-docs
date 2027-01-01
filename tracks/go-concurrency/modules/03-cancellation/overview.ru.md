---
title: "03 · Отмена и сроки"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 03-cancellation
part: 1
levels: [1, 2, 3, 4]
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Отмена и сроки

🌐 **Русский** · [English](overview.en.md)

> `context.Context` — общий сигнал «больше не нужно» со сроком. Он передаётся первым параметром от входа в сервис до последнего сетевого вызова.

## Коротко

Модуль о том, как прекращать ненужную работу: по таймауту, по уходу клиента, при остановке сервиса.

## Ключевые идеи

- Контекст не прерывает код сам: код проверяет `ctx.Done()` или `ctx.Err()`.
- Отмена родителя отменяет всех потомков, обратно — нет.
- `cancel` вызывают всегда, обычно через `defer`.
- Истёкший срок и ручная отмена — разные ошибки.
- Работе, которая должна завершиться вопреки отмене, нужен свой контекст.

## Минимальный пример

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	select {
	case <-time.After(time.Second):
		fmt.Println("the warehouse answered")
	case <-ctx.Done():
		fmt.Println("stopped:", ctx.Err())
	}
}
```

```text
stopped: context deadline exceeded
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| сетевой вызов, запрос к базе | контекст со сроком |
| остановка фоновой горутины | контекст с отменой |
| быстрая функция без ожидания | контекст не нужен |
| передача параметров функции | обычные параметры |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `context`: отмена, срок, передача по цепочке |
| [2. Продвинутая теория](advanced.ru.md) | причины отмены, `AfterFunc`, `WithoutCancel`, бюджет времени |
| [3. Экспертная теория](expert.ru.md) | справочник, устройство дерева, значения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 03-cancellation level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 03-cancellation level 6` |

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)
