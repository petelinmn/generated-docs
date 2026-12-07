---
title: "Упражнения: 16 · Планировщик и модель памяти"
lang: ru
track: golang
kind: module
doc: exercises
slug: 16-scheduler-and-memory-model
part: 3
tags: [golang, scheduler, memory-model, concurrency, data-race]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 16 · Планировщик и модель памяти

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Результаты по порядку

**Задача:** запустите горутину на каждое число и верните квадраты в исходном порядке без мьютекса.

**Ожидаемый результат:** `[1 4 9 16]`.

<details><summary>Подсказка</summary>

Каждая пишет в свой элемент заранее созданного среза.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"sync"
)

func main() {
	in := []int{1, 2, 3, 4}
	out := make([]int, len(in))
	var wg sync.WaitGroup
	for i, v := range in {
		wg.Go(func() { out[i] = v * v })
	}
	wg.Wait()
	fmt.Println(out)
}
```

```text
[1 4 9 16]
```

</details>

## 2. Передача хода

**Задача:** две горутины печатают `ping` и `pong` строго по очереди по три раза.

**Ожидаемый результат:** Шесть строк.

<details><summary>Подсказка</summary>

Два небуферизованных канала.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

func main() {
	ping, pong := make(chan struct{}), make(chan struct{})
	done := make(chan struct{})
	go func() {
		for range 3 {
			<-ping
			fmt.Println("ping")
			pong <- struct{}{}
		}
	}()
	go func() {
		defer close(done)
		for range 3 {
			ping <- struct{}{}
			<-pong
			fmt.Println("pong")
		}
	}()
	<-done
}
```

```text
ping
pong
ping
pong
ping
pong
```

</details>

## 3. Снимок конфигурации

**Задача:** читатели получают настройки без блокировок, писатель заменяет их целиком.

**Ожидаемый результат:** `v1`, затем `v2`.

<details><summary>Подсказка</summary>

`atomic.Pointer`; опубликованную структуру не меняют.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"sync/atomic"
)

type Settings struct{ Version string }

func main() {
	var current atomic.Pointer[Settings]
	current.Store(&Settings{Version: "v1"})
	old := current.Load()
	fmt.Println(old.Version)

	current.Store(&Settings{Version: "v2"})
	fmt.Println(current.Load().Version)
}
```

```text
v1
v2
```

</details>
