---
title: "07 · Testing: basics"
lang: en
track: golang
kind: module
doc: basics
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-24
---

# 07 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

The code in the previous modules was checked by running it and reading the output. For a program that changes this is not enough: a repeatable way is needed to make sure edits broke nothing. In [module 05](../05-errors/basics.en.md) functions returned errors and tests check both the result and the error. The module shows the built-in Go tools: the `testing` package and the `go test` command. By the end of the module the reader can:

- write table tests with subtests and check errors via `errors.Is`;
- read a failure report and use `t.Helper`, `t.Error`, `t.Fatal`;
- prepare temporary resources with `t.TempDir`, `t.Setenv`, `t.Cleanup`;
- run a subset of tests, look at coverage and benchmarks.

## The model: a checklist that checks itself

A **test** is a function that calls the code under test with known inputs and compares the result with the expected one. An analogy: a pre-flight checklist that runs with one command and not by hand. In Go a test is a function `TestXxx(t *testing.T)` in a `*_test.go` file next to the code; no separate framework is needed. A **table test** is one loop over a table of cases: adding a case is one line. A **subtest** is `t.Run(name, ...)`: the name of a subtest can be selected with the `-run` flag. A **benchmark** measures time and memory allocations and **fuzzing** generates inputs by itself.

```mermaid
flowchart LR
  C["price.go"] --- T["price_test.go: TestXxx, BenchmarkXxx, FuzzXxx"]
  T -->|"go test"| R{"PASS / FAIL"}
  R -->|"-cover"| COV[coverage]
  R -->|"-bench"| B[ns/op, allocs/op]
  R -->|"-fuzz"| F[testdata/fuzz]
```

## A table test

`price.go`:

```go
package learn

import "errors"

var ErrNegative = errors.New("negative amount")

// Discount returns the price after a percentage discount.
func Discount(cents, percent int) (int, error) {
	if cents < 0 {
		return 0, ErrNegative
	}
	return cents - cents*percent/100, nil
}
```

`price_test.go`:

```go
package learn

import (
	"errors"
	"testing"
)

func TestDiscount(t *testing.T) {
	tests := []struct {
		name    string
		cents   int
		percent int
		want    int
		wantErr error
	}{
		{name: "no discount", cents: 100, percent: 0, want: 100},
		{name: "half", cents: 100, percent: 50, want: 50},
		{name: "negative", cents: -1, wantErr: ErrNegative},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			got, err := Discount(tt.cents, tt.percent)
			if !errors.Is(err, tt.wantErr) {
				t.Fatalf("error = %v, want %v", err, tt.wantErr)
			}
			if got != tt.want {
				t.Errorf("Discount(%d, %d) = %d, want %d", tt.cents, tt.percent, got, tt.want)
			}
		})
	}
}
```

```console
$ go test -count=1 -v
=== RUN   TestDiscount
=== RUN   TestDiscount/no_discount
=== RUN   TestDiscount/half
=== RUN   TestDiscount/negative
--- PASS: TestDiscount (0.00s)
    --- PASS: TestDiscount/no_discount (0.00s)
    --- PASS: TestDiscount/half (0.00s)
    --- PASS: TestDiscount/negative (0.00s)
PASS
ok      learn    0.423s
```

A test lives in the same package in a `*_test.go` file. Run a subset with `go test -run 'TestDiscount/half'`.

## Failures and helpers

`over_test.go`:

```go
package learn

import "testing"

func assertPrice(t *testing.T, cents, percent, want int) {
	t.Helper() // report the caller's line, not this one
	got, err := Discount(cents, percent)
	if err != nil {
		t.Fatal(err)
	}
	if got != want {
		t.Errorf("Discount(%d, %d) = %d, want %d", cents, percent, got, want)
	}
}

func TestDiscountOverHundred(t *testing.T) {
	assertPrice(t, 100, 150, 0)
}
```

```console
$ go test -count=1
--- FAIL: TestDiscountOverHundred (0.00s)
    over_test.go:17: Discount(100, 150) = -50, want 0
FAIL
exit status 1
FAIL    learn    0.437s
```

The test found a real bug: a discount above 100% yields a negative price. `t.Error` and `t.Errorf` mark failure and continue; `t.Fatal` and `t.Fatalf` stop that test. Assertion libraries are optional.

## Setup and cleanup

`store_test.go`:

```go
package learn

import (
	"os"
	"path/filepath"
	"testing"
)

func newStore(t *testing.T) string {
	t.Helper()
	dir := t.TempDir() // removed automatically
	path := filepath.Join(dir, "data.txt")
	if err := os.WriteFile(path, []byte("seed"), 0o600); err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { t.Log("cleanup") })
	return path
}

func TestStore(t *testing.T) {
	t.Setenv("APP_MODE", "test") // restored after the test
	path := newStore(t)
	data, err := os.ReadFile(path)
	if err != nil {
		t.Fatal(err)
	}
	t.Log("read:", string(data), os.Getenv("APP_MODE"))
}
```

```console
$ go test -count=1 -v
=== RUN   TestStore
    store_test.go:27: read: seed test
    store_test.go:16: cleanup
--- PASS: TestStore (0.00s)
PASS
ok      learn    0.457s
```

## A scenario: coverage, a benchmark and fuzzing

A file `price_test.go` with three kinds of checks is added for the function `Discount` of this module: an ordinary test, a benchmark (`b.Loop`, Go 1.24+) and fuzzing.

```go
package learn

import "testing"

func TestDiscountHalf(t *testing.T) {
	got, err := Discount(100, 50)
	if err != nil || got != 50 {
		t.Fatalf("got %d, %v", got, err)
	}
}

func BenchmarkDiscount(b *testing.B) {
	for b.Loop() {
		Discount(12345, 15)
	}
}

func FuzzDiscount(f *testing.F) {
	f.Add(100, 50)
	f.Fuzz(func(t *testing.T, cents, percent int) {
		got, err := Discount(cents, percent)
		if err == nil && percent >= 0 && percent <= 100 && cents >= 0 && (got < 0 || got > cents) {
			t.Fatalf("Discount(%d, %d) = %d", cents, percent, got)
		}
	})
}
```

Coverage and the result cache:

```console
$ go test -count=1 -cover
PASS
coverage: 66.7% of statements
$ go test ./...
ok  	learn	2.373s
$ go test ./...
ok  	learn	(cached)
```

A benchmark and fuzzing (the values depend on the machine):

```console
$ go test -run '^$' -bench . -benchmem
BenchmarkDiscount-20    	1000000000	         0.8625 ns/op	       0 B/op	       0 allocs/op
$ go test -run '^$' -fuzz FuzzDiscount -fuzztime 3s
fuzz: elapsed: 3s, execs: 809839 (269866/sec), new interesting: 1 (total: 2)
PASS
```

### Walkthrough

- A coverage of 66.7% shows that the branch `cents < 0` was not executed: `TestDiscountHalf` does not touch it. Coverage points to untested code but does not prove that tested code is correct.
- The result of a package is cached when `go test ./...` is run: the second run printed `(cached)`. The flag `-count=1` disables the cache; in the `go test` mode without arguments the cache does not work.
- `b.Loop()` repeats the body until enough time accumulates; `-benchmem` adds the number of bytes and allocations per operation (0 here). The flag `-run '^$'` disables ordinary tests.
- Fuzzing generates inputs, keeping those that extend coverage (`new interesting`), and checks a property: the price is not negative and does not exceed the original. A found failure is saved to `testdata/fuzz` and replayed as an ordinary test.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a function with several input and output cases | a table test with subtests | a copy of the test per case |
| shared test state (files, environment variables) | `t.TempDir`, `t.Setenv`, `t.Cleanup` | global files and manual cleanup |
| compare two variants by speed | a benchmark `b.Loop`, `-benchmem` | measuring with `time.Now()` in a test |
| code accepts arbitrary input | fuzzing and properties | examples "by eye" |
| interaction with an external system (a database, a network) | an integration test skipped without the environment | a unit test with a real database |

Comparison with analogues: The built-in `testing` is simpler than xUnit in [C#](../../../csharp/modules/16-testing-unit/overview.en.md) or pytest in [Python](../../../python/modules/12-testing-pytest/overview.en.md): there are no attributes and fixtures, there are ordinary functions and `t.Cleanup`. Assertion libraries are optional. The general theory of testing is in the [testing track](../../../testing/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. How does `t.Error` differ from `t.Fatal`?
2. Why does the second run of `go test ./...` show `(cached)` and `go test -count=1 ./...` does not?
3. What will coverage show if the test `negative` is removed from the table?

<details>
<summary>Answers</summary>

1. `t.Error` marks the test failed and continues, `t.Fatal` stops the current test; `Fatal` is needed when there is nothing left to check (for example a file did not open).
2. Go caches the result of a package if the code and the inputs did not change; `-count=1` demands running the tests again. In the `go test` mode without arguments there is no caching (checked in the scenario).
3. Coverage will drop: the branch `cents < 0` and the return of `ErrNegative` stop being executed (in the scenario without such a test it is 66.7%).

</details>

## Summary

- A test is a function `TestXxx(t *testing.T)` in a `*_test.go` file; `go test` runs it.
- A table test with `t.Run` makes adding a case a single line and errors are compared through `errors.Is`.
- `t.Helper` attributes the message to the caller's line; `t.Error` continues the test and `t.Fatal` stops it.
- `t.TempDir`, `t.Setenv`, `t.Cleanup` create and remove resources automatically.
- `-run` selects tests, `-cover` shows coverage, `-bench` and `-fuzz` run benchmarks and fuzzing; the result is cached in the package-list mode.

**Next:** how to write generic code — type parameters, constraints and iterators — in [module 08](../08-generics-and-iterators/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Errors](../../modules/05-errors/overview.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [C# unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)
- [Testing with pytest](../../../python/modules/12-testing-pytest/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)

## Sources

- [testing package](https://pkg.go.dev/testing)
- [testing/synctest](https://pkg.go.dev/testing/synctest)
- [Fuzzing](https://go.dev/doc/security/fuzz/)
- [Table-driven tests](https://go.dev/wiki/TableDrivenTests)
- [Coverage](https://go.dev/blog/cover)
- [testing.B.Loop](https://go.dev/blog/testing-b-loop)
- [httptest](https://pkg.go.dev/net/http/httptest)
- [go test flags](https://pkg.go.dev/cmd/go#hdr-Testing_flags)
