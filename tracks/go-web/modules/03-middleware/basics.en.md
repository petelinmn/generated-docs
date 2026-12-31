---
title: "03 · Middleware: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-requests-and-responses/basics.en.md), [logging in Go](../../../golang/modules/14-logging-and-configuration/basics.en.md) · **Time:** ~2 h

## What this module is about

The "Tea Stall" service already has several routes, and each needs the same things: a log entry, an access check, protection from panics. Copying that into every handler is not an option. By the end of the module the reader can:

- write middleware and assemble a chain;
- check a token and stop processing;
- record the method, route and status;
- turn a panic into a 500.

## Model: an onion

```mermaid
flowchart LR
  R["request"] --> L["logging"] --> P["recovery"] --> A["auth"] --> H["handler"]
  H -->|"response"| A --> P --> L
```

A request passes the layers from outside in, control returns from inside out. **Middleware** is one such layer.

## A chain

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

type Middleware func(http.Handler) http.Handler

func trace(name string) Middleware {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			fmt.Println("->", name)
			next.ServeHTTP(w, r)
			fmt.Println("<-", name)
		})
	}
}

// Chain makes the first middleware the outermost one.
func Chain(handler http.Handler, middleware ...Middleware) http.Handler {
	for i := len(middleware) - 1; i >= 0; i-- {
		handler = middleware[i](handler)
	}
	return handler
}

func main() {
	hello := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Println("handler") })
	handler := Chain(hello, trace("log"), trace("auth"))
	handler.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", "/", nil))
}
```

```text
-> log
-> auth
handler
<- auth
<- log
```

- `next.ServeHTTP` passes the request on.
- The code after it runs on the way back.
- `Chain` wraps from the end so that the first in the list becomes the outermost.

## Stopping processing

```go
package main

import (
	"crypto/subtle"
	"fmt"
	"net/http"
	"net/http/httptest"
	"strings"
)

func requireToken(token string) func(http.Handler) http.Handler {
	return func(next http.Handler) http.Handler {
		return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
			got := strings.TrimPrefix(r.Header.Get("Authorization"), "Bearer ")
			if subtle.ConstantTimeCompare([]byte(got), []byte(token)) != 1 {
				w.Header().Set("WWW-Authenticate", "Bearer")
				http.Error(w, "unauthorized", http.StatusUnauthorized)
				return // next is not called
			}
			next.ServeHTTP(w, r)
		})
	}
}

func main() {
	orders := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) { fmt.Fprint(w, "orders") })
	handler := requireToken("secret")(orders)
	for _, header := range []string{"", "Bearer wrong", "Bearer secret"} {
		req := httptest.NewRequest("GET", "/orders", nil)
		req.Header.Set("Authorization", header)
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, req)
		fmt.Printf("%-16q %d %q\n", header, rec.Code, rec.Body.String())
	}
}
```

```text
""               401 "unauthorized\n"
"Bearer wrong"   401 "unauthorized\n"
"Bearer secret"  200 "orders"
```

- Without `return` the protected handler would run.
- `ConstantTimeCompare` prevents guessing the token by response time.
- 401 means "who are you?", 403 means "you may not".

One shared token is fine for an example; real authentication uses per-user tokens.

## Logging and recovery

`ResponseWriter` does not report the status written, so it is wrapped.

```go
package main

import (
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
)

// recorder remembers the status and size of the response.
type recorder struct {
	http.ResponseWriter
	status int
	bytes  int
}

func (r *recorder) WriteHeader(status int) {
	if r.status == 0 {
		r.status = status
	}
	r.ResponseWriter.WriteHeader(status)
}

func (r *recorder) Write(data []byte) (int, error) {
	if r.status == 0 {
		r.status = http.StatusOK
	}
	n, err := r.ResponseWriter.Write(data)
	r.bytes += n
	return n, err
}

// Unwrap lets http.ResponseController reach the original writer.
func (r *recorder) Unwrap() http.ResponseWriter { return r.ResponseWriter }

func logging(logger *slog.Logger, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		rec := &recorder{ResponseWriter: w}
		next.ServeHTTP(rec, r)
		logger.Info("request", "method", r.Method, "route", r.Pattern,
			"status", rec.status, "bytes", rec.bytes)
	})
}

func recovery(logger *slog.Logger, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		defer func() {
			if value := recover(); value != nil {
				if value == http.ErrAbortHandler {
					panic(value)
				}
				logger.Error("panic", "value", value, "path", r.URL.Path)
				http.Error(w, "internal error", http.StatusInternalServerError)
			}
		}()
		next.ServeHTTP(w, r)
	})
}

func main() {
	options := &slog.HandlerOptions{ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
		if a.Key == slog.TimeKey {
			return slog.Attr{} // drop the time to keep the output stable
		}
		return a
	}}
	logger := slog.New(slog.NewTextHandler(os.Stdout, options))

	mux := http.NewServeMux()
	mux.HandleFunc("GET /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "sencha")
	})
	mux.HandleFunc("GET /boom", func(http.ResponseWriter, *http.Request) { panic("nil pointer") })

	handler := logging(logger, recovery(logger, mux))
	for _, path := range []string{"/products/1", "/boom", "/none"} {
		handler.ServeHTTP(httptest.NewRecorder(), httptest.NewRequest("GET", path, nil))
	}
}
```

```text
level=INFO msg=request method=GET route="GET /products/{id}" status=200 bytes=6
level=ERROR msg=panic value="nil pointer" path=/boom
level=INFO msg=request method=GET route="GET /boom" status=500 bytes=15
level=INFO msg=request method=GET route="" status=404 bytes=19
```

Walkthrough:

- The embedded `ResponseWriter` supplies default methods, two are overridden.
- `r.Pattern` is filled by the router: the log has the pattern, not the concrete path.
- `/none` has an empty pattern.
- The panic became a 500 and logging saw it: `recovery` sits inside `logging`.
- `http.ErrAbortHandler` is re-panicked: it is a deliberate abort of the response.

## When to use

**Middleware fits** behaviour shared by many routes and independent of their meaning.

**It does not fit** business rules of a particular operation: they get lost in the chain.

## Try it yourself

<details>
<summary>Swap `logging` and `recovery`. What changes?</summary>


On a panic the `request` line is not written: the panic flies through `logging` past the `logger.Info` call and is caught outside.


</details>

<details>
<summary>What does `Chain(hello, trace("auth"), trace("log"))` print?</summary>


`-> auth`, `-> log`, `handler`, `<- log`, `<- auth`.


</details>

## Beginner mistakes

- ❌ Forgetting `return` after a rejection → ✅ do not call `next`.
- ❌ Changing headers after `next.ServeHTTP` → ✅ before it.
- ❌ A string context key → ✅ a private type.
- ❌ No recovery middleware → ✅ one for the whole service.

## Summary

- Middleware is a function over a `Handler`.
- The first outer layer sees everything.
- The status is caught by a wrapper.
- A panic becomes a 500.

**Next:** third-party routers give groups and ready middleware on top of the same model — [module 04](../04-routers-and-frameworks/overview.en.md).

## Related materials

- [Inside net/http](../01-net-http/overview.en.md)
- [Requests and responses](../02-requests-and-responses/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Logging and configuration](../../../golang/modules/14-logging-and-configuration/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [log/slog](https://pkg.go.dev/log/slog)
- [crypto/subtle](https://pkg.go.dev/crypto/subtle)
- [http.ErrAbortHandler](https://pkg.go.dev/net/http#pkg-variables)
