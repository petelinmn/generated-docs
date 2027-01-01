---
title: "01 · Жизненный цикл горутин: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 01-goroutine-lifecycle
part: 1
tags: [go, goroutines, concurrency, panic, goroutine-leak]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Жизненный цикл горутин: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Паника не выходит за пределы горутины

```go
package main

import (
	"fmt"
	"os"
	"sync"
)

func main() {
	defer fmt.Println("this line is not printed")
	defer func() { recover() }() // does not see panics of other goroutines
	var wg sync.WaitGroup
	wg.Go(func() {
		var stock map[string]int
		defer func() {
			if value := recover(); value != nil {
				fmt.Println("only the goroutine itself can catch:", value)
				os.Exit(1)
			}
		}()
		stock["tea"]++
	})
	wg.Wait()
}
```

```text
only the goroutine itself can catch: assignment to entry in nil map
exit status 1
```

`recover` в `main` не помог: его видит только та горутина, где случилась паника. Без перехвата внутри горутины среда печатает стек и завершает **весь процесс** с кодом 2, не выполняя отложенные вызовы других горутин. Один плохой заказ остановил бы магазин. В HTTP-сервере `net/http` сам перехватывает панику обработчика, но не горутин, которые обработчик запустил.

## Ошибки и паника как значения

```go
package main

import (
	"errors"
	"fmt"
	"sync"
)

// safe turns a panic of fn into an error.
func safe(fn func() error) (err error) {
	defer func() {
		if value := recover(); value != nil {
			err = fmt.Errorf("panic: %v", value)
		}
	}()
	return fn()
}

func handle(order int) error {
	switch order {
	case 2:
		return errors.New("order 2: no stock")
	case 3:
		var prices []int
		_ = prices[order]
	}
	return nil
}

func main() {
	errs := make([]error, 4)
	var wg sync.WaitGroup
	for i := range errs {
		wg.Go(func() { errs[i] = safe(func() error { return handle(i) }) })
	}
	wg.Wait()
	fmt.Println(errors.Join(errs...))
}
```

```text
order 2: no stock
panic: runtime error: index out of range [3] with length 0
```

Граница `safe` превращает панику в ошибку. Ставят её там, где сбой одной задачи не должен затронуть остальные: обработчик сообщения, задача пула. Прятать панику всюду не стоит: после нарушения внутреннего состояния продолжать опасно. В журнал добавляют стек из `debug.Stack()`.

## Утечки

```go
package main

import (
	"fmt"
	"runtime"
	"time"
)

func price(shop string, delay time.Duration) string {
	time.Sleep(delay)
	return shop
}

func first() string {
	answers := make(chan string) // nobody will read the second answer
	go func() { answers <- price("near", 10*time.Millisecond) }()
	go func() { answers <- price("far", 20*time.Millisecond) }()
	return <-answers
}

func firstFixed() string {
	answers := make(chan string, 2) // there is room for every answer
	go func() { answers <- price("near", 10*time.Millisecond) }()
	go func() { answers <- price("far", 20*time.Millisecond) }()
	return <-answers
}

func main() {
	for _, function := range []func() string{first, firstFixed} {
		before := runtime.NumGoroutine()
		for range 5 {
			function()
		}
		time.Sleep(100 * time.Millisecond)
		fmt.Println("left behind:", runtime.NumGoroutine()-before)
	}
}
```

```text
left behind: 5
left behind: 0
```

`first` возвращает первый ответ, а вторая горутина навсегда ждёт читателя: каждый вызов оставляет одну. Буфер на число отправителей решает задачу. Другой путь — отмена через `context`.

| Где застревают | Почему | Что делать |
|---|---|---|
| отправка в канал | читатель ушёл | буфер или `select` с отменой |
| чтение из канала | никто не закроет | закрывает отправитель |
| `for range` по каналу | то же | `close` после последнего значения |
| `time.Ticker` в цикле | нет сигнала остановки | `select` с `ctx.Done()` |
| сетевой вызов | нет срока | таймаут или контекст |

## Профиль `goroutineleak`

```go
package main

import (
	"bytes"
	"fmt"
	"runtime/pprof"
	"strings"
	"time"
)

func report() {
	result := make(chan int)
	go func() { result <- 42 }() // the channel is unreachable after return
}

func main() {
	for range 3 {
		report()
	}
	time.Sleep(20 * time.Millisecond)

	var out bytes.Buffer
	pprof.Lookup("goroutineleak").WriteTo(&out, 1)
	for line := range strings.Lines(out.String()) {
		if strings.Contains(line, "total") {
			fmt.Print(line)
		} else if _, place, found := strings.Cut(line, "main.report"); found {
			fmt.Println("stuck in main.report" + strings.Split(place, "+")[0])
		}
	}
}
```

```text
goroutineleak profile: total 3
stuck in main.report.func1
```

С Go 1.27 среда находит утечки сама: если канал недостижим из работающих горутин, ждущая на нём уже не проснётся. В сервисе с `net/http/pprof` профиль доступен по адресу `/debug/pprof/goroutineleak`. Он не видит застрявших на глобальных каналах и на вводе-выводе. Для них смотрят обычный профиль `goroutine` и рост `runtime.NumGoroutine()`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| паника в фоновой горутине | падение процесса | граница с `recover` и журналом |
| результат ошибки потерян | «успех» без сохранения | срез ошибок, `errgroup` |
| `Close` без ожидания | гонка при остановке | сигнал и `Wait` |
| `log.Fatal` в горутине | отложенные вызовы не выполнены | вернуть ошибку владельцу |

## Связанные материалы

- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: планировщик и модель памяти](../../../golang/modules/16-scheduler-and-memory-model/overview.ru.md)

## Источники

- [Defer, Panic, and Recover](https://go.dev/blog/defer-panic-and-recover)
- [Go 1.27: Goroutine leak profile](https://go.dev/doc/go1.27)
- [runtime/pprof](https://pkg.go.dev/runtime/pprof)
