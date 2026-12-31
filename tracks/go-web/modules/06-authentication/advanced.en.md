---
title: "06 · Authentication and security: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## CSRF

**CSRF** is another site's page making the user's browser send a request, and the cookie goes with it. Since Go 1.25 the standard library has `http.CrossOriginProtection`.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
)

func main() {
	protection := http.NewCrossOriginProtection()
	if err := protection.AddTrustedOrigin("https://admin.shop.example"); err != nil {
		panic(err)
	}
	handler := protection.Handler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		fmt.Fprint(w, "done")
	}))

	for _, c := range []struct{ method, site, origin string }{
		{"POST", "same-origin", ""},
		{"POST", "cross-site", "https://evil.example"},
		{"POST", "cross-site", "https://admin.shop.example"},
		{"GET", "cross-site", "https://evil.example"},
		{"POST", "", ""}, // not a browser
	} {
		r := httptest.NewRequest(c.method, "https://shop.example/orders", nil)
		if c.site != "" {
			r.Header.Set("Sec-Fetch-Site", c.site)
		}
		if c.origin != "" {
			r.Header.Set("Origin", c.origin)
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, r)
		fmt.Printf("%-4s %-11q %-28q %d\n", c.method, c.site, c.origin, rec.Code)
	}
}
```

```text
POST "same-origin" ""                           200
POST "cross-site" "https://evil.example"       403
POST "cross-site" "https://admin.shop.example" 200
GET  "cross-site" "https://evil.example"       200
POST ""          ""                           200
```

- The `Sec-Fetch-Site` and `Origin` headers are checked; no tokens in forms are needed.
- `GET`, `HEAD`, `OPTIONS` pass: they must not change state.
- A request without these headers (not from a browser) passes: CSRF is an attack through a browser.

## CORS

CORS **allows** another origin to read responses; it is not a protection from CSRF.

```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"slices"
)

func cors(allowed []string, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		origin := r.Header.Get("Origin")
		w.Header().Add("Vary", "Origin")
		if slices.Contains(allowed, origin) {
			w.Header().Set("Access-Control-Allow-Origin", origin)
			w.Header().Set("Access-Control-Allow-Credentials", "true")
			if r.Method == http.MethodOptions && r.Header.Get("Access-Control-Request-Method") != "" {
				w.Header().Set("Access-Control-Allow-Methods", "GET, POST")
				w.Header().Set("Access-Control-Allow-Headers", "Content-Type")
				w.WriteHeader(http.StatusNoContent)
				return
			}
		}
		next.ServeHTTP(w, r)
	})
}

func main() {
	api := http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {})
	handler := cors([]string{"https://shop.example"}, api)
	for _, c := range [][2]string{
		{"GET", "https://shop.example"},
		{"GET", "https://evil.example"},
		{"OPTIONS", "https://shop.example"},
	} {
		r := httptest.NewRequest(c[0], "/products", nil)
		r.Header.Set("Origin", c[1])
		if c[0] == "OPTIONS" {
			r.Header.Set("Access-Control-Request-Method", "POST")
		}
		rec := httptest.NewRecorder()
		handler.ServeHTTP(rec, r)
		fmt.Printf("%-7s %-22s %d %q\n", c[0], c[1], rec.Code, rec.Header().Get("Access-Control-Allow-Origin"))
	}
}
```

```text
GET     https://shop.example   200 "https://shop.example"
GET     https://evil.example   200 ""
OPTIONS https://shop.example   204 "https://shop.example"
```

`Vary: Origin` keeps a cache from giving a response for one origin to another. Reflecting any `Origin` with `Allow-Credentials` is not allowed.

## Roles

Authentication puts the user into `context`, authorisation checks permissions — two separate layers ([exercise 1](exercises.en.md)). Object ownership ("is this my order?") is checked in the database query.

## TLS

`server.ListenAndServeTLS(cert, key)` enables HTTPS. Often a proxy or load balancer terminates TLS; the application then trusts its headers from it only. Automatic certificates come from `golang.org/x/crypto/acme/autocert`.

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [http.CrossOriginProtection](https://pkg.go.dev/net/http#CrossOriginProtection)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)
- [autocert](https://pkg.go.dev/golang.org/x/crypto/acme/autocert)
