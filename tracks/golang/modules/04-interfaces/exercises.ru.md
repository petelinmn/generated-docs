---
title: "Упражнения: 04 · Интерфейсы"
lang: ru
track: golang
kind: module
doc: exercises
slug: 04-interfaces
part: 1
tags: [golang, interfaces, embedding, type-switch, polymorphism]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 04 · Интерфейсы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сортировка по Stringer

**Задача:** отсортируйте значения `fmt.Stringer` по строковому представлению.

**Ожидаемый результат:** `[v1 v2 v3]`.

<details><summary>Подсказка</summary>

`slices.SortFunc` и `strings.Compare`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"slices"
	"strconv"
	"strings"
)

type version int

func (v version) String() string { return "v" + strconv.Itoa(int(v)) }

func main() {
	list := []fmt.Stringer{version(3), version(1), version(2)}
	slices.SortFunc(list, func(a, b fmt.Stringer) int { return strings.Compare(a.String(), b.String()) })
	fmt.Println(list)
}
```

```text
[v1 v2 v3]
```

</details>

## 2. Счётчик байтов

**Задача:** сделайте `io.Writer`, считающий записанные байты, и передайте его в `fmt.Fprintf`.

**Ожидаемый результат:** `11`.

<details><summary>Подсказка</summary>

Получатель-указатель; `Write` возвращает `len(p)`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

type counter struct{ n int }

func (c *counter) Write(p []byte) (int, error) {
	c.n += len(p)
	return len(p), nil
}

func main() {
	var c counter
	fmt.Fprintf(&c, "hello %s", "world")
	fmt.Println(c.n)
}
```

```text
11
```

</details>

## 3. Необязательная возможность

**Задача:** функция `shutdown` вызывает `Close()`, если значение его имеет.

**Ожидаемый результат:** `closed db`, `nothing to close`.

<details><summary>Подсказка</summary>

Утверждение типа к `interface{ Close() error }`.

</details>

<details><summary>Решение</summary>

```go
package main

import "fmt"

type db struct{}

func (db) Close() error { fmt.Println("closed db"); return nil }

type cache struct{}

func shutdown(v any) {
	if c, ok := v.(interface{ Close() error }); ok {
		if err := c.Close(); err != nil {
			fmt.Println(err)
		}
		return
	}
	fmt.Println("nothing to close")
}

func main() {
	shutdown(db{})
	shutdown(cache{})
}
```

```text
closed db
nothing to close
```

</details>
