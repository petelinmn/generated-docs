---
title: "Exercises: 01 · Inside net/http"
lang: en
track: go-web
kind: module
doc: exercises
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · Inside net/http

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. List and delete

**Task:** `GET /products` returns names alphabetically, `DELETE /products/{id}` returns 204 or 404.

<details>
<summary>Hint</summary>


`map` iteration is unordered: sort.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"fmt"
	"net/http"
	"net/http/httptest"
	"slices"
	"strings"
)

func main() {
	products := map[string]string{"1": "Sencha", "2": "Assam"}
	mux := http.NewServeMux()
	mux.HandleFunc("GET /products", func(w http.ResponseWriter, r *http.Request) {
		names := make([]string, 0, len(products))
		for _, name := range products {
			names = append(names, name)
		}
		slices.Sort(names)
		fmt.Fprint(w, strings.Join(names, ","))
	})
	mux.HandleFunc("DELETE /products/{id}", func(w http.ResponseWriter, r *http.Request) {
		if _, ok := products[r.PathValue("id")]; !ok {
			http.NotFound(w, r)
			return
		}
		delete(products, r.PathValue("id"))
		w.WriteHeader(http.StatusNoContent)
	})

	for _, target := range []string{"GET /products", "DELETE /products/1", "DELETE /products/1", "GET /products"} {
		var method, path string
		fmt.Sscan(target, &method, &path)
		rec := httptest.NewRecorder()
		mux.ServeHTTP(rec, httptest.NewRequest(method, path, nil))
		fmt.Println(target, rec.Code, strings.TrimSpace(rec.Body.String()))
	}
}
```

```text
GET /products 200 Assam,Sencha
DELETE /products/1 204 
DELETE /products/1 404 404 page not found
GET /products 200 Assam
```

In a server with parallel requests the `map` is protected by a mutex.


</details>

## 2. A counter per path

**Task:** a handler type counting hits per path, safe for concurrency.

<details>
<summary>Hint</summary>


`sync.Mutex` and `map[string]int`.


</details>

<details>
<summary>Solution</summary>


```go
type Hits struct {
	mu   sync.Mutex
	data map[string]int
}

func (h *Hits) ServeHTTP(w http.ResponseWriter, r *http.Request) {
	h.mu.Lock()
	defer h.mu.Unlock()
	h.data[r.URL.Path]++
	fmt.Fprint(w, h.data[r.URL.Path])
}
```


</details>

## 3. Stopping on a signal

**Task:** start a server and stop it on `Ctrl+C`, waiting for requests.

<details>
<summary>Hint</summary>


`signal.NotifyContext` and `Shutdown`.


</details>

<details>
<summary>Solution</summary>


```go
ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
defer stop()

server := &http.Server{Addr: ":8080", Handler: mux, ReadHeaderTimeout: 5 * time.Second}
go func() {
	if err := server.ListenAndServe(); !errors.Is(err, http.ErrServerClosed) {
		log.Fatal(err)
	}
}()

<-ctx.Done()
shutdownCtx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
defer cancel()
if err := server.Shutdown(shutdownCtx); err != nil {
	log.Print(err)
}
```


</details>

## 4. Static files

**Task:** serve files from the `static` folder under the `/static/` prefix.

<details>
<summary>Hint</summary>


`http.FileServerFS`, `os.DirFS`, `http.StripPrefix`.


</details>

<details>
<summary>Solution</summary>


```go
mux.Handle("GET /static/", http.StripPrefix("/static/", http.FileServerFS(os.DirFS("static"))))
```


</details>
