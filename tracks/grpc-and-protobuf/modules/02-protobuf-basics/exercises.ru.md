---
title: "Упражнения: protocol Buffers"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 02-protobuf-basics
part: 1
tags: [protobuf, serialization, schema, field-numbers]
status: draft
updated: 2026-12-16
---

# Упражнения: protocol Buffers

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сообщение пользователя

Опишите `User`: идентификатор, email, необязательный возраст, список ролей.

<details><summary>Подсказка</summary>

`optional`, `repeated`.

</details>

<details><summary>Решение</summary>

```protobuf
message User {
  int64 id = 1;
  string email = 2;
  optional uint32 age = 3;
  repeated string roles = 4;
}
```

</details>

## 2. Способ оплаты

Добавьте выбор между телефоном и email для уведомлений.

<details><summary>Подсказка</summary>

`oneof`.

</details>

<details><summary>Решение</summary>

```protobuf
oneof contact {
  string phone = 5;
  string mail = 6;
}
```

</details>

## 3. Нулевое значение

Почему `PAID = 0` — плохой дизайн?

<details><summary>Подсказка</summary>

Что означает незаданное поле?

</details>

<details><summary>Решение</summary>

Незаданный статус будет читаться как «оплачено». Ноль должен значить «не указано».

</details>
