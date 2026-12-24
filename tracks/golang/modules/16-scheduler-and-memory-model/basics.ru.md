---
title: "16 · Планировщик и модель памяти: базовая теория"
lang: ru
track: golang
kind: module
doc: basics
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 16 · Планировщик и модель памяти: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 15](../15-memory-and-gc/basics.ru.md) речь шла о том, где лежат значения. Здесь — о том, кто и в каком порядке выполняет горутины и когда одна горутина видит запись другой. В [модуле 09](../09-goroutines-and-channels/basics.ru.md) горутины запускались, не думая о потоках; модуль объясняет, что стоит за этим. К концу модуля читатель умеет:

- объяснять, как планировщик сопоставляет горутины и потоки (`GOMAXPROCS`);
- не полагаться на порядок выполнения горутин;
- понимать вытеснение и почему не нужно ждать в цикле;
- применять каналы, `atomic` и `Once` для безопасной передачи данных (модель памяти).

## Модель: кассиры и очередь клиентов

**Планировщик (scheduler)** среды выполнения Go распределяет много горутин по небольшому числу **потоков операционной системы**. Аналогия: кассиры (процессоры) и очередь клиентов (горутины): клиент, которому нужно подождать (канал, сеть), отходит от кассы, и кассир берёт следующего. Число одновременно работающих горутин ограничено `GOMAXPROCS` (по умолчанию — число доступных процессоров). Порядок, в котором горутины получают кассира, не определён. **Модель памяти (memory model)** отвечает на другой вопрос: когда запись одной горутины гарантированно увидит другая. Ответ: если между ними есть цепочка **«происходит до» (happens-before)**: отправка в канал → получение, `Unlock` → `Lock`, `Once.Do` → возврат из него, запись `atomic` → чтение.

```mermaid
flowchart LR
  subgraph G["goroutines (thousands)"]
    G1["G1"] --- G2["G2"] --- G3["G3"] --- G4["G..."]
  end
  G --> P["scheduler: GOMAXPROCS processors"]
  P --> T1["thread 1"]
  P --> T2["thread 2"]
  G1 -->|"write data; close(ch)"| G2
  G2 -->|"<-ch; read data (visible)"| G2
```

## Горутины и процессоры

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	fmt.Println("CPUs:", runtime.NumCPU() > 0)
	fmt.Println("GOMAXPROCS equals CPUs here:", runtime.GOMAXPROCS(0) == runtime.NumCPU())
	fmt.Println("goroutines:", runtime.NumGoroutine())

	var wg sync.WaitGroup
	release := make(chan struct{})
	for range 10_000 {
		wg.Go(func() { <-release })
	}
	fmt.Println("goroutines:", runtime.NumGoroutine())
	close(release)
	wg.Wait()
}
```

```text
CPUs: true
GOMAXPROCS equals CPUs here: true
goroutines: 1
goroutines: 10001
```

Десять тысяч ожидающих горутин не занимают десять тысяч потоков: заблокированная горутина просто снимается с процессора. `GOMAXPROCS` по умолчанию равен числу доступных CPU; с Go 1.25 на Linux рантайм учитывает и лимит CPU cgroup, периодически обновляя значение.

## Порядок не гарантирован

```go
package main

import (
	"fmt"
	"runtime"
	"sync"
)

func main() {
	runtime.GOMAXPROCS(1)
	var wg sync.WaitGroup
	for i := range 5 {
		wg.Go(func() { fmt.Print(i, " ") })
	}
	wg.Wait()
	fmt.Println()
}
```

```text
4 0 1 2 3 
```

Это вывод конкретного запуска на одном процессоре. Спецификация не обещает никакого порядка: если порядок важен, задайте его каналами или соберите результаты по индексам.

## Вытеснение

```go
package main

import (
	"fmt"
	"runtime"
	"sync/atomic"
	"time"
)

func main() {
	runtime.GOMAXPROCS(1) // one goroutine runs at a time

	var stop atomic.Bool
	go func() {
		time.Sleep(20 * time.Millisecond)
		stop.Store(true)
	}()

	for !stop.Load() { // no blocking calls: the runtime has to preempt the loop
	}
	fmt.Println("the other goroutine got to run")
}
```

```text
the other goroutine got to run
```

С Go 1.14 рантайм вытесняет горутину асинхронно, даже если в цикле нет вызовов функций. Это не повод писать активное ожидание: используйте каналы.

## Сценарий: как правильно «опубликовать» данные между горутинами

Модель памяти Go определяет, когда запись в одной горутине гарантированно видна в другой: только если между ними есть отношение «происходит до» (happens-before), которое создают каналы, мьютексы, `Once` и атомарные операции. Программа показывает три безопасных способа передачи данных.

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Config struct{ Limit int }

func main() {
	// 1. A channel orders memory: the write to data happens before close(ready),
	//    and close(ready) happens before the receive that observes it.
	var data []int
	ready := make(chan struct{})
	go func() {
		data = []int{1, 2, 3} // plain write, safe because of the ordering below
		close(ready)
	}()
	<-ready
	fmt.Println("after the channel:", data)

	// 2. atomic.Pointer publishes an immutable value to many readers.
	var current atomic.Pointer[Config]
	current.Store(&Config{Limit: 10})
	var wg sync.WaitGroup
	for range 3 {
		wg.Go(func() { _ = current.Load().Limit }) // always a whole Config
	}
	current.Store(&Config{Limit: 20}) // replace, never edit in place
	wg.Wait()
	fmt.Println("limit now:", current.Load().Limit)

	// 3. sync.Once: everything done inside Do is visible after Do returns.
	var once sync.Once
	var table map[string]int
	for range 3 {
		wg.Go(func() {
			once.Do(func() { table = map[string]int{"a": 1} })
			_ = table["a"]
		})
	}
	wg.Wait()
	fmt.Println("table:", table)
}
```

```text
after the channel: [1 2 3]
limit now: 20
table: map[a:1]
```

### Разбор

- Запись `data = ...` предшествует `close(ready)`, а закрытие канала предшествует получению из него: поэтому после `<-ready` срез виден целиком без мьютекса. Без такого упорядочивания чтение было бы гонкой данных, и результат не определён.
- `atomic.Pointer[Config]` публикует неизменяемое значение: читатель видит либо старый `Config`, либо новый целиком. Значение не правят на месте, а заменяют указателем.
- `sync.Once` гарантирует, что работа внутри `Do` завершена и видна всем, кто вернулся из `Do`.
- Проверить такие места можно детектором гонок `go test -race` (нужен компилятор C, и в среде проверки он отсутствует: ⚠️ запуск с `-race` здесь не выполнялся).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| тысячи ожидающих горутин (сеть, таймеры) | горутины | поток на соединение |
| расчёт на всех ядрах | `GOMAXPROCS` по умолчанию, пул работников | один поток |
| результат нужен в определённом порядке | каналы или индексы результатов | порядок запуска горутин |
| передать данные другой горутине | канал, мьютекс, `atomic`, `Once` | чтение «просто так» |
| ждать условия | канал, `sync.Cond`, контекст | цикл `for !flag {}` |

Сравнение с аналогами: Планировщик Go похож на пул потоков [.NET](../../../csharp/modules/18-concurrency/overview.ru.md), но горутины легче `Task`, а блокирующий вызов не занимает поток: среда выполнения сама передаёт процессор другой горутине. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Гарантирует ли запуск горутин в цикле `for i := range 5` порядок вывода `0 1 2 3 4`?
2. Что будет с программой без `wg.Wait()` в конце `main`?
3. Безопасно ли читать срез `data` сразу после запуска горутины, которая его заполняет, без канала и блокировки?

<details>
<summary>Ответы</summary>

1. Нет: порядок не определён, в прогоне из текста вышло `4 0 1 2 3`; нужный порядок задают каналами или записью по индексу.
2. Программа завершится, не дожидаясь горутин: когда `main` возвращается, все горутины убиваются, и вывод может быть пустым.
3. Нет: это гонка данных, результат не определён. Нужна передача через канал, мьютекс, `atomic` или `Once`, создающая отношение «происходит до».

</details>

## Итоги

- Горутины мультиплексируются на небольшое число потоков; `GOMAXPROCS` по умолчанию равно числу доступных процессоров.
- Порядок выполнения горутин не определён: упорядочивают каналами, `WaitGroup` или результатами по индексу.
- Среда выполнения вытесняет горутины, даже если цикл не вызывает функций, но ждать в цикле нельзя: используют каналы.
- Запись одной горутины видна другой только при отношении «происходит до»: канал, мьютекс, `atomic`, `Once`.
- Данные публикуют неизменяемыми (через канал или `atomic.Pointer`), а проверяют детектором гонок `-race`.

**Дальше:** как измерять и ускорять программу — профилирование, бенчмарки и трассировка — в [модуле 17](../17-performance-and-profiling/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
