---
title: "07 · Testing"
lang: en
track: golang
kind: module
doc: overview
slug: 07-testing
part: 1
levels: [1, 2, 3, 4]
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# 07 · Testing

🌐 [Русский](overview.ru.md) · **English**

> Testing in Go needs no framework: a `_test.go` file, a `TestXxx` function and `go test`. Benchmarks, fuzzing, coverage and virtual time for concurrent code are there too.

## In short

Every test, the failure, the benchmark and the bug found by fuzzing are real `go test` 1.27 runs.

## Key ideas

- Table tests and subtests are the main style.
- `t.Errorf` continues the test, `t.Fatalf` stops it.
- `t.TempDir`, `t.Setenv`, `t.Cleanup` clean up after themselves.
- Fuzzing finds inputs you did not think of.
- `synctest` makes time-dependent tests instant.

## Minimal example

`example_test.go`:

```go
package learn_test

import (
	"fmt"

	"learn"
)

func ExampleDiscount() {
	price, _ := learn.Discount(1000, 25)
	fmt.Println(price)
	// Output: 750
}
```

```console
$ go test -count=1 -v
=== RUN   ExampleDiscount
--- PASS: ExampleDiscount (0.00s)
PASS
ok      learn    0.453s
```

## When to use and when not

| Task | Means |
|---|---|
| Many cases of one function | a table and `t.Run` |
| An HTTP handler | `httptest` |
| Timeouts and timers | `testing/synctest` |
| Parsing input | fuzzing |
| Comparing two implementations | a benchmark |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | go test, table tests, subtests |
| [2. Advanced theory](advanced.en.md) | benchmarks, fuzzing, coverage, synctest, httptest |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn golang 07-testing level 5` |
| 6. Tests | not created yet — `/learn golang 07-testing level 6` |

## Related materials

- [05 · Errors](../../modules/05-errors/overview.en.md)
- [04 · Interfaces](../../modules/04-interfaces/overview.en.md)
- [C# unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)
- [Testing with pytest](../../../python/modules/12-testing-pytest/overview.en.md)
- [Designing for testability](../../../software-design/modules/14-designing-for-testability/overview.en.md)
- [Go goroutines and channels](../09-goroutines-and-channels/overview.en.md)
- [Go synchronization and context](../10-synchronization-and-context/overview.en.md)
- [Go performance and profiling](../17-performance-and-profiling/overview.en.md)
- [Go design and idioms](../19-design-and-idioms/overview.en.md)
- [Testing in Rust](../../../rust/modules/07-testing/overview.en.md)
- Application security: [Secure development](../../../application-security/modules/14-secure-sdlc/overview.en.md)
- [09 · Testing operators (Kubernetes operators)](../../../kubernetes-operators/modules/09-testing/overview.en.md)
- [08 · Testing concurrent code (Go concurrency)](../../../go-concurrency/modules/08-testing-concurrency/overview.en.md)
