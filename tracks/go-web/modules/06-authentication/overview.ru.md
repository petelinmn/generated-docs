---
title: "06 · Аутентификация и безопасность"
lang: ru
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

# 06 · Аутентификация и безопасность

🌐 **Русский** · [English](overview.en.md)

> Сервер должен узнавать пользователя, проверять права и не давать чужим сайтам действовать от его имени.

## Коротко

Модуль разбирает хэширование паролей, сессии и cookie, JWT, CSRF, CORS и TLS.

## Ключевые идеи

- Пароль хранят медленным солёным хэшем.
- Сессию можно отозвать; выданный JWT — нет, пока не истёк.
- Подпись JWT защищает от подмены, но не скрывает содержимое.
- CSRF и CORS — разные защиты.
- Cookie с сессией: `HttpOnly`, `Secure`, `SameSite`.

## Минимальный пример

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

## Когда использовать и когда нет

| Клиент | Средство |
|---|---|
| веб-приложение в браузере | сессия в cookie |
| другие сервисы | токены, mTLS |
| вход через провайдера | OpenID Connect |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пароли, сессии, cookie, JWT |
| [2. Продвинутая теория](advanced.ru.md) | CSRF, CORS, TLS, авторизация по ролям |
| [3. Экспертная теория](expert.ru.md) | атаки на JWT, ротация ключей, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 06-authentication level 5` |
| 6. Тесты | пока не создан — `/learn go-web 06-authentication level 6` |

## Связанные материалы

- [Валидация и ошибки](../05-validation-and-errors/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [06 · Аутентификация и безопасность (Rust web)](../../../rust-web/modules/06-authentication/overview.ru.md)
- [11 · Надёжность (Go web)](../11-reliability/overview.ru.md)
