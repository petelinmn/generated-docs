---
title: "Exercises: 08 · HTTP client"
lang: en
track: go-web
kind: module
doc: exercises
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · HTTP client

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A token and a fake network

**Task:** write a layer that adds `Authorization`, and check it without a server.

<details>
<summary>Hint</summary>


A function type with the method `RoundTrip`; copy the request.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"io"
	"net/http"
	"strings"
)

type RoundTripFunc func(*http.Request) (*http.Response, error)

func (f RoundTripFunc) RoundTrip(r *http.Request) (*http.Response, error) { return f(r) }

func withToken(token string, next http.RoundTripper) http.RoundTripper {
	return RoundTripFunc(func(r *http.Request) (*http.Response, error) {
		r = r.Clone(r.Context()) // a RoundTripper must not change the caller's request
		r.Header.Set("Authorization", "Bearer "+token)
		return next.RoundTrip(r)
	})
}

func main() {
	fake := RoundTripFunc(func(r *http.Request) (*http.Response, error) {
		return &http.Response{
			StatusCode: 200,
			Header:     http.Header{},
			Body:       io.NopCloser(strings.NewReader(r.Method + " " + r.URL.Path + " " + r.Header.Get("Authorization"))),
			Request:    r,
		}, nil
	})
	client := &http.Client{Transport: withToken("t0ken", fake)}
	response, err := client.Get("https://supplier.example/teas")
	if err != nil {
		panic(err)
	}
	defer response.Body.Close()
	body, _ := io.ReadAll(response.Body)
	fmt.Println(string(body))
}
```

```text
GET /teas Bearer t0ken
```


</details>

## 2. Download a file with a limit

**Task:** download a picture of no more than 5 MB; a larger file is an error and not a cut picture.

<details>
<summary>Hint</summary>


Read one byte more than the limit.


</details>

<details>
<summary>Solution</summary>


```go
const limit = 5 << 20
data, err := io.ReadAll(io.LimitReader(response.Body, limit+1))
if err != nil {
	return nil, err
}
if len(data) > limit {
	return nil, errors.New("file is too large")
}
```

`Content-Length` is checked first, but it must not be trusted: it may be absent.


</details>

## 3. Who ate the time

**Task:** requests to the supplier sometimes take a second. How do you find out on what?

<details>
<summary>Solution</summary>


`httptrace.ClientTrace`: the marks `DNSDone`, `ConnectDone`, `TLSHandshakeDone`, `GotConn` (a new or reused connection), `GotFirstResponseByte`. A long DNS or TCP with `Reused: false` means a small pool. A long wait for the first byte is a slow supplier. A long wait for `GotConn` without a connection means `MaxConnsPerHost` is reached.


</details>
