---
title: "09 · Testing: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Measuring speed

```go
package bench

import (
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"testing"
)

type tea struct {
	Name  string `json:"name"`
	Price int    `json:"price"`
}

func list(w http.ResponseWriter, _ *http.Request) {
	teas := make([]tea, 100)
	for i := range teas {
		teas[i] = tea{"Sencha", 450}
	}
	json.NewEncoder(w).Encode(teas)
}

func BenchmarkList(b *testing.B) {
	r := httptest.NewRequest("GET", "/teas", nil)
	b.ReportAllocs()
	for b.Loop() {
		list(httptest.NewRecorder(), r)
	}
}
```

```bash
go test -bench=. . | grep Benchmark
```

```text
BenchmarkList-20    	   29908	     43079 ns/op	    6761 B/op	      12 allocs/op
```

`b.Loop()` chooses the number of repeats itself and does not let the compiler throw the work away. One number means little: series of `-count=10` of the old and the new version are compared with the program `benchstat`, it shows whether the difference is larger than the noise.

## Flags

| Flag | Meaning |
|---|---|
| `-race` | data races; several times slower, needs cgo |
| `-shuffle=on` | a random order: finds dependent tests |
| `-count=1` | do not take the result from the cache |
| `-short` | skip long ones (`testing.Short()`) |
| `-coverprofile=c.out` | detailed coverage, `go tool cover -html=c.out` |
| `-coverpkg=./...` | count the coverage of all packages |
| `-timeout 30s` | stop a hung test with stacks |

## Parallelism

`t.Parallel()` runs a test next to others like it. The conditions: no common global variables, every test has its own fake and its own data in the database. `t.Setenv` and `t.Chdir` are forbidden in a parallel test: they change the whole process.

## What to replace neighbours with

| Replacement | When |
|---|---|
| fake: a simple working version | by default |
| stub: a ready answer | one case, for example an error |
| mock: a check of calls | the call itself matters: a letter was sent once |
| the real dependency | SQL queries, protocols |

A mock for every layer checks that the code is written the way it is written, and fails on any restructuring.

## Gotchas

- `httptest.NewRequest` is for a server, `http.NewRequest` for a client: the first has `RemoteAddr` and `Host` filled, and it panics on an error.
- `NewRecorder` without `WriteHeader` shows 200, like a real server.
- `t.Fatal` from another goroutine does not stop the test: pass the error through a channel.
- A recorder does not apply server timeouts and header limits.
- Tests of different packages run in parallel and disturb each other in a common database.
- `goleak` or `synctest` finds forgotten goroutines.

## Interview questions

<details>
<summary>How does `NewRecorder` differ from `NewServer`?</summary>


The first calls the handler directly, the second opens a port.


</details>

<details>
<summary>What are table tests for?</summary>


A common check, a cheap new case, a name in the report.


</details>

<details>
<summary>What does fuzzing give?</summary>


Inputs the author did not think of; properties to check are needed.


</details>

<details>
<summary>How do you test code with timers?</summary>


`testing/synctest` or a clock passed in.


</details>

<details>
<summary>Does 100% coverage speak of quality?</summary>


No: a line was run, but its result might not have been checked.


</details>

<details>
<summary>When `t.Fatal` and when `t.Error`?</summary>


`Fatal` if going on is impossible, `Error` to see all differences.


</details>

<details>
<summary>How do you find tests that depend on each other?</summary>


`-shuffle=on` and running one by one.


</details>

<details>
<summary>A fake or a mock?</summary>


A fake checks the result, a mock the way; the first by default.


</details>

<details>
<summary>What does `t.Cleanup` do?</summary>


Performs an action after the test and its subtests, in reverse order.


</details>

<details>
<summary>How do you compare the performance of two versions?</summary>


Several runs with `-count` and `benchstat`.


</details>

## Code review checklist

- Errors are checked and not only success.
- The test goes through the router and the needed middleware.
- There are no `Sleep`s and constant ports.
- Inputs found by fuzzing are saved.
- CI runs `-race` and `-shuffle=on`.

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Testing in Rust](../../../rust-web/modules/09-testing/overview.en.md)

## Sources

- [testing: B.Loop](https://pkg.go.dev/testing#B.Loop)
- [benchstat](https://pkg.go.dev/golang.org/x/perf/cmd/benchstat)
- [Data race detector](https://go.dev/doc/articles/race_detector)
