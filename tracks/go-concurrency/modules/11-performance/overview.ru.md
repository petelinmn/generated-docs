---
title: "11 · Производительность"
lang: ru
track: go-concurrency
kind: module
doc: overview
slug: 11-performance
part: 3
levels: [1, 2, 3, 4]
tags: [go, performance, contention, sharding, false-sharing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Производительность

🌐 **Русский** · [English](overview.en.md)

> Больше горутин — не значит быстрее. Ядра замедляют друг друга, когда пишут в одну и ту же память. Ускоряет не хитрая блокировка, а отсутствие общего.

## Коротко

Модуль о том, как измерить соперничество и уменьшить его.

## Ключевые идеи

- Общая запись превращает параллельную программу в очередь.
- Сначала измеряют на нескольких ядрах: `-cpu 1,8` и `RunParallel`.
- Порядок действий: не делить → делить реже → разделить на части → хитрые структуры.
- Чтение масштабируется, если никто не пишет рядом.
- Последовательная часть ограничивает ускорение при любом числе ядер.

## Минимальный пример

```go
package shop

import (
	"sync"
	"testing"
)

func BenchmarkOneLock(b *testing.B) {
	var mu sync.Mutex
	sold := 0
	b.RunParallel(func(pb *testing.PB) {
		for pb.Next() {
			mu.Lock()
			sold++
			mu.Unlock()
		}
	})
}
```

```bash
go test -bench . -cpu 1,8 | grep Benchmark
```

```text
BenchmarkOneLock 	41210347	 31.73 ns/op
BenchmarkOneLock-8 	13388463	 148.3 ns/op
```

Восемь ядер выполняют одно увеличение дольше, чем одно ядро.

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| профиль показывает ожидание мьютекса | приёмы этого модуля |
| процессор занят вычислениями | алгоритм и память: [производительность Go](../../../golang/modules/17-performance-and-profiling/overview.ru.md) |
| время уходит в базу или сеть | запросы и индексы |
| измерений ещё нет | простой мьютекс |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | почему ядра мешают друг другу, измерение с `RunParallel` |
| [2. Продвинутая теория](advanced.ru.md) | локальный счёт, разделение на части, пачки, чтение без блокировок |
| [3. Экспертная теория](expert.ru.md) | ложное разделение, закон Амдала, планировщик, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-concurrency 11-performance level 5` |
| 6. Тесты | пока не создан — `/learn go-concurrency 11-performance level 6` |

## Связанные материалы

- [07 · Общее состояние](../07-shared-state/overview.ru.md)
- [10 · Отладка](../10-debugging/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
