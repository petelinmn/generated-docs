---
title: "07 · Testing: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 07-testing
part: 1
tags: [golang, testing, table-driven-tests, fuzzing, benchmarks]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 07 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Execution order, flags and limits.

## Parallel subtests

`par_test.go`:

```go
package learn

import (
	"testing"
	"time"
)

func TestAll(t *testing.T) {
	for _, name := range []string{"a", "b", "c"} {
		t.Run(name, func(t *testing.T) {
			t.Parallel()
			time.Sleep(time.Second)
		})
	}
	t.Log("the loop is done, parallel subtests have not run yet")
}
```

```console
$ go test -count=1 -v
=== RUN   TestAll
=== RUN   TestAll/a
=== PAUSE TestAll/a
=== RUN   TestAll/b
=== PAUSE TestAll/b
=== RUN   TestAll/c
=== PAUSE TestAll/c
=== NAME  TestAll
    par_test.go:15: the loop is done, parallel subtests have not run yet
=== CONT  TestAll/a
=== CONT  TestAll/b
=== CONT  TestAll/c
--- PASS: TestAll (0.00s)
    --- PASS: TestAll/c (1.00s)
    --- PASS: TestAll/b (1.00s)
    --- PASS: TestAll/a (1.00s)
PASS
ok      learn    1.419s
```

`t.Parallel` suspends the subtest until the parent's body ends; the subtests then run together. So clean up shared resources in `t.Cleanup`, not a `defer` in the parent. Packages are tested in parallel with each other (`-p`); tests within a package run sequentially until `t.Parallel` is called.

## Flags and techniques

| Flag | Effect |
|---|---|
| `-v` | verbose output |
| `-run`, `-bench`, `-fuzz` | selection by regular expression |
| `-count=1` | bypass the result cache |
| `-race` | the race detector |
| `-short` | tests skip slow parts themselves (`testing.Short()`) |
| `-timeout` | per-package limit, 10 minutes by default |
| `-shuffle=on` | random order |
| `-failfast` | stop at the first failure |
| `-json` | machine-readable output |

- An external `price_test` package sees only exported names and tests the API.
- `TestMain(m *testing.M)` does package-wide setup.
- Separate integration tests with a build tag (`//go:build integration`) or `t.Skip` when an environment variable is absent.
- Put test data in `testdata/`: the `go` tools ignore it.
- `t.Context()` is cancelled before `Cleanup` functions run.

> ⚠️ Check: Flags in the table other than those used in the examples, and `TestMain`, were not run here.

## Fakes instead of mocks

Thanks to implicit interfaces a test double is a small type in the test. Prefer checking results and state over call order. For an external database a test against a real server in a container is worth more than imitating SQL.

## Interview questions

<details><summary>1. What is a test file called?</summary>

`*_test.go`.

→ [basics](basics.en.md#a-table-test)

</details>

<details><summary>2. `Errorf` versus `Fatalf`?</summary>

Continue or stop the test.

→ [basics](basics.en.md#failures-and-helpers)

</details>

<details><summary>3. Why `t.Helper`?</summary>

The failure points at the caller's line.

→ [basics](basics.en.md#failures-and-helpers)

</details>

<details><summary>4. Why `b.Loop`?</summary>

It sizes iterations and keeps code from being optimized away.

→ [advanced](advanced.en.md#benchmarks)

</details>

<details><summary>5. What does the fuzzer do with a failure?</summary>

Saves the input in `testdata`.

→ [advanced](advanced.en.md#fuzzing)

</details>

<details><summary>6. Does 100% coverage mean no bugs?</summary>

No.

→ [advanced](advanced.en.md#coverage)

</details>

<details><summary>7. What does `synctest` give?</summary>

Virtual time and determinism.

→ [advanced](advanced.en.md#time-and-synctest)

</details>

<details><summary>8. When do parallel subtests run?</summary>

After the parent body.

→ [expert](expert.en.md#parallel-subtests)

</details>

<details><summary>9. How to disable test caching?</summary>

`-count=1`.

→ [expert](expert.en.md#flags-and-techniques)

</details>

<details><summary>10. How to replace a dependency?</summary>

With a small interface and a fake.

→ [expert](expert.en.md#fakes-instead-of-mocks)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
