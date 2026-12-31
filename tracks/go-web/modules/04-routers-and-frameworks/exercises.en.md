---
title: "Exercises: 04 · chi, Gin and Echo"
lang: en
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

# Exercises: 04 · chi, Gin and Echo

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Protecting a route list

**Task:** with chi, list all routes under `/admin` that have no middleware.

<details>
<summary>Hint</summary>


`chi.Walk` and the length of the middleware list.


</details>

<details>
<summary>Solution</summary>


```go
chi.Walk(r, func(method, route string, _ http.Handler, mw ...func(http.Handler) http.Handler) error {
	if strings.HasPrefix(route, "/admin") && len(mw) == 0 {
		return fmt.Errorf("unprotected: %s %s", method, route)
	}
	return nil
})
```

The number of middleware does not prove a permission check is among them: a test with a request without a token is more reliable.


</details>

## 2. 405 in Gin

**Task:** make a wrong method give 405.

<details>
<summary>Solution</summary>


```go
r.HandleMethodNotAllowed = true
```


</details>

## 3. Your own handler type

**Task:** get handlers returning `error`, as in Echo, with the standard library.

<details>
<summary>Hint</summary>


A function type with a `ServeHTTP` method.


</details>

<details>
<summary>Solution</summary>


```go
type handler func(http.ResponseWriter, *http.Request) error

func (h handler) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	if err := h(w, r); err != nil {
		writeError(w, err)
	}
}
```


</details>
