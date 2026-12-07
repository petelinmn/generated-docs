---
title: "Упражнения: 07 · Тестирование"
lang: ru
track: golang
kind: module
doc: exercises
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Упражнения: 07 · Тестирование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Тест на палиндром

**Задача:** напишите табличный тест функции `IsPalindrome`, учитывающей руны и регистр.

**Ожидаемый результат:** Все подтесты проходят.

<details><summary>Подсказка</summary>

`[]rune(strings.ToLower(s))` и `slices.Reverse`.

</details>

<details><summary>Решение</summary>

`solution_test.go`:

```go
package learn

import (
	"slices"
	"strings"
	"testing"
)

func IsPalindrome(s string) bool {
	r := []rune(strings.ToLower(s))
	reversed := slices.Clone(r)
	slices.Reverse(reversed)
	return slices.Equal(r, reversed)
}

func TestIsPalindrome(t *testing.T) {
	for input, want := range map[string]bool{"Anna": true, "été": true, "go": false} {
		t.Run(input, func(t *testing.T) {
			if got := IsPalindrome(input); got != want {
				t.Errorf("IsPalindrome(%q) = %t", input, got)
			}
		})
	}
}
```

```console
$ go test -count=1 -v
=== RUN   TestIsPalindrome
=== RUN   TestIsPalindrome/Anna
=== RUN   TestIsPalindrome/été
=== RUN   TestIsPalindrome/go
--- PASS: TestIsPalindrome (0.00s)
    --- PASS: TestIsPalindrome/Anna (0.00s)
    --- PASS: TestIsPalindrome/été (0.00s)
    --- PASS: TestIsPalindrome/go (0.00s)
PASS
ok      learn    0.450s
```

</details>

## 2. Подделка часов

**Задача:** проверьте функцию приветствия, зависящую от времени, передавая ей часы параметром.

**Ожидаемый результат:** Тест проходит и не зависит от текущего времени.

<details><summary>Подсказка</summary>

Параметр `now func() time.Time`.

</details>

<details><summary>Решение</summary>

`solution_test.go`:

```go
package learn

import (
	"testing"
	"time"
)

func Greeting(now func() time.Time) string {
	if now().Hour() < 12 {
		return "good morning"
	}
	return "hello"
}

func TestGreeting(t *testing.T) {
	at := func(hour int) func() time.Time {
		return func() time.Time { return time.Date(2026, 1, 1, hour, 0, 0, 0, time.UTC) }
	}
	if got := Greeting(at(9)); got != "good morning" {
		t.Error(got)
	}
	if got := Greeting(at(15)); got != "hello" {
		t.Error(got)
	}
}
```

```console
$ go test -count=1 -v
=== RUN   TestGreeting
--- PASS: TestGreeting (0.00s)
PASS
ok      learn    0.388s
```

</details>

## 3. Проверка периодической задачи

**Задача:** с помощью `synctest` проверьте, что тикер раз в секунду сработал ровно 5 раз за 5 секунд.

**Ожидаемый результат:** `ticks: 5`.

<details><summary>Подсказка</summary>

`time.NewTicker`, `time.Sleep(5*time.Second)` и `synctest.Wait`.

</details>

<details><summary>Решение</summary>

`solution_test.go`:

```go
package learn

import (
	"testing"
	"testing/synctest"
	"time"
)

func TestTicker(t *testing.T) {
	synctest.Test(t, func(t *testing.T) {
		ticker := time.NewTicker(time.Second)
		stop := make(chan struct{})
		ticks := 0
		go func() {
			for {
				select {
				case <-ticker.C:
					ticks++
				case <-stop:
					return
				}
			}
		}()
		time.Sleep(5 * time.Second)
		synctest.Wait()
		close(stop)
		ticker.Stop()
		t.Log("ticks:", ticks)
	})
}
```

```console
$ go test -count=1 -v
=== RUN   TestTicker
    solution_test.go:28: ticks: 5
--- PASS: TestTicker (0.00s)
PASS
ok      learn    0.421s
```

</details>
