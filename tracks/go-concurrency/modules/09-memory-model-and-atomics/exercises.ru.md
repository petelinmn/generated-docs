---
title: "Упражнения: 09 · Модель памяти и атомарные операции"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 09-memory-model-and-atomics
part: 3
tags: [go, memory-model, atomic, happens-before, lock-free]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Модель памяти и атомарные операции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Наибольшая цена

**Задача:** `raise(most, value)` поднимает максимум, не используя мьютекс.

<details>
<summary>Подсказка</summary>


Цикл: прочитать, сравнить, обменять.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
	"sync/atomic"
)

func raise(most *atomic.Int64, value int64) {
	for {
		current := most.Load()
		if value <= current || most.CompareAndSwap(current, value) {
			return
		}
	}
}

func main() {
	var most atomic.Int64
	var wg sync.WaitGroup
	for price := range int64(1000) {
		wg.Go(func() { raise(&most, price) })
	}
	wg.Wait()
	fmt.Println(most.Load())
}
```

```text
999
```


</details>

## 2. Предохранитель

**Задача:** после трёх неудач подряд вызовы запрещены на 10 секунд. Проверка `Allow` не должна блокировать.

<details>
<summary>Подсказка</summary>


Момент открытия храните числом в `atomic.Int64`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync/atomic"
	"time"
)

// Breaker lets calls through until there have been too many failures in a row.
type Breaker struct {
	failures  atomic.Int64
	openUntil atomic.Int64 // Unix nanoseconds
	limit     int64
	pause     time.Duration
}

func (b *Breaker) Allow(now time.Time) bool { return now.UnixNano() >= b.openUntil.Load() }

func (b *Breaker) Report(now time.Time, ok bool) {
	if ok {
		b.failures.Store(0)
		return
	}
	if b.failures.Add(1) >= b.limit {
		b.openUntil.Store(now.Add(b.pause).UnixNano())
		b.failures.Store(0)
	}
}

func main() {
	now := time.Date(2027, 1, 1, 12, 0, 0, 0, time.UTC)
	b := &Breaker{limit: 3, pause: 10 * time.Second}
	for range 3 {
		b.Report(now, false)
	}
	fmt.Println(b.Allow(now), b.Allow(now.Add(10*time.Second)))
}
```

```text
false true
```

Счётчик и момент обновляются не вместе: при одновременных отчётах порог может сработать чуть раньше или позже. Для предохранителя это допустимо; для денег — нет.


</details>

## 3. Настройки без перезапуска

**Задача:** настройки перечитываются в фоне; ошибка чтения не портит действующие.

<details>
<summary>Подсказка</summary>


`atomic.Pointer` и замена только при успехе.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
	"sync/atomic"
	"time"
)

type Config struct{ Limit int }

type Live struct{ value atomic.Pointer[Config] }

func (l *Live) Get() *Config { return l.value.Load() }

func (l *Live) Watch(ctx context.Context, every time.Duration, load func() (*Config, error)) {
	for {
		if next, err := load(); err == nil { // on an error the old settings stay
			l.value.Store(next)
		}
		select {
		case <-time.After(every):
		case <-ctx.Done():
			return
		}
	}
}

func main() {
	live := &Live{}
	live.value.Store(&Config{Limit: 1})
	ctx, cancel := context.WithCancel(context.Background())
	done := make(chan struct{})
	version := 1
	go func() {
		defer close(done)
		live.Watch(ctx, time.Millisecond, func() (*Config, error) {
			if version++; version > 3 {
				return nil, fmt.Errorf("the file is broken")
			}
			return &Config{Limit: version}, nil
		})
	}()
	time.Sleep(50 * time.Millisecond)
	cancel()
	<-done
	fmt.Println(live.Get().Limit)
}
```

```text
3
```


</details>

## 4. Докажите видимость

**Задача:** передайте строку из горутины через закрытие канала и перечислите связи «происходит раньше».

<details>
<summary>Подсказка</summary>


Закрытие раньше получения, которое его увидело.


</details>

<details>
<summary>Решение</summary>


```go
package main

import "fmt"

func main() {
	var message string
	sent := make(chan struct{})
	go func() {
		message = "order accepted" // 1
		close(sent)                // 2: closing happens before the receive that sees it
	}()
	<-sent               // 3
	fmt.Println(message) // 4
}
```

```text
order accepted
```

1 раньше 2 (порядок в горутине), 2 раньше 3 (правило закрытия), 3 раньше 4. Следовательно, запись раньше чтения.


</details>
