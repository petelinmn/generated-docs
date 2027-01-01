---
title: "03 · Отмена и сроки: продвинутая теория"
lang: ru
track: go-concurrency
kind: module
doc: advanced
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 03 · Отмена и сроки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Причина отмены

```go
package main

import (
	"context"
	"errors"
	"fmt"
)

var errClientLeft = errors.New("the client closed the page")

func main() {
	ctx, cancel := context.WithCancelCause(context.Background())
	cancel(errClientLeft)
	cancel(errors.New("the second cause is ignored"))

	fmt.Println(ctx.Err())
	fmt.Println(context.Cause(ctx))
	child, stop := context.WithCancel(ctx)
	defer stop()
	fmt.Println(errors.Is(context.Cause(child), errClientLeft))
}
```

```text
context canceled
the client closed the page
true
```

`ctx.Err()` отвечает только «отменён» или «истёк срок». `context.Cause` возвращает настоящую причину, и потомки её тоже видят. Засчитывается первая. Для сроков есть `WithTimeoutCause` и `WithDeadlineCause`.

## Сделать отменяемым то, что не умеет

```go
package main

import (
	"context"
	"fmt"
	"io"
	"net"
	"time"
)

// read makes a blocking read cancellable: the connection knows nothing about ctx.
func read(ctx context.Context, conn net.Conn) error {
	stop := context.AfterFunc(ctx, func() { conn.SetReadDeadline(time.Now()) })
	defer stop()
	_, err := io.ReadAll(conn)
	if ctx.Err() != nil {
		return context.Cause(ctx)
	}
	return err
}

func main() {
	silent, other := net.Pipe()
	defer other.Close()
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	fmt.Println(read(ctx, silent))
}
```

```text
context deadline exceeded
```

`context.AfterFunc` выполнит функцию в своей горутине, когда контекст отменят. Здесь она обрывает блокирующее чтение через срок соединения. `stop` снимает подписку, если работа закончилась раньше. Так же будят `sync.Cond` и закрывают файлы.

## Работа, которую нельзя бросить

```go
package main

import (
	"context"
	"fmt"
	"sync"
	"time"
)

type traceKey struct{}

func main() {
	request, cancel := context.WithCancel(context.WithValue(context.Background(), traceKey{}, "trace-7"))
	var wg sync.WaitGroup
	wg.Go(func() { // the audit must be written even if the client has left
		ctx, stop := context.WithTimeout(context.WithoutCancel(request), time.Second)
		defer stop()
		time.Sleep(20 * time.Millisecond)
		fmt.Println("audit:", ctx.Value(traceKey{}), ctx.Err())
	})
	cancel()
	fmt.Println("request:", request.Err())
	wg.Wait()
}
```

```text
request: context canceled
audit: trace-7 <nil>
```

`context.WithoutCancel` сохраняет значения (номер трассировки, пользователя), но не отмену и не срок. Обязательно добавьте свой срок: иначе такая работа может длиться вечно. Если результат терять нельзя совсем, фоновой горутины мало — нужна очередь.

## Бюджет времени

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

var errNoTime = errors.New("not enough time to start")

// withReserve leaves part of the time for the caller's own work.
func withReserve(ctx context.Context, reserve, minimum time.Duration) (context.Context, context.CancelFunc, error) {
	deadline, ok := ctx.Deadline()
	if !ok {
		ctx, cancel := context.WithCancel(ctx)
		return ctx, cancel, nil
	}
	if time.Until(deadline)-reserve < minimum {
		return nil, nil, errNoTime
	}
	ctx, cancel := context.WithDeadline(ctx, deadline.Add(-reserve))
	return ctx, cancel, nil
}

func main() {
	for _, limit := range []time.Duration{200 * time.Millisecond, 60 * time.Millisecond} {
		ctx, cancel := context.WithTimeout(context.Background(), limit)
		call, stop, err := withReserve(ctx, 50*time.Millisecond, 20*time.Millisecond)
		if err != nil {
			fmt.Println(limit, err)
		} else {
			deadline, _ := call.Deadline()
			fmt.Println(limit, "the call gets", time.Until(deadline).Round(10*time.Millisecond))
			stop()
		}
		cancel()
	}
}
```

```text
200ms the call gets 150ms
60ms not enough time to start
```

Если на ответ осталось 10 мс, начинать вызов на 50 мс бессмысленно: он только нагрузит соседний сервис. Сверху вниз срок уменьшается, на каждом уровне остаётся запас на обработку ответа или запасной вариант.

Сроки между сервисами передаёт gRPC; для HTTP срок передают заголовком сами.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| таймаут у каждого вызова, общего нет | сумма превышает ожидание клиента | общий срок сверху |
| `ctx` запроса в фоновой горутине | работа оборвётся после ответа | `WithoutCancel` и свой срок |
| ошибка отмены записана как сбой | ложные тревоги | отличать `context.Canceled` |
| `cancel` в цикле через `defer` | освобождение только в конце функции | вынести шаг в функцию |

## Связанные материалы

- [02 · Паттерны каналов](../02-channel-patterns/overview.ru.md)
- [Go: синхронизация и контекст](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Go: пул и контекст в базе данных](../../../go-databases/modules/03-pool-and-context/overview.ru.md)

## Источники

- [context.Cause](https://pkg.go.dev/context#Cause)
- [context.AfterFunc](https://pkg.go.dev/context#AfterFunc)
- [context.WithoutCancel](https://pkg.go.dev/context#WithoutCancel)
