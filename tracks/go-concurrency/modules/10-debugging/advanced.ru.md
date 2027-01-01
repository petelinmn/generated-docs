---
title: "10 · Отладка: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Отладка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Кто заставляет ждать

```go
package main

import (
	"os"
	"runtime"
	"runtime/pprof"
	"sync"
	"time"
)

type Stock struct{ mu sync.Mutex }

func (s *Stock) Reserve() {
	s.mu.Lock()
	defer s.mu.Unlock()
	time.Sleep(5 * time.Millisecond) // the network under the lock
}

func save(name string) {
	file, err := os.Create(name + ".out")
	if err != nil {
		panic(err)
	}
	defer file.Close()
	pprof.Lookup(name).WriteTo(file, 0)
}

func main() {
	runtime.SetMutexProfileFraction(1) // every event; 100 or more in production
	runtime.SetBlockProfileRate(1)
	var stock Stock
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(stock.Reserve)
	}
	wg.Wait()
	save("mutex")
	save("block")
}
```

```bash
go run .
go tool pprof -top mutex.out
```

```text
Type: delay
Showing nodes accounting for 251.05ms, 100% of 251.05ms total
      flat  flat%   sum%        cum   cum%
  251.05ms   100%   100%   251.05ms   100%  sync.(*Mutex).Unlock
         0     0%   100%   251.05ms   100%  main.(*Stock).Reserve
         0     0%   100%   251.05ms   100%  main.(*Stock).Reserve-fm
         0     0%   100%   251.05ms   100%  sync.(*WaitGroup).Go.func1
```

- Десять вызовов по 5 мс прошли по очереди; вместе они прождали около 225 мс и больше (5 + 10 + … + 45).
- Профиль `mutex` приписывает ожидание **виновнику** — тому, кто держал блокировку и отпускает её. Строка `Reserve` с колонкой `cum` — искомое место.
- Профиль `block` приписывает его **жертве** — месту, где ждали, и учитывает также каналы и `select`.

Сбор по умолчанию выключен. В рабочем сервисе включают выборочно: `SetMutexProfileFraction(100)` запишет в среднем одно событие из ста.

## Метки

В стеках тысяча одинаковых горутин. Чей это заказ?

```go
package main

import (
	"context"
	"os"
	"runtime/pprof"
	"time"
)

func handle(ctx context.Context, order string) {
	pprof.Do(ctx, pprof.Labels("order", order), func(ctx context.Context) {
		go waitBank() // a new goroutine inherits the labels
	})
}

func waitBank() { time.Sleep(time.Hour) }

func main() {
	handle(context.Background(), "42")
	time.Sleep(10 * time.Millisecond)
	pprof.Lookup("goroutine").WriteTo(os.Stdout, 2)
}
```

```bash
go run . | grep -A 4 "order"
```

```text
goroutine N [sleep] {order: 42}:
time.Sleep(0x...)
	/usr/local/go/src/runtime/time.go:368 +0x...
main.waitBank()
	/app/main.go:16 +0x...
```

Метки видны в стеках (с Go 1.27 — прямо в заголовке) и в профиле CPU, где по ним можно отфильтровать расход: `go tool pprof -tagfocus=order=42`. Не записывайте в них личные данные: стеки попадают в журналы.

## Трассировка выполнения

Профиль суммирует, трассировка записывает **последовательность**: когда горутина работала, ждала, кто её разбудил.

```go
package main

import (
	"os"
	"runtime/trace"
	"sync"
	"time"
)

var mu sync.Mutex

func reserve() {
	mu.Lock()
	defer mu.Unlock()
	time.Sleep(5 * time.Millisecond)
}

func main() {
	file, err := os.Create("trace.out")
	if err != nil {
		panic(err)
	}
	defer file.Close()
	if err := trace.Start(file); err != nil {
		panic(err)
	}
	defer trace.Stop()
	var wg sync.WaitGroup
	for range 10 {
		wg.Go(reserve)
	}
	wg.Wait()
}
```

```bash
go run .
go tool trace -pprof=sync trace.out > sync.out
go tool pprof -top sync.out
```

```text
Main binary filename not available.
Type: delay
Showing nodes accounting for 299.27ms, 100% of 299.27ms total
      flat  flat%   sum%        cum   cum%
  244.58ms 81.73% 81.73%   244.58ms 81.73%  sync.(*Mutex).Lock
   54.69ms 18.27%   100%    54.69ms 18.27%  sync.(*WaitGroup).Wait
         0     0%   100%    54.69ms 18.27%  main.main
         0     0%   100%   244.58ms 81.73%  main.reserve
         0     0%   100%   244.58ms 81.73%  sync.(*WaitGroup).Go.func1
```

`go tool trace trace.out` открывает в браузере временную шкалу. Здесь из записи получен профиль ожиданий синхронизации.

## Бортовой самописец

Медленный платёж случается раз в час. Писать трассировку непрерывно дорого, а включить её заранее нельзя. `FlightRecorder` (с Go 1.25) держит в памяти последние секунды и сохраняет их **после** события:

```go
package main

import (
	"bytes"
	"context"
	"fmt"
	"runtime/trace"
	"time"
)

func pay(ctx context.Context, bank time.Duration) {
	ctx, task := trace.NewTask(ctx, "payment")
	defer task.End()
	trace.WithRegion(ctx, "bank", func() { time.Sleep(bank) })
}

func main() {
	recorder := trace.NewFlightRecorder(trace.FlightRecorderConfig{MinAge: 5 * time.Second})
	if err := recorder.Start(); err != nil {
		fmt.Println(err)
		return
	}
	defer recorder.Stop()
	for _, bank := range []time.Duration{time.Millisecond, 120 * time.Millisecond} {
		start := time.Now()
		pay(context.Background(), bank)
		if time.Since(start) > 100*time.Millisecond { // too slow: save what has led to it
			var file bytes.Buffer // in a service: os.Create("slow.trace")
			_, err := recorder.WriteTo(&file)
			fmt.Println("slow payment, the trace is saved:", file.Len() > 0, err)
		}
	}
}
```

```text
slow payment, the trace is saved: true <nil>
```

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `SetBlockProfileRate(1)` в рабочей системе | заметное замедление | большее значение, на время |
| искать мьютекс в профиле CPU | ждущая горутина процессор не тратит | `mutex`, `block` |
| метка с уникальным значением навсегда | огромный профиль | метки на время запроса |
| трассировка на минуты | гигабайты | 5–10 секунд |

## Связанные материалы

- [01 · Жизнь горутины](../01-goroutine-lifecycle/overview.ru.md)
- [08 · Тестирование конкурентного кода](../08-testing-concurrency/overview.ru.md)
- [Go: производительность и профилирование](../../../golang/modules/17-performance-and-profiling/overview.ru.md)
- [Go: веб-разработка — наблюдаемость](../../../go-web/modules/12-observability/overview.ru.md)

## Источники

- [runtime/trace](https://pkg.go.dev/runtime/trace)
- [Flight Recorder in Go](https://go.dev/blog/flight-recorder)
- [runtime.SetMutexProfileFraction](https://pkg.go.dev/runtime#SetMutexProfileFraction)
