---
title: "04 · Пулы и ограничение параллелизма: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 04-worker-pools
part: 1
tags: [go, worker-pool, semaphore, errgroup]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# 04 · Пулы и ограничение параллелизма: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Ошибка задачи или ошибка группы

`errgroup` останавливает всё при первой ошибке. Для рассылки писем это неверно: одно плохое имя не должно отменить остальные.

```go
package main

import (
	"errors"
	"fmt"

	"golang.org/x/sync/errgroup"
)

type Result struct {
	ID  int
	Err error
}

func main() {
	var g errgroup.Group
	g.SetLimit(4)
	results := make([]Result, 5)
	for i := range results {
		g.Go(func() error {
			results[i] = Result{ID: i}
			if i%2 == 1 {
				results[i].Err = fmt.Errorf("order %d: out of stock", i)
			}
			return nil // the error belongs to the task and not to the group
		})
	}
	g.Wait()
	var errs []error
	for _, r := range results {
		errs = append(errs, r.Err) // nil values are skipped by Join
	}
	fmt.Println(errors.Join(errs...))
}
```

```text
order 1: out of stock
order 3: out of stock
```

Ошибка записана рядом с результатом задачи, группа получает `nil`. В конце видно всё, что не удалось. Каждая горутина пишет в свой элемент среза, поэтому блокировка не нужна.

## Какого размера пул

```go
package main

import (
	"fmt"
	"sync"
	"time"
)

func measure(workers int, work func()) time.Duration {
	tasks := make(chan struct{})
	var wg sync.WaitGroup
	for range workers {
		wg.Go(func() {
			for range tasks {
				work()
			}
		})
	}
	start := time.Now()
	for range 64 {
		tasks <- struct{}{}
	}
	close(tasks)
	wg.Wait()
	return time.Since(start)
}

func main() {
	wait := func() { time.Sleep(5 * time.Millisecond) } // the network
	one := measure(1, wait)
	for _, workers := range []int{8, 64} {
		fmt.Printf("waiting, %d workers: faster by more than %d times: %t\n",
			workers, workers/2, one > measure(workers, wait)*time.Duration(workers/2))
	}
}
```

```text
waiting, 8 workers: faster by more than 4 times: true
waiting, 64 workers: faster by more than 32 times: true
```

- **Задачи ждут** (сеть, база): предел задаёт тот, кого ждут, — пул соединений, квота сервиса. Ядра ни при чём.
- **Задачи считают**: больше `runtime.GOMAXPROCS(0)` одновременных смысла не имеет.

Оценка по закону Литтла: нужное число работников ≈ поток задач в секунду × длительность задачи. 200 заказов/с по 50 мс — 10 работников, с запасом 15. Дальше измеряют под нагрузкой.

## Пул, который живёт вместе с сервисом

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"sync"
	"time"
)

var ErrClosed = errors.New("the pool is closed")

type Pool struct {
	tasks   chan func()
	closing chan struct{}
	once    sync.Once
	senders sync.WaitGroup
	workers sync.WaitGroup
	mu      sync.RWMutex
	closed  bool
}

func New(workers, queue int) *Pool {
	p := &Pool{tasks: make(chan func(), queue), closing: make(chan struct{})}
	for range workers {
		p.workers.Go(func() {
			for task := range p.tasks {
				p.run(task)
			}
		})
	}
	return p
}

func (p *Pool) run(task func()) {
	defer func() {
		if r := recover(); r != nil { // one bad task must not kill the service
			fmt.Println("task failed:", r)
		}
	}()
	task()
}

// Submit waits for a place in the queue, but no longer than ctx allows.
func (p *Pool) Submit(ctx context.Context, task func()) error {
	p.mu.RLock()
	if p.closed {
		p.mu.RUnlock()
		return ErrClosed
	}
	p.senders.Add(1) // under the lock: Close has not started waiting yet
	p.mu.RUnlock()
	defer p.senders.Done()
	select {
	case p.tasks <- task:
		return nil
	case <-p.closing:
		return ErrClosed
	case <-ctx.Done():
		return ctx.Err()
	}
}

// Close takes no new tasks and finishes the accepted ones.
func (p *Pool) Close() {
	p.once.Do(func() {
		p.mu.Lock()
		p.closed = true
		p.mu.Unlock()
		close(p.closing)
		p.senders.Wait() // after that nobody writes to tasks
		close(p.tasks)
	})
	p.workers.Wait()
}

func main() {
	pool := New(1, 1)
	ctx := context.Background()
	pool.Submit(ctx, func() { panic("bad order") })
	pool.Submit(ctx, func() { time.Sleep(20 * time.Millisecond); fmt.Println("order 2 done") })
	pool.Submit(ctx, func() { fmt.Println("order 3 done") })
	short, cancel := context.WithTimeout(ctx, time.Millisecond)
	defer cancel()
	fmt.Println("order 4:", pool.Submit(short, func() {}))
	pool.Close()
	fmt.Println("order 5:", pool.Submit(ctx, func() {}))
}
```

```text
task failed: bad order
order 4: context deadline exceeded
order 2 done
order 3 done
order 5: the pool is closed
```

- `Submit` ждёт места не дольше контекста: переполнение видно вызывающему.
- `Close` сначала запрещает новые задачи, затем дожидается тех, кто уже пишет в канал, и только потом закрывает его. Иначе `send on closed channel`.
- Паника задачи перехвачена: работник продолжает.

Такой пул нужен, когда у работников есть дорогое состояние или поток задач постоянен. В остальных случаях достаточно семафора.

## Задачи разного веса

```go
package main

import (
	"context"
	"fmt"
	"sync"

	"golang.org/x/sync/semaphore"
)

func main() {
	ctx := context.Background()
	memory := semaphore.NewWeighted(100) // megabytes
	var wg sync.WaitGroup
	for _, size := range []int64{60, 60, 30} {
		if err := memory.Acquire(ctx, size); err != nil {
			fmt.Println(err)
			return
		}
		wg.Go(func() {
			defer memory.Release(size)
		})
	}
	wg.Wait()
	fmt.Println("all free:", memory.TryAcquire(100), "one more:", memory.TryAcquire(1))
}
```

```text
all free: true one more: false
```

`semaphore.Weighted` выдаёт не места, а единицы: мегабайты, соединения. Очередь честная: большой запрос не обгоняют мелкие, чтобы он не ждал вечно. Запрос больше всей ёмкости ждёт до отмены контекста.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| предел на каждый запрос, общего нет | 100 запросов × 10 = 1000 соединений | один семафор на ресурс |
| задача пула ставит задачу в тот же пул и ждёт | все работники ждут друг друга | отдельный пул или выполнение на месте |
| бесконечная очередь перед пулом | рост памяти и задержки | ограниченная очередь и отказ |
| микрозадачи по одной | передача дороже работы | пачки |

## Связанные материалы

- [03 · Отмена и сроки](../03-cancellation/overview.ru.md)
- [Go: горутины и каналы](../../../golang/modules/09-goroutines-and-channels/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
