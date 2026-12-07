---
title: "Exercises: 19 · Design and idioms"
lang: en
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

# Exercises: 19 · Design and idioms

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A clock as a dependency

**Task:** make a `greeting` function testable without the real clock.

**Expected result:** `morning evening`.

<details><summary>Hint</summary>

Pass a `func() time.Time`.

</details>

<details><summary>Solution</summary>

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

## 2. An interface decorator

**Task:** add retries to a `Fetcher` without changing its implementation.

**Expected result:** `data <nil> 3`.

<details><summary>Hint</summary>

A type that holds a `Fetcher` and is one itself.

</details>

<details><summary>Solution</summary>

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

## 3. Fix the API

**Task:** a type leaks its internal slice; make outside changes harmless.

**Expected result:** `[a b]`.

<details><summary>Hint</summary>

`slices.Clone` on the way in and out.

</details>

<details><summary>Solution</summary>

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
