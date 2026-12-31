---
title: "07 · Contract and OpenAPI: advanced"
lang: en
track: go-web
kind: module
doc: advanced
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Contract and OpenAPI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [middleware](../03-middleware/basics.en.md) · **Time:** ~1 h

## Checking requests against the contract

```go
package main

import (
	"context"
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"strings"

	middleware "github.com/oapi-codegen/nethttp-middleware"

	"demo/api"
)

type Shop struct{}

func (Shop) ListTeas(context.Context, api.ListTeasRequestObject) (api.ListTeasResponseObject, error) {
	return api.ListTeas200JSONResponse{}, nil
}

func (Shop) CreateTea(_ context.Context, r api.CreateTeaRequestObject) (api.CreateTeaResponseObject, error) {
	return api.CreateTea201JSONResponse{Id: 1, Name: r.Body.Name, Price: r.Body.Price}, nil
}

func send(handler http.Handler, body string) {
	r := httptest.NewRequest("POST", "/teas", strings.NewReader(body))
	r.Header.Set("Content-Type", "application/json")
	w := httptest.NewRecorder()
	handler.ServeHTTP(w, r)
	fmt.Println(w.Code, strings.TrimSpace(w.Body.String()))
}

func main() {
	plain := api.Handler(api.NewStrictHandler(Shop{}, nil))
	spec, err := api.GetSpec()
	if err != nil {
		log.Fatal(err)
	}
	spec.Servers = nil // match by the path only, whatever the host is
	checked := middleware.OapiRequestValidatorWithOptions(spec, &middleware.Options{
		ErrorHandler: func(w http.ResponseWriter, message string, status int) {
			w.Header().Set("Content-Type", "application/problem+json")
			w.WriteHeader(status)
			first, _, _ := strings.Cut(message, "\n")
			json.NewEncoder(w).Encode(api.Problem{Title: first, Status: status})
		},
	})(plain)

	for _, body := range []string{`{"name":"x","price":-5}`, `{"name":"Sencha","price":450,"colour":"green"}`} {
		send(plain, body)
		send(checked, body)
	}
}
```

```text
201 {"id":1,"name":"x","price":-5}
400 {"status":400,"title":"request body has an error: doesn't match schema #/components/schemas/NewTea: Error at \"/name\": minimum string length is 2"}
201 {"id":1,"name":"Sencha","price":450}
400 {"status":400,"title":"request body has an error: doesn't match schema #/components/schemas/NewTea: property \"colour\" is unsupported"}
```

Without the middleware both the price `-5` and an unfamiliar field passed: the created code only parsed the JSON. The middleware compares the path, parameters and body with the schema before the handler. Rules that need a database ("the name is taken") stay in the handler.

`spec.Servers = nil` is needed if the file contains a server address: otherwise a request with another `Host` gets 404.

## Breaking changes

The field `origin` was made required:

```bash
sed 's/required: \[name, price\]/required: [name, price, origin]/' openapi.yaml > next.yaml
oasdiff breaking openapi.yaml next.yaml --format singleline --color never || true
```

```text
1 changes: 1 error, 0 warning, 0 info
error at next.yaml, in API POST /teas the request property `origin` became required [request-property-became-required].
```

An old application does not send it and breaks. The check compares the file of a branch with the file of `main` in CI; with `--fail-on ERR` it ends with an error.

| Change | For a request | For an answer |
|---|---|---|
| a new optional field | allowed | allowed if the client tolerates unfamiliar fields |
| a new required field | breaks | allowed |
| removing a field | usually allowed | breaks |
| narrowing limits | breaks | allowed |
| a new `enum` value | allowed | may break |

## The created code does not lag behind

In CI create the code again and check that nothing has changed:

```bash
go generate ./...
git diff --exit-code
```

For this the package `api` has the line `//go:generate go tool oapi-codegen -config config.yaml openapi.yaml`.

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [OpenAPI in Rust](../../../rust-web/modules/07-openapi/overview.en.md)

## Sources

- [nethttp-middleware](https://github.com/oapi-codegen/nethttp-middleware)
- [oasdiff: breaking changes](https://github.com/oasdiff/oasdiff/blob/main/docs/BREAKING-CHANGES.md)
