---
title: "Exercises: protocol Buffers"
lang: en
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
status: draft
updated: 2026-12-16
---

# Exercises: protocol Buffers

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A user message

Describe `User`: identifier, email, optional age, a list of roles.

<details><summary>Hint</summary>

`optional`, `repeated`.

</details>

<details><summary>Solution</summary>

```protobuf
message User {
  int64 id = 1;
  string email = 2;
  optional uint32 age = 3;
  repeated string roles = 4;
}
```

</details>

## 2. A contact

Add a choice between phone and email for notifications.

<details><summary>Hint</summary>

`oneof`.

</details>

<details><summary>Solution</summary>

```protobuf
oneof contact {
  string phone = 5;
  string mail = 6;
}
```

</details>

## 3. The zero value

Why is `PAID = 0` a bad design?

<details><summary>Hint</summary>

What does an unset field mean?

</details>

<details><summary>Solution</summary>

An unset status would read as "paid". Zero must mean "not specified".

</details>
