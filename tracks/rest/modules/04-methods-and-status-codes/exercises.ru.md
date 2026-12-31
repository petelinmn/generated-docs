---
title: "Упражнения: 04 · Методы и коды ответа"
lang: ru
track: rest
kind: module
doc: exercises
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 04 · Методы и коды ответа

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Все упражнения выполняются на сервере из [базовой теории](basics.ru.md).

## 1. 🟢 Замена и правка

**Задача:** у товара 1 поменяйте только цену двумя способами: `PUT` и `PATCH`.

<details><summary>Подсказка</summary>

Для `PUT` сначала прочитайте товар.

</details>

<details><summary>Решение</summary>

```bash
curl http://127.0.0.1:8765/products/1
curl -X PUT http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' \
     -d '{"name": "Sencha", "price": 480, "note": "spring harvest"}'
curl -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"price": 480}'
```

`PUT` требует повторить все поля, иначе они пропадут.

</details>

## 2. 🟡 Проверить значения

**Задача:** цена должна быть положительным целым, название — непустой строкой, других полей кроме `note` быть не должно. Иначе `422`, причём и для `PUT`, и для `PATCH`.

<details><summary>Подсказка</summary>

Напишите одну функцию проверки итогового объекта.

</details>

<details><summary>Решение</summary>

```python
def valid(product):
    return (set(product) <= {"name", "price", "note"}
            and isinstance(product.get("name"), str) and product["name"] != ""
            and type(product.get("price")) is int and product["price"] > 0)

# in do_PUT, after the 400 check:
        if not valid(data):
            return self.send_json(422, {"error": "invalid product"})

# in do_PATCH, instead of the required fields check:
        if not valid(updated):
            return self.send_json(422, {"error": "invalid product"})
```

`type(...) is int` отсекает `true`, который в Python тоже `int`.

</details>

## 3. 🔴 Рекурсивный Merge Patch

**Задача:** замените объединение в `do_PATCH` алгоритмом из [экспертной теории](expert.ru.md) и проверьте на вложенном объекте.

<details><summary>Подсказка</summary>

Функция возвращает новый объект и не меняет исходный.

</details>

<details><summary>Решение</summary>

```python
def merge_patch(target, patch):
    if not isinstance(patch, dict):
        return patch
    result = dict(target) if isinstance(target, dict) else {}
    for name, value in patch.items():
        if value is None:
            result.pop(name, None)
        else:
            result[name] = merge_patch(result.get(name), value)
    return result

# in do_PATCH:
        updated = merge_patch(products[key], data)
```

Копия на каждом уровне гарантирует, что отклонённый патч не изменит хранилище.

</details>
