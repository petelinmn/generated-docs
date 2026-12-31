---
title: "Exercises: 09 · Testing"
lang: en
track: go-web
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Testing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Fix price parsing

**Task:** rewrite `ParsePrice` so that fuzzing finds nothing and `1.005` counts as an error.

<details>
<summary>Hint</summary>


`strconv.ParseUint` does not accept a sign.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"strconv"
	"strings"
)

func ParsePrice(text string) (int, error) {
	whole, part, hasPart := strings.Cut(text, ".")
	if hasPart && (len(part) == 0 || len(part) > 2) {
		return 0, fmt.Errorf("price %q: one or two digits after the dot", text)
	}
	euros, err := strconv.ParseUint(whole, 10, 24) // no sign, no overflow
	if err != nil {
		return 0, fmt.Errorf("price %q: %w", text, err)
	}
	cents, err := strconv.ParseUint((part + "00")[:2], 10, 8)
	if err != nil {
		return 0, fmt.Errorf("price %q: %w", text, err)
	}
	return int(euros*100 + cents), nil
}

func main() {
	for _, text := range []string{"4.50", "4.5", "3", "-0.1", "0.-1", "1.005", "99999999999"} {
		fmt.Println(ParsePrice(text))
	}
}
```

```text
450 <nil>
450 <nil>
300 <nil>
0 price "-0.1": strconv.ParseUint: parsing "-0": invalid syntax
0 price "0.-1": strconv.ParseUint: parsing "-1": invalid syntax
0 price "1.005": one or two digits after the dot
0 price "99999999999": strconv.ParseUint: parsing "99999999999": value out of range
```


</details>

## 2. Check middleware

**Task:** check that middleware without a token answers 401 and does not call the handler.

<details>
<summary>Solution</summary>


```go
func TestNoToken(t *testing.T) {
	called := false
	next := http.HandlerFunc(func(http.ResponseWriter, *http.Request) { called = true })
	w := httptest.NewRecorder()
	requireToken(next).ServeHTTP(w, httptest.NewRequest("GET", "/", nil))
	if w.Code != http.StatusUnauthorized || called {
		t.Errorf("status = %d, called = %v", w.Code, called)
	}
}
```


</details>

## 3. Catch a client timeout

**Task:** check that the client from [module 08](../08-http-client/basics.en.md) returns a timeout error without slowing the tests down.

<details>
<summary>Solution</summary>


A fake `RoundTripper` that waits for `<-r.Context().Done()` and returns `r.Context().Err()`, inside `synctest.Test`. The time jumps straight to the deadline, and no network is needed. With a real server give the client a timeout of 10 ms, and let the handler wait for the cancellation of the request context and not `Sleep`.


</details>
