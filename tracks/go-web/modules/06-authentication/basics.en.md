---
title: "06 · Authentication and security: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-middleware/basics.en.md), [module 05](../05-validation-and-errors/basics.en.md) · **Time:** ~2 h

## What this module is about

In "Tea Stall" a customer logs in to an account, and other programs call the API. The server must learn who sent a request while HTTP remembers nothing. By the end of the module the reader can:

- store passwords;
- keep sessions in a cookie;
- issue and verify JWTs;
- explain the difference between these two ways.

## Model: a cloakroom tag and a stamped pass

**Authentication** establishes who it is; **authorisation** decides whether this action is allowed to them.

- A **session** is a cloakroom tag: it means nothing by itself, the server keeps the meaning.
- A **JWT** (JSON Web Token) is a stamped pass: everything is written on it, and the server checks only the signature.

```mermaid
flowchart LR
  subgraph session
    C1[cookie: random token] --> S1[(server store)] --> U1[user]
  end
  subgraph JWT
    C2["token: header.payload.signature"] --> V{verify signature} --> U2[user from payload]
  end
```

## Passwords

```go
package main

import (
	"fmt"
	"strings"

	"golang.org/x/crypto/bcrypt"
)

func main() {
	first, _ := bcrypt.GenerateFromPassword([]byte("green-tea-2026"), bcrypt.DefaultCost)
	second, _ := bcrypt.GenerateFromPassword([]byte("green-tea-2026"), bcrypt.DefaultCost)
	cost, _ := bcrypt.Cost(first)
	fmt.Println(len(first), string(first[:4]), cost, string(first) != string(second))
	fmt.Println(bcrypt.CompareHashAndPassword(first, []byte("green-tea-2026")))
	fmt.Println(bcrypt.CompareHashAndPassword(first, []byte("black-tea")))
	_, err := bcrypt.GenerateFromPassword([]byte(strings.Repeat("x", 73)), bcrypt.DefaultCost)
	fmt.Println(err)
}
```

```text
60 $2a$ 10 true
<nil>
crypto/bcrypt: hashedPassword is not the hash of the given password
bcrypt: password length exceeds 72 bytes
```

- `bcrypt` is a deliberately slow function with a salt: equal passwords give different hashes.
- `cost` sets the work factor and is stored in the hash itself.
- `nil` from `CompareHashAndPassword` means "matched".
- `bcrypt` does not accept more than 72 bytes and returns an error. Limit the length at input or choose Argon2id.

## A session in a cookie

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

Walkthrough:

- `rand.Text` gives a random token that cannot be guessed; `math/rand` is unfit for this.
- Cookie flags: `HttpOnly` invisible to JavaScript; `Secure` HTTPS only; `SameSite=Lax` not sent with most cross-site requests. The `__Host-` prefix requires `Secure` and `Path=/` without `Domain`.
- The same answer for a wrong name and a wrong password does not reveal which names exist.
- Logout deletes the record on the server: a stolen token stops working.
- `httptest.NewTLSServer` starts real HTTPS on the local machine — as in production, where a `Secure` cookie does not travel over plain HTTP.

Here sessions live in memory and vanish on restart; in a real service they are in a database or Redis.

## JWT

```go
package main

import (
	"errors"
	"fmt"
	"strings"
	"time"

	"github.com/golang-jwt/jwt/v5"
)

type Claims struct {
	Role string `json:"role"`
	jwt.RegisteredClaims
}

var key = []byte("an-example-key-of-32-bytes-long!")

var now = time.Date(2026, 1, 1, 12, 0, 0, 0, time.UTC)

func issue(user, role string, ttl time.Duration) string {
	token, err := jwt.NewWithClaims(jwt.SigningMethodHS256, Claims{
		Role: role,
		RegisteredClaims: jwt.RegisteredClaims{
			Subject:   user,
			Issuer:    "tea-shop",
			Audience:  jwt.ClaimStrings{"tea-api"},
			ExpiresAt: jwt.NewNumericDate(now.Add(ttl)),
		},
	}).SignedString(key)
	if err != nil {
		panic(err)
	}
	return token
}

func verify(token string) (*Claims, error) {
	claims := &Claims{}
	_, err := jwt.ParseWithClaims(token, claims,
		func(*jwt.Token) (any, error) { return key, nil },
		jwt.WithValidMethods([]string{"HS256"}),
		jwt.WithIssuer("tea-shop"),
		jwt.WithAudience("tea-api"),
		jwt.WithExpirationRequired(),
		jwt.WithTimeFunc(func() time.Time { return now }), // fixed clock for the example
	)
	return claims, err
}

func main() {
	good := issue("anna", "buyer", time.Hour)
	fmt.Println("parts:", strings.Count(good, ".")+1)
	claims, err := verify(good)
	fmt.Println(claims.Subject, claims.Role, err)

	_, err = verify(issue("anna", "buyer", -time.Minute))
	fmt.Println(errors.Is(err, jwt.ErrTokenExpired))

	parts := strings.Split(good, ".")
	forged := strings.Split(issue("anna", "admin", time.Hour), ".")[1]
	_, err = verify(parts[0] + "." + forged + "." + parts[2])
	fmt.Println(errors.Is(err, jwt.ErrTokenSignatureInvalid))

	unsigned, _ := jwt.NewWithClaims(jwt.SigningMethodNone, claims).SignedString(jwt.UnsafeAllowNoneSignatureType)
	_, err = verify(unsigned)
	fmt.Println("alg none rejected:", err != nil)
}
```

```text
parts: 3
anna buyer <nil>
true
true
alg none rejected: true
```

- Three parts: a header, **claims** and a signature. The first two are just base64: anyone can read them.
- Swapping the role breaks the signature.
- Not only the signature is checked: the algorithm (`WithValidMethods`), issuer, audience and expiry.
- The clock is fixed in the example to make the result repeatable; real code does not need `WithTimeFunc`.

## When to use

| Criterion | Session | JWT |
|---|---|---|
| revocation | delete the record | only on expiry or with a blocklist |
| a storage lookup | on every request | not needed |
| size in a request | small | grows with claims |
| fits | your own website | access between services, short tokens |

For an ordinary site a session is simpler and safer.

## Try it yourself

<details>
<summary>What does `/me` return to a logged-in client after the server restarts?</summary>


401: the client still has the cookie, but the `sessions` map is empty and nothing matches the token.


</details>

<details>
<summary>Can the role be read from a JWT without the key?</summary>


Yes: the payload is encoded, not encrypted.


</details>

## Beginner mistakes

- ❌ `sha256(password)` → ✅ `bcrypt` or Argon2id.
- ❌ A token from `math/rand` or a counter → ✅ `crypto/rand`.
- ❌ Secrets in claims → ✅ only what may be shown.
- ❌ A month-long JWT without revocation → ✅ a short lifetime and refresh.

## Summary

- Passwords are a slow hash.
- A session is kept on the server and can be revoked.
- A JWT is verified fully: algorithm, signature, issuer, expiry.
- A cookie is protected by flags.

**Next:** so that clients do not guess routes and formats, an API is described by a contract: [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [bcrypt](https://pkg.go.dev/golang.org/x/crypto/bcrypt)
- [http.Cookie](https://pkg.go.dev/net/http#Cookie)
- [golang-jwt](https://pkg.go.dev/github.com/golang-jwt/jwt/v5)
