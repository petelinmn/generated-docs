---
title: "Упражнения: Проектирование API"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
status: draft
updated: 2026-12-16
---

# Упражнения: Проектирование API

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Фильтр

Добавьте фильтр по автору в список.

<details><summary>Подсказка</summary>

Поле запроса и токен.

</details>

<details><summary>Решение</summary>

```protobuf
string author = 3;
```
Токен действителен только для того же фильтра: сервер должен это проверять.

</details>

## 2. Маска

Как обновить только `year`?

<details><summary>Подсказка</summary>

`paths`.

</details>

<details><summary>Решение</summary>

```python
field_mask_pb2.FieldMask(paths=["year"])
```

</details>

## 3. Операция

Набросайте контракт экспорта, длящегося минуты.

<details><summary>Подсказка</summary>

Запуск и опрос.

</details>

<details><summary>Решение</summary>

```protobuf
rpc ExportBooks(ExportBooksRequest) returns (google.longrunning.Operation);
```
Клиент вызывает `GetOperation`, пока `done` не станет `true`.

</details>
