---
title: "Exercises: 11 · OpenAPI and the contract"
lang: en
track: rest
kind: module
doc: exercises
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · OpenAPI and the contract

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · **Exercises**

> Solve them yourself before opening the hints. The exercises extend the file from the [basics](basics.en.md) and are checked by the linter.

## 1. 🟢 One more response

**Task:** describe `401` for `GET /products/{id}`.

<details><summary>Hint</summary>

Use the ready response from `components`.

</details>

<details><summary>Solution</summary>

```yaml
        "401":
          $ref: "#/components/responses/Problem"
```

</details>

## 2. 🟡 The input model

**Task:** a schema of a new product: name and price are required, the price is positive, extra fields are forbidden.

<details><summary>Hint</summary>

`required`, `minimum`, `additionalProperties`.

</details>

<details><summary>Solution</summary>

```yaml
    NewProduct:
      type: object
      additionalProperties: false
      required: [name, price]
      properties:
        name:
          type: string
          minLength: 1
        price:
          type: integer
          minimum: 1
```

</details>

## 3. 🔴 The create operation

**Task:** add `POST /products` with responses `201` (with `Location`) and `422`.

<details><summary>Hint</summary>

`requestBody` refers to `NewProduct`.

</details>

<details><summary>Solution</summary>

```yaml
  /products:
    post:
      operationId: createProduct
      summary: Create a product
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: "#/components/schemas/NewProduct"
      responses:
        "201":
          description: Created
          headers:
            Location:
              schema:
                type: string
          content:
            application/json:
              schema:
                $ref: "#/components/schemas/Product"
        "422":
          $ref: "#/components/responses/Problem"
```

Together with the schema from exercise 2 the linter accepts the document.

</details>
