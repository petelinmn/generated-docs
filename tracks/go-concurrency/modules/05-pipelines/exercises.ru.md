---
title: "Упражнения: 05 · Конвейеры"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 05-pipelines
part: 2
tags: [go, pipeline, fan-out, fan-in]
versions: "Go 1.27, golang.org/x/sync"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Конвейеры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Этап-фильтр

**Задача:** обобщённый этап `filter` пропускает дальше только подходящие значения.

<details>
<summary>Подсказка</summary>


Параметр — функция `func(T) bool`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import "fmt"

func filter[T any](in <-chan T, keep func(T) bool) <-chan T {
	out := make(chan T)
	go func() {
		defer close(out)
		for value := range in {
			if keep(value) {
				out <- value
			}
		}
	}()
	return out
}

func main() {
	in := make(chan int)
	go func() {
		defer close(in)
		for _, price := range []int{50, 700, 250} {
			in <- price
		}
	}()
	for price := range filter(in, func(p int) bool { return p > 100 }) {
		fmt.Println(price)
	}
}
```

```text
700
250
```


</details>

## 2. Взять первые N

**Задача:** `take` возвращает первые N значений бесконечного потока; источник после этого останавливается.

<details>
<summary>Подсказка</summary>


Вызывающий отменяет контекст, источник его проверяет.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
)

func take[T any](ctx context.Context, in <-chan T, n int) []T {
	var out []T
	for len(out) < n {
		select {
		case value, ok := <-in:
			if !ok {
				return out
			}
			out = append(out, value)
		case <-ctx.Done():
			return out
		}
	}
	return out
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	in, stopped := make(chan int), make(chan bool)
	go func() {
		defer close(stopped)
		for i := 0; ; i++ {
			select {
			case in <- i:
			case <-ctx.Done():
				return
			}
		}
	}()
	fmt.Println(take(ctx, in, 3))
	cancel()
	<-stopped
	fmt.Println("the source has stopped")
}
```

```text
[0 1 2]
the source has stopped
```


</details>

## 3. Порядок внутри заказа

**Задача:** события разных заказов обрабатываются параллельно, одного заказа — строго по порядку.

<details>
<summary>Подсказка</summary>


Хеш номера заказа выбирает канал.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"hash/fnv"
	"sync"
)

type Event struct {
	Order  string
	Status string
}

func main() {
	const workers = 3
	lanes := make([]chan Event, workers)
	var mu sync.Mutex
	history := map[string][]string{}
	var wg sync.WaitGroup
	for i := range lanes {
		lanes[i] = make(chan Event, 4)
		wg.Go(func() {
			for event := range lanes[i] {
				mu.Lock()
				history[event.Order] = append(history[event.Order], event.Status)
				mu.Unlock()
			}
		})
	}
	for _, status := range []string{"new", "paid", "sent"} {
		for _, order := range []string{"A", "B", "C", "D"} {
			h := fnv.New32a()
			h.Write([]byte(order))
			lanes[h.Sum32()%workers] <- Event{order, status} // one order, one lane
		}
	}
	for _, lane := range lanes {
		close(lane)
	}
	wg.Wait()
	fmt.Println(history)
}
```

```text
map[A:[new paid sent] B:[new paid sent] C:[new paid sent] D:[new paid sent]]
```


</details>

## 4. Ошибка вместе со значением

**Задача:** разберите строки; плохие не останавливают поток, но попадают в отчёт с номером строки.

<details>
<summary>Подсказка</summary>


Тип `Result[T]` со значением и ошибкой.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"errors"
	"fmt"
	"strconv"
)

type Result[T any] struct {
	Value T
	Err   error
}

func parse(lines []string) <-chan Result[int] {
	out := make(chan Result[int])
	go func() {
		defer close(out)
		for i, line := range lines {
			value, err := strconv.Atoi(line)
			if err != nil {
				err = fmt.Errorf("line %d: %w", i+1, err)
			}
			out <- Result[int]{value, err}
		}
	}()
	return out
}

func main() {
	total, bad := 0, []error{}
	for r := range parse([]string{"250", "x", "700", ""}) {
		if r.Err != nil {
			bad = append(bad, r.Err)
			continue
		}
		total += r.Value
	}
	fmt.Println("total:", total)
	fmt.Println(errors.Join(bad...))
}
```

```text
total: 950
line 2: strconv.Atoi: parsing "x": invalid syntax
line 4: strconv.Atoi: parsing "": invalid syntax
```


</details>
