---
title: "04 · chi, Gin and Echo: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# 04 · chi, Gin and Echo: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Compatibility both ways

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"

	"github.com/gin-gonic/gin"
)

func main() {
	gin.SetMode(gin.ReleaseMode)
	legacy := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "from net/http: ", r.URL.Path)
	})

	r := gin.New()
	r.HandleMethodNotAllowed = true
	r.GET("/legacy/*path", gin.WrapH(legacy))

	mux := http.NewServeMux()
	mux.Handle("/", r) // the whole Gin engine is just an http.Handler

	for _, method := range []string{"GET", "PUT"} {
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest(method, "/legacy/a/b", nil))
		fmt.Println(method, rec.Code, rec.Body.String())
	}
}
```

```text
GET 200 from net/http: /legacy/a/b
PUT 405 405 method not allowed
```

- `gin.WrapH` plugs in a ready `http.Handler` (metrics or `pprof`, for example).
- A `gin.Engine` itself can be mounted into the standard `ServeMux`, so a migration can go in parts.
- `HandleMethodNotAllowed = true` enables 405.

## What to check when migrating

| Behaviour | Where it differs |
|---|---|
| trailing slash | 404, redirect or a match |
| unknown method | 405 or 404 |
| priority of static and parameter paths | each has its own rules |
| panic recovery | must be added explicitly with `gin.New`, chi, Echo |
| error format | each has its own |

Write a "method, path, status" table test before moving and run it after.

## Timeouts and shutdown

A framework does not cancel server configuration: `http.Server` with timeouts and `Shutdown` is used as in [module 01](../01-net-http/basics.en.md). Methods like `r.Run()` are handy for a trial but do not give these settings.

## Related materials

- [net/http inside](../01-net-http/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)

## Sources

- [gin.WrapH](https://pkg.go.dev/github.com/gin-gonic/gin#WrapH)
- [Engine fields](https://pkg.go.dev/github.com/gin-gonic/gin#Engine)
- [chi: Mount](https://pkg.go.dev/github.com/go-chi/chi/v5#Mux.Mount)
