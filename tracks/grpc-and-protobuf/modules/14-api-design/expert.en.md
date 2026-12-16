---
title: "API design: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# API design: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Idempotent creation

The client sends a `request_id`; a repeat with the same value returns the earlier result. This makes [retries](../09-retries-and-resilience/basics.en.md) safe.

## Why not an offset

A token by the last key does not skip or repeat rows on inserts and does not slow down on far pages, unlike an offset.

## Versioning

The major version is in the package; compatible changes stay inside a version; breaking ones make a new package, and both versions work in parallel.

## Reference

| Method | Request | Response |
|---|---|---|
| `Get` | a name or id | the resource |
| `List` | `page_size`, `page_token`, filter | a list, `next_page_token` |
| `Create` | the resource, `request_id` | the resource |
| `Update` | the resource, `update_mask` | the resource |
| `Delete` | an id | empty or the resource |

| Ready type | Use |
|---|---|
| `Timestamp`, `Duration` | time |
| `FieldMask` | which fields to change |
| `Empty` | no data (your own empty response is better) |

## Gotchas

### Gotcha 1. `List` without pagination

Adding it later is a breaking change of behavior.

### Gotcha 2. A resource as the request

There is nowhere to add method parameters.

### Gotcha 3. `Update` without a mask

A client with an old schema zeroes new fields.

## Code review checklist

- [ ] A package with a version
- [ ] Own Request and Response
- [ ] Lists are paginated with a cap
- [ ] Update with a mask
- [ ] Creation is idempotent
- [ ] Long work is an operation
- [ ] Errors have clear codes

## Code review example 1: The first version of a service

Bad:

```protobuf
service Books {
  rpc GetAll(google.protobuf.Empty) returns (BookList);
  rpc Save(Book) returns (google.protobuf.Empty);
}
```

Reviewer's notes: no package with a version; `GetAll` without pages; `Save` mixes creation and change and leaves no room for parameters; the response is empty, the client will not learn the assigned id.

Better:

```protobuf
package library.v1;

service LibraryService {
  rpc ListBooks(ListBooksRequest) returns (ListBooksResponse);
  rpc CreateBook(CreateBookRequest) returns (Book);
  rpc UpdateBook(UpdateBookRequest) returns (Book);
}
```

## Interview questions

**1. Why own Request and Response?**

<details><summary>Answer</summary>

To extend without breaking.

</details>

**2. How to do pagination?**

<details><summary>Answer</summary>

`page_size`, `page_token`, `next_page_token`.

</details>

**3. Why is the token opaque?**

<details><summary>Answer</summary>

The server is free to change its contents.

</details>

**4. What is FieldMask?**

<details><summary>Answer</summary>

A list of field paths to update.

</details>

**5. What is a long-running operation?**

<details><summary>Answer</summary>

An object tracking execution.

</details>

**6. Trick: does an empty page mean the end?**

<details><summary>Answer</summary>

No, the end is an empty `next_page_token`.

</details>

**7. How to make creation idempotent?**

<details><summary>Answer</summary>

A request identifier.

</details>

**8. Where is the API version?**

<details><summary>Answer</summary>

In the package name.

</details>

**9. Why is `Empty` in a response bad?**

<details><summary>Answer</summary>

Fields cannot be added without changing the type.

</details>

**10. What does the server limit in `List`?**

<details><summary>Answer</summary>

The maximum page size.

</details>

## Cheat sheet

```text
package name.v1; XxxRequest/XxxResponse per method
List: page_size, page_token, next_page_token (opaque, capped)
Update: FieldMask; Create: request_id
minutes of work -> long-running operation
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Google API Improvement Proposals](https://google.aip.dev/general)
- [AIP-158: Pagination](https://google.aip.dev/158)
- [AIP-134: Update](https://google.aip.dev/134)
- [AIP-151: Long-running operations](https://google.aip.dev/151)
- [Buf style guide](https://buf.build/docs/best-practices/style-guide/)
