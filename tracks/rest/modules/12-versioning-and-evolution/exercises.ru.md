---
title: "Упражнения: 12 · Версионирование и эволюция"
lang: ru
track: rest
kind: module
doc: exercises
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 12 · Версионирование и эволюция

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения используют код из [базовой теории](basics.ru.md).

## 1. 🟢 Классификация

**Задача:** совместимо ли: новый адрес `/v1/gifts`; `price` стал строкой; комментарий к заказу теперь не длиннее 100 символов (было 500)?

<details><summary>Подсказка</summary>

Продолжит ли работать прежний клиент?

</details>

<details><summary>Решение</summary>

Да; нет; нет — ужесточение проверки отклонит прежние запросы.

</details>

## 2. 🟡 Неизвестное значение

**Задача:** функция `label(status)` должна переводить `in_stock` и `sold_out`, а на прочее не падать.

<details><summary>Подсказка</summary>

Словарь со значением по умолчанию.

</details>

<details><summary>Решение</summary>

```python
def label(status):
    return {"in_stock": "In stock", "sold_out": "Sold out"}.get(status, "Check availability")
```

Значение по умолчанию не должно разрешать покупку: неизвестное состояние — не «в наличии».

</details>

## 3. 🔴 Расширить без версии

**Задача:** добавьте в `v1` валюту так, чтобы прежние клиенты работали.

<details><summary>Подсказка</summary>

Не меняйте `price`.

</details>

<details><summary>Решение</summary>

```python
def v1(p):
    return {"id": p["id"], "name": p["name"], "price": p["cents"], "currency": "USD",
            "status": p["status"]}
```

`price` остаётся числом. Но если у товара может быть другая валюта, старый клиент, не знающий о `currency`, покажет неверную цену: тогда такие товары ему не отдают или выпускают новую версию.

</details>
