---
title: "Exercises: 07 · Contract and OpenAPI"
lang: en
track: go-web
kind: module
doc: exercises
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Contract and OpenAPI

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The package `api` from [the basics](basics.en.md) is needed.

## 1. Serve the specification

**Task:** the server answers `GET /openapi.json` with the file it was created from.

<details>
<summary>Hint</summary>


`embedded-spec: true` and `api.GetSpec()`.


</details>

<details>
<summary>Solution</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"

	"demo/api"
)

func main() {
	spec, err := api.GetSpec()
	if err != nil {
		log.Fatal(err)
	}
	document, err := json.Marshal(spec)
	if err != nil {
		log.Fatal(err)
	}
	mux := http.NewServeMux()
	mux.HandleFunc("GET /openapi.json", func(w http.ResponseWriter, _ *http.Request) {
		w.Header().Set("Content-Type", "application/json")
		w.Write(document)
	})
	w := httptest.NewRecorder()
	mux.ServeHTTP(w, httptest.NewRequest("GET", "/openapi.json", nil))
	var read struct {
		OpenAPI string
		Paths   map[string]any
	}
	json.Unmarshal(w.Body.Bytes(), &read)
	fmt.Println(w.Code, read.OpenAPI, len(read.Paths), "path")
}
```

```text
200 3.0.3 1 path
```


</details>

## 2. A paged list

**Task:** add the parameters `limit` (1–100, 20 by default) and `after` to `listTeas`, and a cursor of the next page to the answer. Is this compatible?

<details>
<summary>Solution</summary>


```yaml
parameters:
  - {name: limit, in: query, schema: {type: integer, minimum: 1, maximum: 100, default: 20}}
  - {name: after, in: query, schema: {type: string}}
```

The parameters are compatible: they are optional. But turning the array of the answer into an object `{items, next}` is a breaking change: a new operation is needed or a `Link` header with the address of the next page.


</details>

## 3. Check answers in tests

**Task:** think up a test that notices that the server does not answer by the contract.

<details>
<summary>Hint</summary>


`openapi3filter.ValidateResponse` from kin-openapi.


</details>

<details>
<summary>Solution</summary>


In a test find the route by the specification (`gorillamux.NewRouter(spec)`, `FindRoute`), run the handler through `httptest`, pass the status, headers and body to `ValidateResponse`. Wrap all handler tests with it: then every answer received in them is checked.


</details>
