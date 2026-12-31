---
title: "06 · Аутентификация и безопасность: базовая теория"
lang: ru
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

# 06 · Аутентификация и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-middleware/basics.ru.md), [модуль 05](../05-validation-and-errors/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В «Лавке чая» покупатель входит в кабинет, а другие программы обращаются к API. Сервер должен узнавать, кто прислал запрос, при том что HTTP ничего не помнит. К концу модуля читатель умеет:

- хранить пароли;
- вести сессии в cookie;
- выпускать и проверять JWT;
- объяснить разницу этих двух способов.

## Модель: номерок и пропуск с печатью

**Аутентификация** — установить, кто это; **авторизация** — решить, можно ли ему это действие.

- **Сессия** — номерок в гардеробе: сам ничего не значит, смысл хранит сервер.
- **JWT** (JSON Web Token) — пропуск с печатью: всё написано на нём, а сервер проверяет только подпись.

```mermaid
flowchart LR
  subgraph session
    C1[cookie: random token] --> S1[(server store)] --> U1[user]
  end
  subgraph JWT
    C2["token: header.payload.signature"] --> V{verify signature} --> U2[user from payload]
  end
```

## Пароли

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

- `bcrypt` — намеренно медленная функция с солью: одинаковые пароли дают разные хэши.
- `cost` задаёт трудоёмкость и хранится в самом хэше.
- `nil` от `CompareHashAndPassword` означает «совпал».
- Длиннее 72 байт `bcrypt` не принимает и возвращает ошибку. Ограничение длины проверяют на входе или выбирают Argon2id.

## Сессия в cookie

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

Разбор:

- `rand.Text` даёт случайный токен, который нельзя угадать; `math/rand` для этого не годится.
- Флаги cookie: `HttpOnly` — не видна JavaScript; `Secure` — только по HTTPS; `SameSite=Lax` — не уходит с большинством межсайтовых запросов. Префикс `__Host-` требует `Secure` и `Path=/` без `Domain`.
- Один и тот же ответ на неверное имя и неверный пароль не выдаёт, какие имена есть.
- Выход удаляет запись на сервере: украденный токен перестаёт работать.
- `httptest.NewTLSServer` поднимает настоящий HTTPS на локальной машине — как в production, где `Secure` cookie по обычному HTTP не уходит.

Здесь сессии лежат в памяти и пропадут при перезапуске; в настоящем сервисе — в базе или Redis.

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

- Три части: заголовок, **claims** (утверждения) и подпись. Первые две — это просто base64: прочитать их может любой.
- Подмена роли ломает подпись.
- Проверяют не только подпись: алгоритм (`WithValidMethods`), издателя, получателя и срок.
- Часы в примере зафиксированы, чтобы результат повторялся; в настоящем коде `WithTimeFunc` не нужен.

## Когда использовать

| Критерий | Сессия | JWT |
|---|---|---|
| отзыв | удалить запись | только по истечении или чёрным списком |
| обращение к хранилищу | на каждый запрос | не нужно |
| размер в запросе | маленький | растёт с claims |
| подходит | свой веб-сайт | доступ между сервисами, короткие токены |

Для обычного сайта сессия проще и безопаснее.

## Попробуйте сами

<details>
<summary>Что вернёт `/me` вошедшему клиенту после перезапуска сервера?</summary>


401: cookie у клиента осталась, но карта `sessions` пуста, и токену ничего не соответствует.


</details>

<details>
<summary>Можно ли прочитать роль из JWT без ключа?</summary>


Да: payload закодирован, а не зашифрован.


</details>

## Ошибки новичка

- ❌ `sha256(password)` → ✅ `bcrypt` или Argon2id.
- ❌ Токен из `math/rand` или счётчика → ✅ `crypto/rand`.
- ❌ Секреты в claims → ✅ только то, что можно показать.
- ❌ JWT на месяц без отзыва → ✅ короткий срок и обновление.

## Итоги

- Пароли — медленный хэш.
- Сессия хранится на сервере и отзывается.
- JWT проверяют полностью: алгоритм, подпись, издатель, срок.
- Cookie защищают флагами.

**Дальше:** чтобы клиенты не гадали о маршрутах и форматах, API описывают контрактом: [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [bcrypt](https://pkg.go.dev/golang.org/x/crypto/bcrypt)
- [http.Cookie](https://pkg.go.dev/net/http#Cookie)
- [golang-jwt](https://pkg.go.dev/github.com/golang-jwt/jwt/v5)
