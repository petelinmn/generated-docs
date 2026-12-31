---
title: "07 · Contract and OpenAPI"
lang: en
track: go-web
kind: module
doc: overview
slug: 07-openapi
part: 2
levels: [1, 2, 3, 4]
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Contract and OpenAPI

🌐 [Русский](overview.ru.md) · **English**

> A contract is a file that records what an API accepts and what it answers. If code is created from it, it can hardly drift away from the server.

## In short

The module describes the stall's API in OpenAPI, creates a server and a client in Go from the file and checks requests against the same file.

## Key ideas

- The specification is written first and discussed before the code.
- `oapi-codegen` creates types, a server interface and a client.
- A missing operation is found by the compiler.
- Constraints (`minimum`, `minLength`) are checked by separate middleware.
- Breaking changes are found by a program and not by an attentive colleague.

## Minimal example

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

## When to use it and when not

| Task | Approach |
|---|---|
| an API for another team or a mobile application | OpenAPI, the specification first |
| an internal call between your own services | OpenAPI or [gRPC](../../../grpc-and-protobuf/overview.en.md) |
| a client chooses the fields itself | [GraphQL](../../../graphql/overview.en.md) |
| a page with HTML from the same server | no contract is needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a specification, generation, a server and a client |
| [2. Advanced](advanced.en.md) | checking requests, breaking changes, CI |
| [3. Expert](expert.en.md) | generator parameters, types, versions, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-web 07-openapi level 5` |
| 6. Tests | not created yet — `/learn go-web 07-openapi level 6` |

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [OpenAPI in Rust](../../../rust-web/modules/07-openapi/overview.en.md)
