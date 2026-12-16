---
title: "Exercises: RPC and gRPC"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
status: draft
updated: 2026-12-16
---

# Exercises: RPC and gRPC

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Choosing a style

A mobile application calls a public API which third-party developers use too. What to choose?

<details><summary>Hint</summary>

Who are the clients?

</details>

<details><summary>Solution</summary>

REST with OpenAPI outside; gRPC between internal services.

</details>

## 2. Size

Work out what changes in `size.py` if `customer` becomes 20 characters long.

<details><summary>Hint</summary>

A string is encoded as a length and bytes.

</details>

<details><summary>Solution</summary>

protobuf grows by 17 bytes (3 → 20 characters), JSON by 17 too: the gain of protobuf in absolute bytes is the same, in percent smaller.

</details>

## 3. The path

What is the path of the `Get` method of the `Users` service from the `acme.users.v1` package?

<details><summary>Hint</summary>

Package, service, method.

</details>

<details><summary>Solution</summary>

`/acme.users.v1.Users/Get`

</details>
