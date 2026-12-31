---
title: "Упражнения: 06 · Аутентификация и безопасность"
lang: ru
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

# Упражнения: 06 · Аутентификация и безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Роли

**Задача:** два слоя middleware: узнать пользователя и потребовать роль `admin`.

<details>
<summary>Подсказка</summary>


Положите роль в `context` своим типом ключа.


</details>

<details>
<summary>Решение</summary>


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

Токены в коде — только для примера.


</details>

## 2. Одинаковое время входа

**Задача:** сделайте так, чтобы неизвестное имя проверялось так же долго, как неверный пароль.

<details>
<summary>Решение</summary>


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

## 3. Срок сессии

**Задача:** добавьте серверное время жизни сессии.

<details>
<summary>Решение</summary>


```go
type session struct {
	user    string
	expires time.Time
}
```

`currentUser` сравнивает `time.Now()` с `expires` и удаляет просроченную запись. `MaxAge` cookie не заменяет эту проверку: клиент может прислать cookie и позже.


</details>
