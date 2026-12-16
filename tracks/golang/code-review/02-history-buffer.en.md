---
title: "02 · Action history"
lang: en
track: golang
kind: code-review
doc: task
slug: 02-history-buffer
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 02 · Action history 🟢

🌐 [Русский](02-history-buffer.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An editor keeps the history of actions. Requirements:

- `Add` appends an action and does **not change** the slice passed in or other slices built from it.
- `Recent` returns the last `n` actions; changing the result does not affect the history. With fewer than `n` actions it returns all.
- `Without` returns the actions without the given one; the source slice is not changed.

## Code

`historybuffer.go`:

```go
package historybuffer

func Add(history []string, action string) []string {
	return append(history, action)
}

func Recent(history []string, n int) []string {
	return history[len(history)-n:]
}

func Without(history []string, action string) []string {
	result := history[:0]
	for _, a := range history {
		if a != action {
			result = append(result, a)
		}
	}
	return result
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 4 · blocker · `append` writes into a shared array**

When the capacity suffices, `append` does not copy but writes into the same array. Two calls on one slice overwrite each other. Limit the capacity (`slices.Clip`) or copy.

**PR comment:** "Blocker: history branches overwrite each other"

</details>

<details><summary>Problem 2</summary>

**Line 8 · important · a subslice exposes the array and panics for a large `n`**

The result looks into the same array: changing it changes the history, and a small tail keeps the whole history in memory. With `n > len` the index is negative and it panics. Clamp `n` and return `slices.Clone`.

**PR comment:** "Panics when `n` exceeds the length; return a copy"

</details>

<details><summary>Problem 3</summary>

**Line 12 · blocker · filtering corrupts the source slice**

`history[:0]` is the idiom for filtering **in place**: it rewrites the source array. The requirement says the source stays, so a new slice is needed.

**PR comment:** "Blocker: `history` is corrupted by the call"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 13.** `range` evaluates the slice once before the loop, so `append` inside does not extend the walk. The problem is not the loop but where `append` writes.

</details>

<details><summary>Comments that do not count</summary>

The history grows without bound. `slices.DeleteFunc` can filter, but it also modifies the source slice.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/historybuffer/historybuffer.go](code/fixed/historybuffer/historybuffer.go), [code/tests/historybuffer/historybuffer_test.go](code/tests/historybuffer/historybuffer_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/historybuffer
```

</details>

<details><summary>Related materials</summary>

- [02 · Slices, maps and strings](../modules/02-slices-maps-strings/overview.en.md)
- [15 · Memory and the garbage collector](../modules/15-memory-and-gc/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Go Slices: usage and internals](https://go.dev/blog/slices-intro)
- [slices.Clip](https://pkg.go.dev/slices#Clip)

</details>
