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
updated: 2026-12-08
---

# 07 · Testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

First tests.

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
