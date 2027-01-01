---
title: "Упражнения: 03 · Отмена и сроки"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 03-cancellation
part: 1
tags: [go, context, cancellation, timeouts]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Отмена и сроки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Сон с отменой

**Задача:** `sleep(ctx, d)` ждёт указанное время или возвращает причину отмены.

<details>
<summary>Подсказка</summary>


`time.NewTimer` и `select`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
	"time"
)

func sleep(ctx context.Context, d time.Duration) error {
	timer := time.NewTimer(d)
	defer timer.Stop()
	select {
	case <-timer.C:
		return nil
	case <-ctx.Done():
		return context.Cause(ctx)
	}
}

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	fmt.Println(sleep(ctx, time.Millisecond), sleep(ctx, time.Minute))
}
```

```text
<nil> context deadline exceeded
```


</details>

## 2. Повторы с растущей паузой

**Задача:** `retry` вызывает функцию до N раз с паузами 1, 2, 4…, прекращает ждать при отмене и сохраняет последнюю ошибку.

<details>
<summary>Подсказка</summary>


`pause << i` удваивает паузу; `errors.Join` объединяет две ошибки.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"
)

func retry(ctx context.Context, attempts int, pause time.Duration, fn func(context.Context) error) error {
	var err error
	for i := range attempts {
		if err = fn(ctx); err == nil {
			return nil
		}
		if i == attempts-1 {
			break
		}
		select {
		case <-time.After(pause << i): // 1, 2, 4 ... pauses
		case <-ctx.Done():
			return errors.Join(context.Cause(ctx), err)
		}
	}
	return fmt.Errorf("after %d attempts: %w", attempts, err)
}

func main() {
	calls := 0
	flaky := func(context.Context) error {
		if calls++; calls < 3 {
			return errors.New("busy")
		}
		return nil
	}
	fmt.Println(retry(context.Background(), 5, time.Millisecond, flaky), calls)

	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Millisecond)
	defer cancel()
	always := func(context.Context) error { return errors.New("no connection") }
	fmt.Println(retry(ctx, 100, 15*time.Millisecond, always))
}
```

```text
<nil> 3
context deadline exceeded
no connection
```

В рабочем коде к паузе добавляют случайную часть, чтобы клиенты не повторяли запросы одновременно.


</details>

## 3. Первый ответ и отмена остальных

**Задача:** верните имя ответившего первым магазина и остановите ожидание остальных.

<details>
<summary>Подсказка</summary>


Свой дочерний контекст и `defer cancel()`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
	"runtime"
	"time"
)

func fastest(ctx context.Context, shops map[string]time.Duration) (string, error) {
	ctx, cancel := context.WithCancel(ctx)
	defer cancel() // the losers stop at once
	answers := make(chan string, len(shops))
	for name, delay := range shops {
		go func() {
			select {
			case <-time.After(delay):
				answers <- name
			case <-ctx.Done():
			}
		}()
	}
	select {
	case name := <-answers:
		return name, nil
	case <-ctx.Done():
		return "", ctx.Err()
	}
}

func main() {
	before := runtime.NumGoroutine()
	fmt.Println(fastest(context.Background(), map[string]time.Duration{"near": 5 * time.Millisecond, "far": time.Hour}))
	time.Sleep(10 * time.Millisecond)
	fmt.Println("left:", runtime.NumGoroutine()-before)
}
```

```text
near <nil>
left: 0
```


</details>

## 4. Два источника отмены

**Задача:** контекст, который отменяется, когда отменён запрос **или** сервис останавливается. Причина сохраняется.

<details>
<summary>Подсказка</summary>


`WithCancelCause` от первого и `AfterFunc` на втором.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
)

// merge is cancelled when either of the contexts is.
func merge(a, b context.Context) (context.Context, context.CancelFunc) {
	ctx, cancel := context.WithCancelCause(a)
	stop := context.AfterFunc(b, func() { cancel(context.Cause(b)) })
	return ctx, func() {
		stop()
		cancel(context.Canceled)
	}
}

func main() {
	request := context.Background()
	shutdown, turnOff := context.WithCancelCause(context.Background())
	ctx, cancel := merge(request, shutdown)
	defer cancel()
	turnOff(fmt.Errorf("the service is stopping"))
	<-ctx.Done()
	fmt.Println(context.Cause(ctx))
}
```

```text
the service is stopping
```


</details>
