---
title: "Упражнения: эволюция схемы"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
status: draft
updated: 2026-12-16
---

# Упражнения: эволюция схемы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Удаление поля

Удалите `name` (номер 2) правильно.

<details><summary>Подсказка</summary>

`reserved`.

</details>

<details><summary>Решение</summary>

```protobuf
reserved 2;
reserved "name";
```

</details>

## 2. Замена типа

Нужно заменить `int32 price` на сообщение `Money`. Как?

<details><summary>Подсказка</summary>

Нельзя менять тип на месте.

</details>

<details><summary>Решение</summary>

Добавить `Money price_v2 = N`, писать оба, перевести читателей, затем удалить старое и зарезервировать номер.

</details>

## 3. Проверка

Напишите тест совместимости в Python.

<details><summary>Подсказка</summary>

Сериализовать старым, разобрать новым.

</details>

<details><summary>Решение</summary>

```python
old = v1_pb2.User(id=1).SerializeToString()
assert v2_pb2.User.FromString(old).id == 1
```

</details>
