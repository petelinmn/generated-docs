---
title: "Упражнения: тестирование и инструменты"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
status: draft
updated: 2026-12-16
---

# Упражнения: тестирование и инструменты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Тест deadline

Напишите проверку `DEADLINE_EXCEEDED`.

<details><summary>Подсказка</summary>

Задержка в обработчике.

</details>

<details><summary>Решение</summary>

```python
with pytest.raises(grpc.RpcError) as error:
    stub.SayHello(request, timeout=0.05)
assert error.value.code() == grpc.StatusCode.DEADLINE_EXCEEDED
```
Обработчик в тесте должен спать дольше, например `time.sleep(0.2)`.

</details>

## 2. CI

Напишите две команды проверки схемы для конвейера.

<details><summary>Подсказка</summary>

Сравнение с основной веткой.

</details>

<details><summary>Решение</summary>

```bash
buf lint
buf breaking --against '.git#branch=main'
```

</details>

## 3. Вызов

Как передать метаданные в `grpcurl`?

<details><summary>Подсказка</summary>

Флаг `-H`.

</details>

<details><summary>Решение</summary>

```bash
grpcurl -plaintext -H 'authorization: Bearer <token>' HOST:PORT list
```

</details>
