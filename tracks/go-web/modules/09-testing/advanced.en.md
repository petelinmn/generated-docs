---
title: "09 · Testing: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Fuzzing

The function `ParsePrice` from `shop.go` looks right. Fuzzing changes the samples and looks for a violation of the rules: a price is not negative, and writing it down and parsing it again gives the same number.

```go
package shop

import (
	"fmt"
	"testing"
)

func FuzzParsePrice(f *testing.F) {
	for _, seed := range []string{"4.50", "3", "0.05"} {
		f.Add(seed)
	}
	f.Fuzz(func(t *testing.T, text string) {
		cents, err := ParsePrice(text)
		if err != nil {
			t.Skip()
		}
		if cents < 0 {
			t.Fatalf("ParsePrice(%q) = %d: negative price", text, cents)
		}
		again, err := ParsePrice(fmt.Sprintf("%d.%02d", cents/100, cents%100))
		if err != nil || again != cents {
			t.Fatalf("%q -> %d -> %d (%v)", text, cents, again, err)
		}
	})
}
```

```bash
go test -fuzz=FuzzParsePrice -fuzztime=20s .
```

```text
--- FAIL: FuzzParsePrice (0.10s)
    --- FAIL: FuzzParsePrice (0.10s)
        fuzz_test.go:18: ParsePrice("-1") = -100: negative price
    
go test fuzz v1
string("-1")
```

An input with a minus sign was found. Go saved it in `testdata/fuzz/FuzzParsePrice/`: the file is added to Git, and an ordinary `go test` checks it always from then on. The fix is in [the exercises](exercises.en.md).

## Time without waiting

A session lives half an hour, a background goroutine deletes the outdated ones:

```go
package session

import (
	"context"
	"sync"
	"time"
)

type Sessions struct {
	mu   sync.Mutex
	ends map[string]time.Time
	life time.Duration
}

func New(ctx context.Context, life time.Duration) *Sessions {
	s := &Sessions{ends: map[string]time.Time{}, life: life}
	go s.clean(ctx)
	return s
}

func (s *Sessions) Start(id string) {
	s.mu.Lock()
	defer s.mu.Unlock()
	s.ends[id] = time.Now().Add(s.life)
}

func (s *Sessions) Len() int {
	s.mu.Lock()
	defer s.mu.Unlock()
	return len(s.ends)
}

func (s *Sessions) clean(ctx context.Context) {
	ticker := time.NewTicker(time.Minute)
	defer ticker.Stop()
	for {
		select {
		case <-ctx.Done():
			return
		case now := <-ticker.C:
			s.mu.Lock()
			for id, end := range s.ends {
				if now.After(end) {
					delete(s.ends, id)
				}
			}
			s.mu.Unlock()
		}
	}
}
```

```go
package session

import (
	"testing"
	"testing/synctest"
	"time"
)

func TestSessionEnds(t *testing.T) {
	started := time.Now()
	synctest.Test(t, func(t *testing.T) {
		sessions := New(t.Context(), 30*time.Minute)
		sessions.Start("anna")

		time.Sleep(29 * time.Minute)
		synctest.Wait() // the cleaning goroutine has finished its step
		if sessions.Len() != 1 {
			t.Error("the session ended too early")
		}

		time.Sleep(3 * time.Minute)
		synctest.Wait()
		if sessions.Len() != 0 {
			t.Error("the session is still alive")
		}
	})
	if real := time.Since(started); real > time.Second {
		t.Errorf("the test took %v of real time", real)
	}
}
```

```text
--- PASS: TestSessionEnds (0.00s)
PASS
ok  	demo/session	(cached)
```

Inside `synctest.Test` the clock is not real: when all goroutines wait, the time jumps to the nearest event. `synctest.Wait` waits until the other goroutines finish their step. A real network does not work inside such a test: handlers are called with a recorder.

## Golden files

A large answer is more convenient to compare with a file:

```go
package golden

import (
	"bytes"
	"encoding/json"
	"flag"
	"net/http"
	"net/http/httptest"
	"os"
	"testing"
)

var update = flag.Bool("update", false, "rewrite the golden files")

func report(w http.ResponseWriter, _ *http.Request) {
	json.NewEncoder(w).Encode(map[string]any{"day": "2026-03-01", "revenue": 4950, "teas": []string{"Sencha", "Assam"}})
}

func TestReport(t *testing.T) {
	w := httptest.NewRecorder()
	report(w, httptest.NewRequest("GET", "/report", nil))
	var got bytes.Buffer
	if err := json.Indent(&got, w.Body.Bytes(), "", "  "); err != nil {
		t.Fatal(err)
	}
	const file = "testdata/report.json"
	if *update {
		if err := os.WriteFile(file, got.Bytes(), 0o644); err != nil {
			t.Fatal(err)
		}
	}
	want, err := os.ReadFile(file)
	if err != nil {
		t.Fatal(err)
	}
	if !bytes.Equal(got.Bytes(), want) {
		t.Errorf("report changed:\n%s", got.String())
	}
}
```

```bash
mkdir -p testdata
go test . -update | sed 's/[0-9.]*s$/0.2s/'
go test . | sed 's/[0-9.]*s$/0.2s/'
cat testdata/report.json
rm -r testdata
```

```text
ok  	demo/golden	0.2s
ok  	demo/golden	0.2s
{
  "day": "2026-03-01",
  "revenue": 4950,
  "teas": [
    "Sencha",
    "Assam"
  ]
}
```

`-update` rewrites the golden file, and the change is visible in a PR. Dates and random numbers are first replaced with constants.

## Related materials

- [An HTTP client](../08-http-client/overview.en.md)
- [Testing in Rust](../../../rust-web/modules/09-testing/overview.en.md)

## Sources

- [Go fuzzing](https://go.dev/doc/security/fuzz/)
- [testing/synctest](https://pkg.go.dev/testing/synctest)
