---
title: "Упражнения: 07 · Коллекции"
lang: ru
track: rest
kind: module
doc: exercises
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Коллекции

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 меняют сервер из [базовой теории](basics.ru.md).

## 1. 🟢 Спроектировать запрос

**Задача:** чёрные и зелёные чаи не дороже 9 долларов, дешёвые первыми, только названия, по 10 штук. Цены в центах. Напишите адрес.

<details><summary>Подсказка</summary>

Фильтр, верхняя граница, сортировка, поля, размер.

</details>

<details><summary>Решение</summary>

```text
GET /products?kind=black,green&max_price=900&sort=price&fields=name&limit=10
```

Возможны и другие записи списка и границы; важно, чтобы она была одна на всё API.

</details>

## 2. 🟡 Верхняя граница цены

**Задача:** добавьте параметр `max_price`.

<details><summary>Подсказка</summary>

Добавьте имя в `ALLOWED` и фильтруйте до нарезки страницы.

</details>

<details><summary>Решение</summary>

```python
ALLOWED = {"limit", "offset", "cursor", "sort", "kind", "fields", "max_price"}
```

Перед `if "cursor" in query:`:

```python
    cap = number(query, "max_price", 10**9)
    items = [p for p in items if p["price"] <= cap]
```

</details>

## 3. 🔴 Общее количество

**Задача:** добавьте `total` — число элементов, подходящих под фильтры.

<details><summary>Подсказка</summary>

Считать нужно до применения курсора и смещения.

</details>

<details><summary>Решение</summary>

```python
    total = len(items)  # after filters, before the cursor
```

```python
    body = {"items": page, "total": total}
```

Вместе с решением 2 запрос `?max_price=900&sort=price` отвечает `"total": 3` и двумя товарами на странице.

</details>
