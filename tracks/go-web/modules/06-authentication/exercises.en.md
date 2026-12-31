---
title: "Exercises: 06 · Authentication and security"
lang: en
track: go-web
kind: module
doc: exercises
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# Exercises: 06 · Authentication and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Roles

**Task:** two middleware layers: identify the user and require the `admin` role.

<details>
<summary>Hint</summary>


Put the role into `context` with your own key type.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"context"
	"fmt"
	"net/http"
	"net/http/httptest"
)

type roleKey struct{}

func authenticate(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		roles := map[string]string{"t-anna": "buyer", "t-root": "admin"}
		role, ok := roles[r.Header.Get("X-Token")]
		if !ok {
			http.Error(w, "unauthorized", http.StatusUnauthorized)
			return
		}
		next.ServeHTTP(w, r.WithContext(context.WithValue(r.Context(), roleKey{}, role)))
	})
}

func require(role string, next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		if r.Context().Value(roleKey{}) != role {
			http.Error(w, "forbidden", http.StatusForbidden)
			return
		}
		next.ServeHTTP(w, r)
	})
}

func main() {
	remove := authenticate(require("admin", http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {})))
	for _, token := range []string{"", "t-anna", "t-root"} {
		r := httptest.NewRequest("DELETE", "/products/1", nil)
		r.Header.Set("X-Token", token)
		rec := httptest.NewRecorder()
		remove.ServeHTTP(rec, r)
		fmt.Printf("%-8q %d\n", token, rec.Code)
	}
}
```

```text
""       401
"t-anna" 403
"t-root" 200
```

Tokens in code are for the example only.


</details>

## 2. Equal login time

**Task:** make an unknown name take as long to check as a wrong password.

<details>
<summary>Solution</summary>


```go
hash, ok := users[name]
if !ok {
	hash = dummyHash // a bcrypt hash made at startup with the same cost
}
err := bcrypt.CompareHashAndPassword(hash, []byte(password))
if err != nil || !ok {
	// 401
}
```


</details>

## 3. Session lifetime

**Task:** add a server-side lifetime of a session.

<details>
<summary>Solution</summary>


```go
type session struct {
	user    string
	expires time.Time
}
```

`currentUser` compares `time.Now()` with `expires` and deletes an expired record. The cookie `MaxAge` does not replace this check: a client may send the cookie later too.


</details>
