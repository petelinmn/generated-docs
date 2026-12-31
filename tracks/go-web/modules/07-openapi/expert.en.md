---
title: "07 · Contract and OpenAPI: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# 07 · Contract and OpenAPI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What the generator creates

| The `generate` parameter | Result |
|---|---|
| `models` | structures of schemas and parameters |
| `std-http-server` | routes for `ServeMux` |
| `chi-server`, `gin-server`, `echo-server` | the same for frameworks |
| `strict-server` | methods "a structure in, an answer out" |
| `client` | a client; `…WithResponse` parses bodies |
| `embedded-spec` | the specification inside the program, `GetSpec()` |

Extensions in YAML: `x-go-type` substitutes your type, `x-go-name` a name, `x-oapi-codegen-extra-tags` adds tags.

## How types get into Go

| OpenAPI | Go |
|---|---|
| a required field | a value |
| an optional one | a pointer and `omitempty` |
| `nullable` | a pointer; absence and `null` are not distinguished without the setting `nullable-type` |
| `format: int64`, `uuid`, `date-time` | `int64`, `openapi_types.UUID`, `time.Time` |
| `oneOf` | a structure with methods `As…`, `From…` |
| `additionalProperties: true` | a `map` in the field `AdditionalProperties` |

## Versions of an API

- Compatible changes need no version.
- Incompatible ones: a new path `/v2` or a new operation next to the old one.
- The old one is marked `deprecated: true`, the term is announced with the headers `Deprecation` and `Sunset`, and you watch who uses it.

## Gotchas

- The generator reads 3.0 more completely than 3.1: check the support before choosing a version.
- `required` does not forbid an empty string: `minLength: 1` is needed.
- `additionalProperties: false` together with `allOf` rejects the fields of the neighbouring schema: an object must not say "only my fields" if it is extended. Here it concerns `Tea` when answers are checked.
- A `strict` handler does not see the `http.Request`: headers, the IP and the user are passed through `context` or contract parameters.
- Checking answers is expensive: turn it on in tests.
- An open specification shows internal addresses: keep them in a separate file.

## Interview questions

<details>
<summary>How does spec-first differ from code-first?</summary>


The source of truth is a file agreed on before the code and not annotations.


</details>

<details>
<summary>What does `oapi-codegen` check itself?</summary>


Types and the presence of required parameters; schema constraints are not checked.


</details>

<details>
<summary>How do you keep the specification from lagging behind?</summary>


Create code in CI and compare with Git, check answers in tests.


</details>

<details>
<summary>Which changes break clients?</summary>


A new required request field, removal of an answer field, narrower limits.


</details>

<details>
<summary>Do you keep the created code in Git?</summary>


Yes: a build does not need the generator, changes are visible in a PR.


</details>

<details>
<summary>Why is an optional field a pointer?</summary>


To distinguish absence from a zero value.


</details>

<details>
<summary>When is gRPC better?</summary>


Internal services, streams, strict types, many languages.


</details>

<details>
<summary>How do you describe errors?</summary>


A common `application/problem+json` schema for all operations.


</details>

<details>
<summary>How do you test a client without a server?</summary>


Implement the created server interface with a stub or start a mock from the file.


</details>

<details>
<summary>How do you remove an old operation?</summary>


Mark it, measure the usage, warn, delete.


</details>

## Code review checklist

- The YAML is changed and not the created code.
- All answers with errors are described.
- There are limits on length and size.
- The check for breaking changes passed.
- `operationId`s are clear and stable.

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [OpenAPI in Rust](../../../rust-web/modules/07-openapi/overview.en.md)

## Sources

- [oapi-codegen: configuration](https://github.com/oapi-codegen/oapi-codegen/blob/main/README.md)
- [RFC 8594: Sunset](https://www.rfc-editor.org/rfc/rfc8594)
