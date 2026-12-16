---
title: "Упражнения: метаданные и перехватчики"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
status: draft
updated: 2026-12-16
---

# Упражнения: метаданные и перехватчики

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Время вызова

Добавьте в серверный перехватчик измерение длительности.

<details><summary>Подсказка</summary>

`Stopwatch`.

</details>

<details><summary>Решение</summary>

```csharp
var sw = Stopwatch.StartNew();
try { return await next(request, context); }
finally { Console.WriteLine($"{context.Method} {sw.ElapsedMilliseconds} ms"); }
```

</details>

## 2. Проверка тенанта

Отклоните вызов без `x-tenant`.

<details><summary>Подсказка</summary>

`Unauthenticated` или `InvalidArgument`.

</details>

<details><summary>Решение</summary>

```csharp
if (context.RequestHeaders.GetValue("x-tenant") is null)
    throw new RpcException(new Status(StatusCode.InvalidArgument, "x-tenant is required"));
```

</details>

## 3. Метаданные в Python

Передайте язык клиента.

<details><summary>Подсказка</summary>

`metadata`.

</details>

<details><summary>Решение</summary>

```python
stub.SayHello(request, metadata=(("x-lang", "ru"),))
```

</details>
