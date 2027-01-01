---
title: "Упражнения: 10 · Отладка"
lang: ru
track: go-concurrency
kind: module
doc: exercises
slug: 10-debugging
part: 3
tags: [go, debugging, pprof, deadlock, execution-trace]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 10 · Отладка

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Проверка на утечку

**Задача:** функция `leaked(name)` сообщает, есть ли функция в стеках утёкших горутин.

<details>
<summary>Подсказка</summary>


Запишите профиль в `bytes.Buffer` с уровнем 1.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"bytes"
	"fmt"
	"runtime/pprof"
	"strings"
	"time"
)

// leaked tells whether a function is in the stacks of leaked goroutines.
func leaked(function string) bool {
	var text bytes.Buffer
	pprof.Lookup("goroutineleak").WriteTo(&text, 1)
	return strings.Contains(text.String(), function)
}

func refresh(in chan int) { <-in }
func healthy(stop chan int) { <-stop }

func main() {
	stop := make(chan int)
	go healthy(stop)
	go refresh(make(chan int)) // nobody has the other end
	time.Sleep(10 * time.Millisecond)
	fmt.Println("refresh:", leaked("main.refresh"), "healthy:", leaked("main.healthy"))
	close(stop)
}
```

```text
refresh: true healthy: false
```


</details>

## 2. Сторож долгой работы

**Задача:** если функция выполняется дольше предела, сохраните стеки всех горутин, но не прерывайте её.

<details>
<summary>Подсказка</summary>


Канал завершения и `time.After`.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"bytes"
	"fmt"
	"runtime/pprof"
	"strings"
	"time"
)

// guard runs fn and gives the stacks of all goroutines if it takes too long.
func guard(limit time.Duration, fn func(), onStuck func(stacks string)) {
	done := make(chan struct{})
	go func() {
		defer close(done)
		fn()
	}()
	select {
	case <-done:
	case <-time.After(limit):
		var text bytes.Buffer
		pprof.Lookup("goroutine").WriteTo(&text, 2)
		onStuck(text.String())
		<-done // the work itself is not interrupted
	}
}

func slowReport() { time.Sleep(50 * time.Millisecond) }

func main() {
	guard(10*time.Millisecond, slowReport, func(stacks string) {
		fmt.Println("stuck in slowReport:", strings.Contains(stacks, "main.slowReport"))
	})
	guard(time.Second, func() {}, func(string) { fmt.Println("never") })
	fmt.Println("done")
}
```

```text
stuck in slowReport: true
done
```


</details>

## 3. Горутины по магазинам

**Задача:** посчитайте, сколько горутин занято каждым магазином.

<details>
<summary>Подсказка</summary>


Метки видны в заголовках стеков на уровне 2.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"bytes"
	"context"
	"fmt"
	"regexp"
	"runtime/pprof"
	"time"
)

func main() {
	stop := make(chan struct{})
	for shop, workers := range map[string]int{"Riga": 2, "Oslo": 5} {
		pprof.Do(context.Background(), pprof.Labels("shop", shop), func(context.Context) {
			for range workers {
				go func() { <-stop }()
			}
		})
	}
	time.Sleep(10 * time.Millisecond)
	var text bytes.Buffer
	pprof.Lookup("goroutine").WriteTo(&text, 2)
	count := map[string]int{}
	for _, m := range regexp.MustCompile(`\{shop: (\w+)\}`).FindAllStringSubmatch(text.String(), -1) {
		count[m[1]]++
	}
	fmt.Println(count)
	close(stop)
}
```

```text
map[Oslo:5 Riga:2]
```


</details>

## 4. Разорвать круг

**Задача:** исправьте `sell` и `report` из базовой теории.

<details>
<summary>Подсказка</summary>


Единый порядок захвата.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"sync"
	"time"
)

var orders, stock sync.Mutex

func sell() {
	orders.Lock()
	defer orders.Unlock()
	time.Sleep(time.Millisecond)
	stock.Lock()
	defer stock.Unlock()
}

func report() {
	orders.Lock() // the same order as in sell
	defer orders.Unlock()
	stock.Lock()
	defer stock.Unlock()
}

func main() {
	var wg sync.WaitGroup
	for range 50 {
		wg.Go(sell)
		wg.Go(report)
	}
	wg.Wait()
	fmt.Println("finished")
}
```

```text
finished
```


</details>
