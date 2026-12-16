---
title: "08 · A worker pool"
lang: en
track: golang
kind: code-review
doc: task
slug: 08-worker-pool
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 08 · A worker pool 🟡

🌐 [Русский](08-worker-pool.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A function processes jobs with several goroutines. Requirements:

- Results come in job order.
- No more than `workers` goroutines run at once; `workers` below 1 counts as 1.
- The first error is returned to the caller; no new jobs start after it.
- The function leaves no running goroutines and never hangs, whatever the input.

## Code

`workerpool.go`:

```go
package workerpool

import "sync"

func Process(jobs []int, workers int, work func(int) (int, error)) ([]int, error) {
	input := make(chan int)
	errs := make(chan error)
	var results []int
	var wg sync.WaitGroup

	for i := 0; i < workers; i++ {
		go func() {
			wg.Add(1)
			defer wg.Done()
			for job := range input {
				result, err := work(job)
				if err != nil {
					errs <- err
					return
				}
				results = append(results, result)
			}
		}()
	}

	for _, job := range jobs {
		input <- job
	}
	close(input)
	wg.Wait()

	select {
	case err := <-errs:
		return nil, err
	default:
		return results, nil
	}
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 3 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · blocker · sending the error blocks for ever**

The channel is unbuffered and is read only after `wg.Wait`. A worker blocks on send, `Done` is never called: a deadlock. Even with a buffer, the workers leave after errors and the job producer hangs. Keep the first error with `sync.Once`.

**PR comment:** "Blocker: deadlock on the first error"

</details>

<details><summary>Problem 2</summary>

**Line 11 · important · with `workers < 1` the function hangs**

There are no workers and the first send to `input` blocks for ever. Clamp from below: `max(workers, 1)`.

**PR comment:** "`max(workers, 1)`"

</details>

<details><summary>Problem 3</summary>

**Line 13 · blocker · `Add` inside the goroutine**

`Wait` may run before the goroutine gets to `Add` and return before the work is done. `Add` is called before `go`; in new code `wg.Go` is handier.

**PR comment:** "Blocker: an `Add`/`Wait` race, use `wg.Go`"

</details>

<details><summary>Problem 4</summary>

**Line 21 · blocker · a data race and random order**

Several goroutines `append` to one slice at once: results get lost. The order depends on speed. Allocate `results` with `len(jobs)` and write at the job's index.

**PR comment:** "Blocker: a race on `results`; write by index"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 29.** The sender closes the channel, once, after all sends: that is how the workers leave `range`. This is correct.

</details>

<details><summary>Comments that do not count</summary>

The loop variable `i` is not used inside the goroutines; since Go 1.22 capturing it would be safe anyway. There is no `context` for cancellation.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/workerpool/workerpool.go](code/fixed/workerpool/workerpool.go), [code/tests/workerpool/workerpool_test.go](code/tests/workerpool/workerpool_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/workerpool
```

</details>

<details><summary>Related materials</summary>

- [09 · Goroutines and channels](../modules/09-goroutines-and-channels/overview.en.md)
- [16 · Scheduler and memory model](../modules/16-scheduler-and-memory-model/overview.en.md)

</details>

<details><summary>Sources</summary>

- [sync.WaitGroup](https://pkg.go.dev/sync#WaitGroup)
- [Go Concurrency Patterns: Pipelines](https://go.dev/blog/pipelines)

</details>
