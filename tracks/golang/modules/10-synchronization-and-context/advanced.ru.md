---
title: "10 · Синхронизация и context: продвинутая теория"
lang: ru
track: golang
kind: module
doc: advanced
slug: 10-synchronization-and-context
part: 2
tags: [golang, mutex, atomic, context, synchronization]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-08
---

# 10 · Синхронизация и context: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Дерево контекстов

```go
package main

import (
	"context"
	"fmt"
	"time"
)

func main() {
	parent, cancelParent := context.WithCancel(context.Background())
	child, cancelChild := context.WithTimeout(parent, time.Hour)
	defer cancelChild()
	sibling, cancelSibling := context.WithCancel(parent)

	cancelSibling()
	fmt.Println("parent:", parent.Err(), "| child:", child.Err(), "| sibling:", sibling.Err())
	cancelParent() // cancellation flows downwards only
	fmt.Println("parent:", parent.Err(), "| child:", child.Err())
}
```

```text
parent: <nil> | child: <nil> | sibling: context canceled
parent: context canceled | child: context canceled
```

## Причины, значения и AfterFunc

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var errShutdown = errors.New("server is shutting down")

type key struct{} // an unexported type prevents key collisions

func main() {
	base := context.WithValue(context.Background(), key{}, "request-42")
	ctx, cancel := context.WithCancelCause(base)

	stop := context.AfterFunc(ctx, func() { fmt.Println("after func: closing resources") })
	defer stop()
	detached := context.WithoutCancel(ctx) // keeps values, ignores cancellation

	cancel(errShutdown)
	time.Sleep(10 * time.Millisecond)

	fmt.Println("err:", ctx.Err())
	fmt.Println("cause:", context.Cause(ctx))
	fmt.Println("detached:", detached.Err(), detached.Value(key{}))
}
```

```text
after func: closing resources
err: context canceled
cause: server is shutting down
detached: <nil> request-42
```

Значения контекста — для данных, сопровождающих запрос (идентификатор трассировки, пользователь), а не для необязательных параметров функций.

## Однократная инициализация

```go
package main

import (
	"fmt"
	"sync"
)

var config = sync.OnceValue(func() string {
	fmt.Println("loading configuration")
	return "debug=false"
})

func main() {
	var wg sync.WaitGroup
	for range 5 {
		wg.Go(func() { config() })
	}
	wg.Wait()
	fmt.Println(config())
}
```

```text
loading configuration
debug=false
```

Есть также `sync.Once`, `sync.OnceFunc` и `sync.OnceValues`. Если функция паникует, повторные вызовы `OnceValue` паникуют тоже.

## Атомики

```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

type Settings struct{ Limit int }

func main() {
	var requests atomic.Int64
	var current atomic.Pointer[Settings]
	current.Store(&Settings{Limit: 10})

	var wg sync.WaitGroup
	for range 1000 {
		wg.Go(func() {
			requests.Add(1)
			_ = current.Load().Limit // readers see a whole old or new value
		})
	}
	wg.Go(func() { current.Store(&Settings{Limit: 20}) })
	wg.Wait()
	fmt.Println(requests.Load(), current.Load().Limit)
}
```

```text
1000 20
```

Атомик защищает одно значение. Если инвариант связывает несколько полей, нужен мьютекс или атомарная замена всей структуры, как здесь с `Settings`.

## errgroup

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"golang.org/x/sync/errgroup"
)

func fetch(ctx context.Context, name string, d time.Duration, fail bool) error {
	select {
	case <-time.After(d):
	case <-ctx.Done():
		fmt.Println(name, "stopped early")
		return ctx.Err()
	}
	if fail {
		return errors.New(name + " failed")
	}
	fmt.Println(name, "done")
	return nil
}

func main() {
	group, ctx := errgroup.WithContext(context.Background())
	group.Go(func() error { return fetch(ctx, "users", 10*time.Millisecond, false) })
	group.Go(func() error { return fetch(ctx, "orders", 50*time.Millisecond, true) })
	group.Go(func() error { return fetch(ctx, "reports", 5*time.Second, false) })
	fmt.Println("first error:", group.Wait())
}
```

```console
$ go run .
users done
reports stopped early
first error: orders failed
```

Первая ошибка отменяет общий контекст, остальные задачи прекращают работу, `Wait` возвращает эту ошибку. `group.SetLimit(n)` ограничивает параллелизм. Пакет находится вне стандартной библиотеки: `golang.org/x/sync`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Горутины и каналы](../../modules/09-goroutines-and-channels/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Примитивы синхронизации в C#](../../../csharp/modules/18a-synchronization-primitives/overview.ru.md)
- [Конкурентность в Python](../../../python/modules/15-concurrency/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [sync package](https://pkg.go.dev/sync)
- [sync/atomic](https://pkg.go.dev/sync/atomic)
- [context package](https://pkg.go.dev/context)
- [Context blog](https://go.dev/blog/context)
- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Race detector](https://go.dev/doc/articles/race_detector)
