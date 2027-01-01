---
title: "09 · Горутины и каналы"
lang: ru
track: golang
kind: module
doc: overview
slug: 09-goroutines-and-channels
part: 2
levels: [1, 2, 3, 4]
tags: [golang, goroutines, channels, select, concurrency]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 09 · Горутины и каналы

🌐 **Русский** · [English](overview.en.md)

> Горутина — это лёгкий поток, которым управляет runtime Go. Каналы передают данные между горутинами и заодно синхронизируют их. Запустить горутину просто; важно знать, когда и как она закончится.

## Коротко

Каналы, `select`, взаимная блокировка, утечка горутин (найденная профилем `goroutineleak`) и фатальная гонка на `map` показаны запуском на Go 1.27.

## Ключевые идеи

- `main` не ждёт горутины сам.
- Небуферизованный канал — встреча отправителя и получателя.
- Закрывает канал отправитель.
- Каждой горутине нужен путь к завершению.
- Конкурентная запись в `map` убивает процесс.

## Минимальный пример

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	var wg sync.WaitGroup
	results := make([]int, 5) // each goroutine writes its own element

	for i := range 5 {
		wg.Go(func() { // Go 1.25+: Add, go and Done in one call
			results[i] = i * i
		})
	}
	wg.Wait()
	fmt.Println(results)
}
```

```text
[0 1 4 9 16]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Дождаться группы задач | `sync.WaitGroup` |
| Передать результаты | канал |
| Ограничить параллелизм | буферизованный канал или пул воркеров |
| Остановить по запросу | `context` и `select` |
| Защитить общее состояние | `sync.Mutex` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | горутины, каналы, закрытие |
| [2. Продвинутая теория](advanced.ru.md) | select, пул воркеров, конвейеры, утечки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 09-goroutines-and-channels level 5` |
| 6. Тесты | пока не создан — `/learn golang 09-goroutines-and-channels level 6` |

## Связанные материалы

- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [02 · Срезы, словари, строки](../../modules/02-slices-maps-strings/overview.ru.md)
- [Async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Синхронизация и context в Go](../10-synchronization-and-context/overview.ru.md)
- [Память и сборщик мусора в Go](../15-memory-and-gc/overview.ru.md)
- [Планировщик и модель памяти Go](../16-scheduler-and-memory-model/overview.ru.md)
- [Многопоточность в Rust](../../../rust/modules/12-concurrency/overview.ru.md)
- Аналог в C#: [справочник асинхронности .NET](../../../csharp/modules/10a-async-catalog/overview.ru.md)
- [03 · Каналы и синхронизация (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.ru.md)
- [01 · Жизненный цикл горутин (Go concurrency)](../../../go-concurrency/modules/01-goroutine-lifecycle/overview.ru.md)
