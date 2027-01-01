---
title: "10 · Testing"
lang: en
track: go-microservices
kind: module
doc: overview
slug: 10-testing
part: 3
levels: [1, 2, 3, 4]
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Testing

🌐 [Русский](overview.ru.md) · **English**

> Every service has green tests, and together they do not work. Both the code and the agreements between services have to be checked.

## In brief

The module is about checking the order service quickly, without starting the whole shop, and still being sure.

## Key ideas

- Logic is checked with a fake neighbour, in milliseconds.
- The agreement about requests and answers (a contract) is checked from **both** sides.
- The database is checked for real.
- Waiting is faked: a minute passes in an instant.

## Minimal example

Retries during a minute checked without a minute of waiting:

`retry_test.go`:

```go
package shop

import (
	"context"
	"errors"
	"testing"
	"testing/synctest"
	"time"
)

func Retry(ctx context.Context, call func() error) error {
	pause := time.Second
	for {
		err := call()
		if err == nil {
			return nil
		}
		select {
		case <-time.After(pause):
			pause *= 2
		case <-ctx.Done():
			return errors.Join(ctx.Err(), err)
		}
	}
}

func TestRetryGivesUpAfterMinute(t *testing.T) {
	synctest.Test(t, func(t *testing.T) { // the clock inside is fake
		ctx, cancel := context.WithTimeout(t.Context(), time.Minute)
		defer cancel()
		start, calls := time.Now(), 0
		err := Retry(ctx, func() error { calls++; return errors.New("busy") })
		if !errors.Is(err, context.DeadlineExceeded) || calls != 6 {
			t.Fatal(err, calls)
		}
		t.Log("calls:", calls, "fake time passed:", time.Since(start))
	})
}
```

```bash
go test -v .
```

```text
    retry_test.go:36: calls: 6 fake time passed: 1m0s
--- PASS: TestRetryGivesUpAfterMinute (0.00s)
```

## When to use it and when not

| What to check | With what |
|---|---|
| decisions in the code | an ordinary test |
| "the neighbour will understand us" | a contract test |
| SQL and locks | a test with a database |
| "the shop works" | one or two end-to-end scenarios |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tests with a fake neighbour, a contract from two sides |
| [2. Advanced](advanced.en.md) | a real database, testcontainers, time without waiting |
| [3. Expert](expert.en.md) | the pyramid, flaky tests, tests in production, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 10-testing level 5` |
| 6. Tests | not created yet — `/learn go-microservices 10-testing level 6` |

## Related materials

- [Contracts](../03-contracts/overview.en.md)
- [Delivery](../11-delivery/overview.en.md)
- [Database tests in Go](../../../go-databases/modules/08-testing/overview.en.md)
- [Testing microservices](../../../microservices/modules/11-testing/overview.en.md)
