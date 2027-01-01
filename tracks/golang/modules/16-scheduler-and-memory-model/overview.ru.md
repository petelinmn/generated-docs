---
title: "16 · Планировщик и модель памяти"
lang: ru
track: golang
kind: module
doc: overview
slug: 16-scheduler-and-memory-model
part: 3
levels: [1, 2, 3, 4]
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 16 · Планировщик и модель памяти

🌐 **Русский** · [English](overview.en.md)

> Горутины выполняет планировщик Go на небольшом числе потоков ОС. Модель памяти определяет, когда запись одной горутины гарантированно видна другой.

## Коротко

Вытеснение, порядок запуска, трассировка планировщика, публикация через atomic и ложное разделение проверены запуском на Go 1.27 (windows/amd64). Детектор гонок не запускался: ему нужны cgo и компилятор C.

## Ключевые идеи

- G — горутина, M — поток ОС, P — право выполнять Go-код.
- Одновременно выполняется не больше `GOMAXPROCS` горутин с Go-кодом.
- Долгие циклы вытесняются.
- Без синхронизации нет гарантии видимости.
- Программа с гонкой данных некорректна.

## Минимальный пример

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
)

var (
	config map[string]string
	ready  atomic.Bool
)

func main() {
	done := make(chan struct{})
	go func() {
		defer close(done)
		for !ready.Load() {
			runtime.Gosched()
		}
		fmt.Println(config["mode"]) // guaranteed to see the write
	}()

	config = map[string]string{"mode": "fast"} // plain write...
	ready.Store(true)                          // ...published by the atomic store
	<-done
}
```

```text
fast
```

## Когда использовать и когда нет

| Вопрос | Ответ |
|---|---|
| Сколько горутин можно запустить? | тысячи — обычное дело |
| Менять ли `GOMAXPROCS`? | как правило нет |
| Как передать данные между горутинами? | канал, мьютекс или atomic |
| Как искать гонки? | `go test -race` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | G, M, P, вытеснение, GOMAXPROCS |
| [2. Продвинутая теория](advanced.ru.md) | happens-before, гонки, ложное разделение |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn golang 16-scheduler-and-memory-model level 5` |
| 6. Тесты | пока не создан — `/learn golang 16-scheduler-and-memory-model level 6` |

## Связанные материалы

- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [Производительность и профилирование Go](../17-performance-and-profiling/overview.ru.md)
- [09 · Модель памяти и атомарные операции (Go concurrency)](../../../go-concurrency/modules/09-memory-model-and-atomics/overview.ru.md)
