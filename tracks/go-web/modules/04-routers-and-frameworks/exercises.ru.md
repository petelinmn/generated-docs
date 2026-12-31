---
title: "Упражнения: 04 · chi, Gin и Echo"
lang: ru
track: go-web
kind: module
doc: exercises
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# Упражнения: 04 · chi, Gin и Echo

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Защита списка маршрутов

**Задача:** на chi выведите все маршруты под `/admin` без middleware.

<details>
<summary>Подсказка</summary>


`chi.Walk` и длина списка middleware.


</details>

<details>
<summary>Решение</summary>


```go
chi.Walk(r, func(method, route string, _ http.Handler, mw ...func(http.Handler) http.Handler) error {
	if strings.HasPrefix(route, "/admin") && len(mw) == 0 {
		return fmt.Errorf("unprotected: %s %s", method, route)
	}
	return nil
})
```

Число middleware не доказывает, что среди них есть проверка прав: надёжнее тест с запросом без токена.


</details>

## 2. 405 в Gin

**Задача:** сделайте так, чтобы неверный метод давал 405.

<details>
<summary>Решение</summary>


```go
r.HandleMethodNotAllowed = true
```


</details>

## 3. Свой тип обработчика

**Задача:** получите на стандартной библиотеке обработчики, возвращающие `error`, как в Echo.

<details>
<summary>Подсказка</summary>


Тип-функция с методом `ServeHTTP`.


</details>

<details>
<summary>Решение</summary>


```go
type handler func(http.ResponseWriter, *http.Request) error

func (h handler) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	if err := h(w, r); err != nil {
		writeError(w, err)
	}
}
```


</details>
