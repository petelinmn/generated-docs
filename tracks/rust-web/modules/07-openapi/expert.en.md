---
title: "07 · OpenAPI: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# 07 · OpenAPI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Code from a specification

A foreign API with a ready specification is easier to call through a generated client. The `progenitor` crate builds it with a macro or in `build.rs`:

```rust
// build a client from someone else's specification at compile time
progenitor::generate_api!("supplier-openapi.json");

let client = Client::new("https://supplier.example");
let price = client.get_price("sencha").await?.into_inner();
```

> ⚠️ Verify: generating a client is shown from the documentation of `progenitor` and was not run.

A Rust server is generated from a specification too (`openapi-generator` with the `rust-axum` template), but more often it is written by hand and compared: a test matches the contract with the description from code.

| Approach | Pro | Con |
|---|---|---|
| a macro at build time | always fresh | a slow build, the code is not visible |
| generation into the repository | the code is visible in review | one must not forget to update |
| a handwritten client | only what is needed | a divergence from the contract |

## How utoipa works

The `derive` produces an implementation of `ToSchema` with a function that builds the description when called. Rust has no reflection, so the fields of a foreign type cannot be learnt: `#[schema(value_type = String)]` is given for it. For popular types (`uuid`, `chrono`, `rust_decimal`) the crate has features.

## API versions

- The path `/v1/…` is simple and visible in logs; `OpenApiRouter::nest` adds the prefix to the description as well.
- Two versions are two documents: schemas of the same name conflict in one file.
- An outdated operation is marked with `#[deprecated]` on the function: `deprecated: true` appears in the description.

## Gotchas

- Two different structs named `Item` in different modules give one schema, and the second silently replaces the first. `#[schema(as = orders::Item)]` helps.
- A recursive type needs `#[schema(no_recursion)]`, otherwise building overflows the stack.
- `u64` in JSON loses precision in JavaScript above 2⁵³: large numbers are given as strings.
- An open specification shows internal addresses. Service routes are added with an ordinary `route` and not through `routes!`.
- The description of `200` stays right while the body does not if the handler returns `impl IntoResponse`: check the response against the schema in a test.

## Interview questions

<details>
<summary>What does OpenAPI give besides a documentation page?</summary>


Clients, compatibility checks, stubs and contract tests.


</details>

<details>
<summary>Code from a specification or a specification from code?</summary>


The former when the contract is shared and agreed in advance; the latter when one team owns the API.


</details>

<details>
<summary>Does `utoipa` check response codes?</summary>


No, a person writes them.


</details>

<details>
<summary>Does `maximum` in a schema protect from big numbers?</summary>


No, it is a description; a check in code is needed.


</details>

<details>
<summary>Which changes break clients?</summary>


Removing operations and response fields, new mandatory request fields, changing a type.


</details>

<details>
<summary>Why keep the specification in the repository?</summary>


So that contract changes pass review and an automatic check.


</details>

<details>
<summary>What is an `operationId`?</summary>


A unique name of an operation; names of client methods are taken from it.


</details>

<details>
<summary>How to describe a type of a foreign crate?</summary>


`value_type` or your own wrapper with `ToSchema`.


</details>

<details>
<summary>How to mark an operation as outdated?</summary>


`#[deprecated]` and a shutdown date in the description.


</details>

<details>
<summary>Why does `oneOf` need a discriminator field?</summary>


Without it the client has to guess the variant by the set of fields.


</details>

## Code review checklist

- All response codes are described, errors included.
- The `operationId` is stable.
- Schema constraints are checked in code too.
- `openapi.json` is updated, there are no incompatible changes or they are justified.
- Service routes did not get into the public description.

## Related materials

- [Errors and validation](../05-errors-and-validation/overview.en.md)
- [Authentication and security](../06-authentication/overview.en.md)
- [OpenAPI in ASP.NET Core](../../../aspnet-core/modules/11-openapi-and-versioning/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [progenitor](https://docs.rs/progenitor/latest/progenitor/)
- [utoipa: features](https://docs.rs/utoipa/6.0.0/utoipa/#crate-features)
- [OpenAPI: discriminator](https://spec.openapis.org/oas/v3.1.0.html#discriminator-object)
