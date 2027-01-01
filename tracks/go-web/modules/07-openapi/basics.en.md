---
title: "07 · Contract and OpenAPI: basics"
lang: en
track: go-web
kind: module
doc: basics
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Contract and OpenAPI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-requests-and-responses/basics.en.md), [module 05](../05-validation-and-errors/basics.en.md) · **Time:** ~1 h

## What this module is about

Another team writes the stall's mobile application. It asks: which addresses are there, which fields are required, what comes in case of an error? A page in a wiki becomes outdated in a week. By the end of the module the reader can:

- describe an API with an OpenAPI file;
- create a server and a client from it;
- explain what the compiler checks and what it does not.

## Model: a drawing and two workshops

One workshop makes a door, another makes the frame. They fit each other only if both work from one **drawing**. Here the drawing is an OpenAPI file: addresses, parameters, bodies, answers. It is called a **specification**. The order matters: first the drawing, then the saw. This approach is called **spec-first**.

```mermaid
flowchart LR
  S[openapi.yaml] --> G[oapi-codegen]
  G --> I[server interface]
  G --> C[client]
  I --> H[your handlers]
  S --> D[documentation]
  S --> V[request validation]
```

## Setup

In a Go project:

```bash
go get -tool github.com/oapi-codegen/oapi-codegen/v2/cmd/oapi-codegen@latest
go get github.com/oapi-codegen/runtime
```

The first command records the generator in `go.mod`: the whole team has one version. It is run as `go tool oapi-codegen`.

## The specification

The file `api/openapi.yaml`:

```yaml
openapi: "3.0.3"
info: {title: Tea Stall, version: "1.0.0"}
paths:
  /teas:
    get:
      operationId: listTeas
      parameters:
        - name: max_price
          in: query
          schema: {type: integer, minimum: 1}
      responses:
        "200":
          description: Teas sorted by name
          content:
            application/json:
              schema: {type: array, items: {$ref: "#/components/schemas/Tea"}}
    post:
      operationId: createTea
      requestBody:
        required: true
        content:
          application/json:
            schema: {$ref: "#/components/schemas/NewTea"}
      responses:
        "201":
          description: Created
          content:
            application/json:
              schema: {$ref: "#/components/schemas/Tea"}
        "409":
          description: The name is taken
          content:
            application/problem+json:
              schema: {$ref: "#/components/schemas/Problem"}
components:
  schemas:
    NewTea:
      type: object
      additionalProperties: false
      required: [name, price]
      properties:
        name: {type: string, minLength: 2, maxLength: 50}
        price: {type: integer, minimum: 1, description: Price in cents}
        origin: {type: string}
    Tea:
      allOf:
        - $ref: "#/components/schemas/NewTea"
        - type: object
          required: [id]
          properties:
            id: {type: integer, format: int64}
    Problem:
      type: object
      required: [title, status]
      properties:
        title: {type: string}
        status: {type: integer}
```

Walkthrough:

- `operationId` becomes the name of a method in Go.
- `required` lists the required fields. The others become pointers in Go: absence is distinguishable from an empty string.
- `$ref` refers to a **schema**, a description of one type, so as not to repeat it.
- `allOf` adds schemas: a tea is a new tea and a number.
- The error 409 is described on a par with success: the client knows in advance what comes.

## Generation

The file `api/config.yaml` chooses what to create:

```yaml
package: api
output: api.gen.go
generate:
  models: true
  std-http-server: true
  strict-server: true
  client: true
  embedded-spec: true
```

```bash
oapi-codegen -config config.yaml openapi.yaml
grep -A12 "^type NewTea struct" api.gen.go
grep -A8 "^type StrictServerInterface interface" api.gen.go
```

```text
type NewTea struct {
	Name   string  `json:"name"`
	Origin *string `json:"origin,omitempty"`

	// Price Price in cents
	Price int `json:"price"`
}

// Problem defines model for Problem.
type Problem struct {
	Status int    `json:"status"`
	Title  string `json:"title"`
}
type StrictServerInterface interface {

	// (GET /teas)
	ListTeas(ctx context.Context, request ListTeasRequestObject) (ListTeasResponseObject, error)

	// (POST /teas)
	CreateTea(ctx context.Context, request CreateTeaRequestObject) (CreateTeaResponseObject, error)
}
```

`strict-server` gives methods that take a ready structure and return one of the described answers. Parsing JSON and writing the status are inside the created code. The file `api.gen.go` is kept in Git and not edited.

## The server and the client

```go
package main

import (
	"cmp"
	"context"
	"fmt"
	"log"
	"net/http"
	"net/http/httptest"
	"slices"
	"sync"

	"demo/api"
)

type Shop struct {
	mu   sync.Mutex
	teas []api.Tea
}

// The compiler checks that every operation of the contract is implemented.
var _ api.StrictServerInterface = (*Shop)(nil)

func (s *Shop) ListTeas(_ context.Context, r api.ListTeasRequestObject) (api.ListTeasResponseObject, error) {
	s.mu.Lock()
	defer s.mu.Unlock()
	found := api.ListTeas200JSONResponse{}
	for _, tea := range s.teas {
		if r.Params.MaxPrice == nil || tea.Price <= *r.Params.MaxPrice {
			found = append(found, tea)
		}
	}
	slices.SortFunc(found, func(a, b api.Tea) int { return cmp.Compare(a.Name, b.Name) })
	return found, nil
}

func (s *Shop) CreateTea(_ context.Context, r api.CreateTeaRequestObject) (api.CreateTeaResponseObject, error) {
	s.mu.Lock()
	defer s.mu.Unlock()
	for _, tea := range s.teas {
		if tea.Name == r.Body.Name {
			return api.CreateTea409ApplicationProblemPlusJSONResponse{Title: "name is taken", Status: 409}, nil
		}
	}
	tea := api.Tea{Id: int64(len(s.teas) + 1), Name: r.Body.Name, Price: r.Body.Price, Origin: r.Body.Origin}
	s.teas = append(s.teas, tea)
	return api.CreateTea201JSONResponse(tea), nil
}

func main() {
	handler := api.Handler(api.NewStrictHandler(&Shop{}, nil))
	server := httptest.NewServer(handler)
	defer server.Close()

	client, err := api.NewClientWithResponses(server.URL)
	if err != nil {
		log.Fatal(err)
	}
	ctx := context.Background()
	for _, tea := range []api.NewTea{{Name: "Sencha", Price: 450}, {Name: "Assam", Price: 300}, {Name: "Sencha", Price: 500}} {
		answer, err := client.CreateTeaWithResponse(ctx, tea)
		if err != nil {
			log.Fatal(err)
		}
		switch {
		case answer.JSON201 != nil:
			fmt.Println("created", answer.JSON201.Id, answer.JSON201.Name)
		case answer.ApplicationproblemJSON409 != nil:
			fmt.Println("refused:", answer.ApplicationproblemJSON409.Title)
		}
	}
	limit := 400
	cheap, err := client.ListTeasWithResponse(ctx, &api.ListTeasParams{MaxPrice: &limit})
	if err != nil {
		log.Fatal(err)
	}
	fmt.Println(cheap.StatusCode(), len(*cheap.JSON200), (*cheap.JSON200)[0].Name)

	raw, _ := http.Get(server.URL + "/teas?max_price=cheap")
	fmt.Println("wrong type of a parameter:", raw.StatusCode)
}
```

```text
created 1 Sencha
created 2 Assam
refused: name is taken
200 1 Assam
wrong type of a parameter: 400
```

Walkthrough:

- `var _ api.StrictServerInterface = (*Shop)(nil)` is a check during the build: all operations are implemented.
- An answer with a code absent from the contract cannot be returned: there is no type for it.
- The client is created from the same file: `JSON201` and `ApplicationproblemJSON409` are parsed bodies, one of them is filled.
- `max_price=cheap` is rejected before the handler: the parameter is not a number.

If an operation is forgotten, the program does not build:

```text
main.go:16:27: cannot use Shop{} (value of struct type Shop) as api.StrictServerInterface value in argument to api.NewStrictHandler: Shop does not implement api.StrictServerInterface (missing method CreateTea)
```

## When to use

| Criterion | Spec-first | Description from code (swag, Huma) | gRPC |
|---|---|---|---|
| discussion before code | yes | no | yes |
| source of truth | a file | code | a `.proto` file |
| a client in a browser | yes | yes | through a proxy |
| manual work | YAML | annotations | a description of messages |

## Try it yourself

<details>
<summary>Add `DELETE /teas/{id}` with the answers 204 and 404 to the specification and create the code.</summary>


The build breaks until `Shop` has the method `DeleteTea`. The compiler has made the to-do list.


</details>

<details>
<summary>Send a tea with the price `-5`.</summary>


It is created: the generator checks types and not `minimum`. This is fixed in [advanced](advanced.en.md).


</details>

## Beginner mistakes

- ❌ Editing `api.gen.go` → ✅ change the YAML and create it again.
- ❌ Describing only the answer 200 → ✅ all codes the server returns.
- ❌ Considering constraints checked → ✅ validation middleware.
- ❌ Not keeping the specification in the repository → ✅ next to the code, changes through a PR.

## Summary

- A contract is a common drawing for the server and clients.
- The generator takes over parsing, types and the client.
- The compiler checks completeness but not constraints on values.

**Next:** the created client uses `http.Client`. How to set it up so that someone else's failure does not become yours: [module 08](../08-http-client/overview.en.md).

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [OpenAPI in Rust](../../../rust-web/modules/07-openapi/overview.en.md)

## Sources

- [oapi-codegen](https://github.com/oapi-codegen/oapi-codegen)
- [OpenAPI 3.0.3](https://spec.openapis.org/oas/v3.0.3.html)
