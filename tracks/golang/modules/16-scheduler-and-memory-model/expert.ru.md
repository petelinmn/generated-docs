---
title: "16 · Планировщик и модель памяти: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 16 · Планировщик и модель памяти: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Модель G-M-P

- **G** — горутина: стек и состояние. **M** — поток ОС. **P** — ресурс планировщика с локальной очередью готовых G; чтобы выполнять Go-код, M нужен P.
- Есть локальные очереди у каждого P и общая; свободный P крадёт работу у других (work stealing).
- Блокирующий системный вызов занимает M; P передаётся другому потоку, чтобы остальные горутины не стояли.
- Сетевой ввод-вывод не блокирует поток: горутину паркует netpoller.
- Горутина, выполняющаяся дольше примерно 10 мс, вытесняется.

Трассировка `GODEBUG=schedtrace=50` (здесь `GOMAXPROCS=2` и 100 занятых горутин):

```go
package main

import (
	"sync"
	"time"
)

func main() {
	var wg sync.WaitGroup
	for range 100 {
		wg.Go(func() {
			for start := time.Now(); time.Since(start) < 20*time.Millisecond; {
			}
		})
	}
	wg.Wait()
}
```

```console
$ go build -o app .
$ GOMAXPROCS=2 GODEBUG=schedtrace=50 ./app
SCHED 0ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=0 [ 46 0 ] schedticks=[ 1 5 ]
SCHED 50ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=5 [ 45 46 ] schedticks=[ 5 9 ]
SCHED 102ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=7 [ 42 43 ] schedticks=[ 8 13 ]
SCHED 153ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=11 [ 39 40 ] schedticks=[ 11 16 ]
SCHED 205ms: gomaxprocs=2 idleprocs=0 threads=6 spinningthreads=0 needspinning=1 idlethreads=2 runqueue=15 [ 35 36 ] schedticks=[ 15 20 ]
```

`idleprocs` — свободные P, `threads` — потоки, `runqueue` — общая очередь, в квадратных скобках — локальные очереди.

> ⚠️ Проверить: 

## Ложное разделение

Две горутины пишут в разные переменные, но на одной кэш-линии:

`main_test.go`:

```go
package main

import (
	"sync"
	"sync/atomic"
	"testing"
)

type Near struct{ a, b atomic.Int64 }

type Far struct {
	a atomic.Int64
	_ [120]byte // push b to another cache line
	b atomic.Int64
}

func hammer(a, b *atomic.Int64, n int) {
	var wg sync.WaitGroup
	for _, c := range []*atomic.Int64{a, b} {
		wg.Go(func() {
			for range n {
				c.Add(1)
			}
		})
	}
	wg.Wait()
}

func BenchmarkNear(b *testing.B) {
	var s Near
	hammer(&s.a, &s.b, b.N)
}

func BenchmarkFar(b *testing.B) {
	var s Far
	hammer(&s.a, &s.b, b.N)
}
```

```console
$ go test -bench=. -benchtime=20000000x
goos: windows
goarch: amd64
BenchmarkNear-12        20000000            21.12 ns/op
BenchmarkFar-12         20000000             5.013 ns/op
```

Числа зависят от машины. Выравнивание имеет смысл только там, где бенчмарк показывает выигрыш; чаще лучше не делить изменяемые данные вовсе.

## Рычаги

| Средство | Назначение |
|---|---|
| `runtime.Gosched` | уступить процессор |
| `runtime.LockOSThread` | привязать горутину к потоку (нужно некоторым C-библиотекам и GUI) |
| `debug.SetMaxThreads` | предел числа потоков (по умолчанию 10000) |
| `runtime.SetDefaultGOMAXPROCS` | вернуть автоматическое значение (Go 1.25) |
| `go tool trace` | временная шкала горутин и процессоров |

Модель памяти Go даёт программам без гонок поведение последовательной согласованности. Atomic-операции Go ведут себя последовательно согласованно — как в Java `volatile`; более слабых режимов в API нет.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что ограничивает `GOMAXPROCS`?</summary>

Число P: сколько горутин одновременно выполняют Go-код.

→ [основы](basics.ru.md#горутины-и-процессоры)

</details>

<details><summary>2. Гарантирован ли порядок запуска горутин?</summary>

Нет.

→ [основы](basics.ru.md#порядок-не-гарантирован)

</details>

<details><summary>3. Может ли пустой цикл заблокировать остальные навсегда?</summary>

Нет, рантайм вытесняет асинхронно.

→ [основы](basics.ru.md#вытеснение)

</details>

<details><summary>4. Что синхронизирует `wg.Wait`?</summary>

Всё сделанное до `Done` видно после `Wait`.

→ [продвинутая](advanced.ru.md#happens-before)

</details>

<details><summary>5. Почему флаг должен быть atomic?</summary>

Обычный флаг даёт гонку без гарантий видимости.

→ [продвинутая](advanced.ru.md#публикация-данных)

</details>

<details><summary>6. Что такое гонка данных?</summary>

Несинхронизированный доступ с хотя бы одной записью.

→ [продвинутая](advanced.ru.md#гонки-данных)

</details>

<details><summary>7. Что такое P?</summary>

Ресурс планировщика с локальной очередью.

→ [эксперт](expert.ru.md#модель-g-m-p)

</details>

<details><summary>8. Что происходит при блокирующем системном вызове?</summary>

P передаётся другому потоку.

→ [эксперт](expert.ru.md#модель-g-m-p)

</details>

<details><summary>9. Что такое ложное разделение?</summary>

Разные переменные на одной кэш-линии.

→ [эксперт](expert.ru.md#ложное-разделение)

</details>

<details><summary>10. Находит ли `-race` все гонки?</summary>

Нет, только случившиеся при запуске.

→ [эксперт](expert.ru.md#рычаги)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [10 · Синхронизация и context](../../modules/10-synchronization-and-context/overview.ru.md)
- [15 · Память и сборщик мусора](../../modules/15-memory-and-gc/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [The Go Memory Model](https://go.dev/ref/mem)
- [Data Race Detector](https://go.dev/doc/articles/race_detector)
- [runtime scheduler source](https://go.dev/src/runtime/proc.go)
- [runtime: environment variables](https://pkg.go.dev/runtime#hdr-Environment_Variables)
- [Container-aware GOMAXPROCS](https://go.dev/blog/container-aware-gomaxprocs)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
