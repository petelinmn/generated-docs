---
title: "Exercises: 07 · Testing"
lang: en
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

# Exercises: 07 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A palindrome test

**Task:** write a table test for an `IsPalindrome` that handles runes and case.

**Expected result:** All subtests pass.

<details><summary>Hint</summary>

`[]rune(strings.ToLower(s))` and `slices.Reverse`.

</details>

<details><summary>Solution</summary>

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

## 2. A fake clock

**Task:** test a time-dependent greeting by passing the clock in.

**Expected result:** The test passes regardless of the current time.

<details><summary>Hint</summary>

A `now func() time.Time` parameter.

</details>

<details><summary>Solution</summary>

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

## 3. Testing a periodic task

**Task:** with `synctest` check that a one-second ticker fired exactly 5 times in 5 seconds.

**Expected result:** `ticks: 5`.

<details><summary>Hint</summary>

`time.NewTicker`, `time.Sleep(5*time.Second)` and `synctest.Wait`.

</details>

<details><summary>Solution</summary>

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
