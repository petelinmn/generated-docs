---
title: "Упражнения: 08 · HTTP-клиент"
lang: ru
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

# Упражнения: 08 · HTTP-клиент

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Токен и подделка сети

**Задача:** напишите слой, который добавляет `Authorization`, и проверьте его без сервера.

<details>
<summary>Подсказка</summary>


Функция-тип с методом `RoundTrip`; запрос копируйте.


</details>

<details>
<summary>Решение</summary>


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

## 2. Скачать файл с пределом

**Задача:** скачать картинку не больше 5 МБ; больший файл — ошибка, а не обрезанная картинка.

<details>
<summary>Подсказка</summary>


Читайте на один байт больше предела.


</details>

<details>
<summary>Решение</summary>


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

`Content-Length` проверяют первым, но верить ему нельзя: он может отсутствовать.


</details>

## 3. Кто съел время

**Задача:** запросы к поставщику иногда идут секунду. Как узнать, на что?

<details>
<summary>Решение</summary>


`httptrace.ClientTrace`: отметки `DNSDone`, `ConnectDone`, `TLSHandshakeDone`, `GotConn` (новое или повторное соединение), `GotFirstResponseByte`. Долгий DNS или TCP при `Reused: false` — пул мал. Долгое ожидание первого байта — медленный поставщик. Долгое ожидание `GotConn` без соединения — упёрлись в `MaxConnsPerHost`.


</details>
