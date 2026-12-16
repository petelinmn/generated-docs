---
title: "Упражнения: стриминг"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
status: draft
updated: 2026-12-16
---

# Упражнения: стриминг

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Только чётные

Измените `Countdown`, чтобы отдавать чётные числа.

<details><summary>Подсказка</summary>

Условие перед записью.

</details>

<details><summary>Решение</summary>

```csharp
for (var i = request.Value; i > 0; i--)
    if (i % 2 == 0)
        await responses.WriteAsync(new Number { Value = i });
```

</details>

## 2. Среднее

Верните среднее клиентского потока в Python.

<details><summary>Подсказка</summary>

Считайте количество.

</details>

<details><summary>Решение</summary>

```python
values = [n.value for n in request_iterator]
return pb.Number(value=sum(values) // len(values))
```
Для пустого потока добавьте проверку.

</details>

## 3. Возобновление

Как клиенту продолжить подписку после обрыва?

<details><summary>Подсказка</summary>

Позиция в запросе.

</details>

<details><summary>Решение</summary>

Каждое сообщение несёт номер или токен; новый запрос содержит `after = последний обработанный`.

</details>
