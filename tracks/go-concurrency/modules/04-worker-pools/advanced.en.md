---
title: "04 · Worker pools and bounded parallelism: advanced"
lang: en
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

# 04 · Worker pools and bounded parallelism: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## An error of a task or an error of the group

`errgroup` stops everything on the first error. For sending emails this is wrong: one bad name must not cancel the others.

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

The error is written next to the result of the task, the group gets `nil`. At the end everything that failed is visible. Every goroutine writes to its own element of the slice, so no lock is needed.

## What size of a pool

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

- **Tasks wait** (the network, a database): the limit is set by the one who is waited for: a connection pool, a quota of a service. Cores have nothing to do with it.
- **Tasks compute**: more than `runtime.GOMAXPROCS(0)` at once makes no sense.

An estimate by Little's law: the needed number of workers ≈ tasks per second × the duration of a task. 200 orders/s of 50 ms each is 10 workers, 15 with a reserve. Then it is measured under load.

## A pool that lives together with the service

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

- `Submit` waits for a place no longer than the context: an overflow is visible to the caller.
- `Close` first forbids new tasks, then waits for those who are already writing to the channel, and only then closes it. Otherwise `send on closed channel`.
- A panic of a task is caught: the worker goes on.

Such a pool is needed when workers have expensive state or the stream of tasks is constant. In other cases a semaphore is enough.

## Tasks of different weight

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

`semaphore.Weighted` gives out not places but units: megabytes, connections. The queue is fair: small requests do not overtake a large one so that it does not wait forever. A request larger than the whole capacity waits until the context is cancelled.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a limit per request and no common one | 100 requests × 10 = 1000 connections | one semaphore per resource |
| a task of a pool puts a task into the same pool and waits | all workers wait for each other | a separate pool or doing it in place |
| an endless queue before a pool | memory and delay grow | a limited queue and a refusal |
| microtasks one by one | passing costs more than the work | batches |

## Related materials

- [03 · Cancellation and deadlines](../03-cancellation/overview.en.md)
- [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [Go: the pool and the context in a database](../../../go-databases/modules/03-pool-and-context/overview.en.md)

## Sources

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [semaphore](https://pkg.go.dev/golang.org/x/sync/semaphore)
