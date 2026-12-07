---
title: "Упражнения: 19 · Проектирование и идиомы"
lang: ru
track: golang
kind: module
doc: exercises
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 19 · Проектирование и идиомы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Часы как зависимость

**Задача:** функция `greeting` должна тестироваться без настоящего времени.

**Ожидаемый результат:** `morning evening`.

<details><summary>Подсказка</summary>

Передайте `func() time.Time`.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"time"
)

func greeting(now func() time.Time) string {
	if now().Hour() < 12 {
		return "morning"
	}
	return "evening"
}

func at(hour int) func() time.Time {
	return func() time.Time { return time.Date(2026, 1, 1, hour, 0, 0, 0, time.UTC) }
}

func main() {
	fmt.Println(greeting(at(9)), greeting(at(20)))
}
```

```text
morning evening
```

</details>

## 2. Декоратор интерфейса

**Задача:** добавьте повтор вызова к `Fetcher`, не меняя его реализацию.

**Ожидаемый результат:** `data <nil> 3`.

<details><summary>Подсказка</summary>

Тип, который содержит `Fetcher` и сам им является.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"errors"
	"fmt"
)

type Fetcher interface{ Fetch() (string, error) }

type flaky struct{ calls int }

func (f *flaky) Fetch() (string, error) {
	f.calls++
	if f.calls < 3 {
		return "", errors.New("temporary")
	}
	return "data", nil
}

type retrying struct {
	next     Fetcher
	attempts int
}

func (r retrying) Fetch() (value string, err error) {
	for range r.attempts {
		if value, err = r.next.Fetch(); err == nil {
			break
		}
	}
	return value, err
}

func main() {
	source := &flaky{}
	var f Fetcher = retrying{next: source, attempts: 5}
	v, err := f.Fetch()
	fmt.Println(v, err, source.calls)
}
```

```text
data <nil> 3
```

</details>

## 3. Исправить API

**Задача:** тип отдаёт наружу внутренний срез; сделайте так, чтобы изменения снаружи не влияли.

**Ожидаемый результат:** `[a b]`.

<details><summary>Подсказка</summary>

`slices.Clone` на входе и выходе.

</details>

<details><summary>Решение</summary>

```go
package main

import (
	"fmt"
	"slices"
)

type Tags struct{ items []string }

func NewTags(items []string) *Tags { return &Tags{items: slices.Clone(items)} }

func (t *Tags) Items() []string { return slices.Clone(t.items) }

func main() {
	input := []string{"a", "b"}
	tags := NewTags(input)
	input[0] = "x"
	tags.Items()[1] = "y"
	fmt.Println(tags.Items())
}
```

```text
[a b]
```

</details>
