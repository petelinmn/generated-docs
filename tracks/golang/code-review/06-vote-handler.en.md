---
title: "06 · A voting handler"
lang: en
track: golang
kind: code-review
doc: task
slug: 06-vote-handler
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 06 · A voting handler 🟡

🌐 [Русский](06-vote-handler.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An HTTP handler accepts votes. Requirements:

- `POST` only; the body is JSON `{"option": "a"}`, no larger than 1 KiB.
- The options are set at creation; an unknown option gives 400.
- The handler is called from many goroutines at once.
- Success gives 204. Internal details are not sent to the client.

## Code

`votehandler.go`:

```go
package votehandler

import (
	"encoding/json"
	"io"
	"net/http"
)

type Poll struct {
	votes map[string]int
}

func NewPoll(options ...string) *Poll {
	votes := map[string]int{}
	for _, o := range options {
		votes[o] = 0
	}
	return &Poll{votes: votes}
}

func (p *Poll) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	data, _ := io.ReadAll(r.Body)

	var vote struct {
		Option string `json:"option"`
	}
	if err := json.Unmarshal(data, &vote); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
	}

	p.votes[vote.Option]++
	w.WriteHeader(http.StatusNoContent)
}

func (p *Poll) Votes() map[string]int {
	return p.votes
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 22 · important · the body is read without a limit**

A client may send gigabytes and all of it lands in memory. Wrap `r.Body` in `http.MaxBytesReader`. The request method is not checked either: `GET` votes just like `POST`.

**PR comment:** "Add `MaxBytesReader` and check the method"

</details>

<details><summary>Problem 2</summary>

**Line 28 · blocker · no `return` after the error, and its text goes to the client**

`http.Error` only writes the response and does not stop the handler. A vote for an empty option is counted and the log says "superfluous WriteHeader". Add `return` and answer with a generic message.

**PR comment:** "Blocker: execution continues after the 400"

</details>

<details><summary>Problem 3</summary>

**Line 31 · blocker · an unguarded map with no option check**

`net/http` serves requests in different goroutines; concurrent map writes are a fatal error that `recover` cannot catch. And any option from a request creates a new key. A `sync.Mutex` and a key check are needed.

**PR comment:** "Blocker: concurrent map writes crash the process"

</details>

<details><summary>Problem 4</summary>

**Line 36 · important · the internal map is handed out**

The caller can change the counters, and reading runs concurrently with writing. Return a copy under the lock: `maps.Clone`.

**PR comment:** "Return `maps.Clone` under the mutex"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 21.** A server handler does not need to close `r.Body`: `net/http` does it. It is the **client** that must close a response body.

</details>

<details><summary>Comments that do not count</summary>

The method could be set in the route pattern, `POST /vote` (method patterns of `http.ServeMux`). Errors are not logged.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/votehandler/votehandler.go](code/fixed/votehandler/votehandler.go), [code/tests/votehandler/votehandler_test.go](code/tests/votehandler/votehandler_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/votehandler
```

</details>

<details><summary>Related materials</summary>

- [12 · HTTP services](../modules/12-http-services/overview.en.md)
- [10 · Synchronization and context](../modules/10-synchronization-and-context/overview.en.md)

</details>

<details><summary>Sources</summary>

- [http.MaxBytesReader](https://pkg.go.dev/net/http#MaxBytesReader)
- [http.Error](https://pkg.go.dev/net/http#Error)
- [Maps are not safe for concurrent use](https://go.dev/doc/faq#atomic_maps)

</details>
