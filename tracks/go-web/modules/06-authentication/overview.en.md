---
title: "06 · Authentication and security"
lang: en
track: go-web
kind: module
doc: overview
slug: 06-authentication
part: 2
levels: [1, 2, 3, 4]
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security

🌐 [Русский](overview.ru.md) · **English**

> A server must recognise the user, check permissions and keep other sites from acting on their behalf.

## In short

The module covers password hashing, sessions and cookies, JWT, CSRF, CORS and TLS.

## Key ideas

- A password is stored as a slow salted hash.
- A session can be revoked; an issued JWT cannot until it expires.
- A JWT signature protects from tampering but does not hide the content.
- CSRF and CORS are different protections.
- A session cookie: `HttpOnly`, `Secure`, `SameSite`.

## Minimal example

```go
package main

import (
	"crypto/rand"
	"fmt"
	"net/http"
	"net/http/cookiejar"
	"net/http/httptest"
	"net/url"
	"sync"

	"golang.org/x/crypto/bcrypt"
)

var (
	mu       sync.RWMutex
	sessions = map[string]string{} // token -> user
	users    = map[string][]byte{}
)

func login(w http.ResponseWriter, r *http.Request) {
	name := r.PostFormValue("username")
	err := bcrypt.CompareHashAndPassword(users[name], []byte(r.PostFormValue("password")))
	if err != nil {
		http.Error(w, "wrong username or password", http.StatusUnauthorized)
		return
	}
	token := rand.Text()
	mu.Lock()
	sessions[token] = name
	mu.Unlock()
	http.SetCookie(w, &http.Cookie{
		Name: "__Host-session", Value: token, Path: "/", MaxAge: 3600,
		HttpOnly: true, Secure: true, SameSite: http.SameSiteLaxMode,
	})
}

func currentUser(r *http.Request) (string, bool) {
	cookie, err := r.Cookie("__Host-session")
	if err != nil {
		return "", false
	}
	mu.RLock()
	defer mu.RUnlock()
	name, ok := sessions[cookie.Value]
	return name, ok
}

func me(w http.ResponseWriter, r *http.Request) {
	name, ok := currentUser(r)
	if !ok {
		http.Error(w, "unauthorized", http.StatusUnauthorized)
		return
	}
	fmt.Fprint(w, name)
}

func logout(w http.ResponseWriter, r *http.Request) {
	if cookie, err := r.Cookie("__Host-session"); err == nil {
		mu.Lock()
		delete(sessions, cookie.Value)
		mu.Unlock()
	}
	http.SetCookie(w, &http.Cookie{Name: "__Host-session", Path: "/", MaxAge: -1, Secure: true})
}

func main() {
	users["anna"], _ = bcrypt.GenerateFromPassword([]byte("green-tea-2026"), bcrypt.MinCost)

	mux := http.NewServeMux()
	mux.HandleFunc("POST /login", login)
	mux.HandleFunc("GET /me", me)
	mux.HandleFunc("POST /logout", logout)
	server := httptest.NewTLSServer(mux)
	defer server.Close()

	client := server.Client()
	client.Jar, _ = cookiejar.New(nil)
	get := func() int {
		response, err := client.Get(server.URL + "/me")
		if err != nil {
			panic(err)
		}
		response.Body.Close()
		return response.StatusCode
	}
	post := func(path, password string) *http.Response {
		response, err := client.PostForm(server.URL+path, url.Values{"username": {"anna"}, "password": {password}})
		if err != nil {
			panic(err)
		}
		response.Body.Close()
		return response
	}

	fmt.Println("anonymous:", get())
	fmt.Println("wrong password:", post("/login", "nope").StatusCode)
	cookie := post("/login", "green-tea-2026").Cookies()[0]
	fmt.Println("cookie:", cookie.Name, len(cookie.Value), cookie.HttpOnly, cookie.Secure)
	fmt.Println("logged in:", get())
	post("/logout", "")
	fmt.Println("after logout:", get())
}
```

```text
anonymous: 401
wrong password: 401
cookie: __Host-session 26 true true
logged in: 200
after logout: 401
```

## When to use it and when not

| Client | Tool |
|---|---|
| a web application in a browser | a session in a cookie |
| other services | tokens, mTLS |
| login through a provider | OpenID Connect |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | passwords, sessions, cookies, JWT |
| [2. Advanced](advanced.en.md) | CSRF, CORS, TLS, role-based authorisation |
| [3. Expert](expert.en.md) | JWT attacks, key rotation, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 06-authentication level 5` |
| 6. Tests | not created yet — `/learn go-web 06-authentication level 6` |

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [06 · Authentication and security (Rust web)](../../../rust-web/modules/06-authentication/overview.en.md)
- [11 · Reliability (Go web)](../11-reliability/overview.en.md)
