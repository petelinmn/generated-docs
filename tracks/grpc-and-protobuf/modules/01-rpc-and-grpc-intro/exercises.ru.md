---
title: "Упражнения: RPC и gRPC"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 01-rpc-and-grpc-intro
part: 1
tags: [rpc, grpc, protobuf, http2, rest]
status: draft
updated: 2026-12-16
---

# Упражнения: RPC и gRPC

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Выбор стиля

Мобильное приложение обращается к публичному API, которым пользуются и сторонние разработчики. Что выбрать?

<details><summary>Подсказка</summary>

Кто клиенты?

</details>

<details><summary>Решение</summary>

REST с OpenAPI снаружи; gRPC между внутренними сервисами.

</details>

## 2. Размер

Посчитайте, что изменится в примере `size.py`, если `customer` станет длиной 20 символов.

<details><summary>Подсказка</summary>

Строка кодируется как длина и байты.

</details>

<details><summary>Решение</summary>

protobuf вырастет на 17 байт (3 → 20 символов), JSON — тоже на 17: выигрыш protobuf в абсолютных байтах тот же, в процентах меньше.

</details>

## 3. Путь

Каким будет путь метода `Get` сервиса `Users` из пакета `acme.users.v1`?

<details><summary>Подсказка</summary>

Пакет, сервис, метод.

</details>

<details><summary>Решение</summary>

`/acme.users.v1.Users/Get`

</details>
