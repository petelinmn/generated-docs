---
title: "Упражнения: ошибки и дедлайны"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
status: draft
updated: 2026-12-16
---

# Упражнения: ошибки и дедлайны

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Не найдено

Бросьте ошибку для неизвестного пользователя.

<details><summary>Подсказка</summary>

`NotFound`.

</details>

<details><summary>Решение</summary>

```csharp
throw new RpcException(new Status(StatusCode.NotFound, $"user {id} not found"));
```

</details>

## 2. Обработка на клиенте

Перехватите только истёкший срок.

<details><summary>Подсказка</summary>

Фильтр `when`.

</details>

<details><summary>Решение</summary>

```csharp
catch (RpcException e) when (e.StatusCode == StatusCode.DeadlineExceeded)
```

</details>

## 3. Deadline в Python

Дайте вызову 0.3 секунды и напечатайте код.

<details><summary>Подсказка</summary>

`timeout` и `grpc.RpcError`.

</details>

<details><summary>Решение</summary>

```python
try:
    stub.SayHello(request, timeout=0.3)
except grpc.RpcError as error:
    print(error.code())
```

</details>
