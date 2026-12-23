---
title: "Упражнения: Данные в микросервисах"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 04-data-management
part: 1
tags: [data, database-per-service, api-composition, replication, eventual-consistency, cqrs]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Данные в микросервисах

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Пакетная композиция

**Задача:** Реализуйте функцию, которая для списка заказов за один вызов `get_many` получает имена клиентов и возвращает пары (заказ, имя).

**Ожидаемый результат:**

[(1, 'Ada'), (2, 'Linus'), (3, 'Ada')] calls = 1

<details><summary>Подсказка</summary>

Соберите множество уникальных `customer_id`, вызовите `get_many` один раз и сопоставьте.

</details>

<details><summary>Решение</summary>

```python
CUSTOMERS = {1: "Ada", 2: "Linus"}
calls = 0

def get_many(ids):
    global calls
    calls += 1
    return {i: CUSTOMERS[i] for i in ids}

def compose(orders):
    names = get_many({o["customer_id"] for o in orders})
    return [(o["id"], names[o["customer_id"]]) for o in orders]

orders = [{"id": 1, "customer_id": 1}, {"id": 2, "customer_id": 2}, {"id": 3, "customer_id": 1}]
print(compose(orders), "calls =", calls)
```

```text
[(1, 'Ada'), (2, 'Linus'), (3, 'Ada')] calls = 1
```

Число вызовов зависит от числа уникальных клиентов только в размере набора, но не от числа заказов.

</details>

## 2. 🟡 Версия реплики

**Задача:** Защитите реплику от устаревших событий: событие применяется, только если его версия выше текущей.

**Ожидаемый результат:**

after old event: Ada Lovelace (v2)

<details><summary>Подсказка</summary>

Храните вместе с именем номер версии и сравнивайте.

</details>

<details><summary>Решение</summary>

```python
replica = {"id": 1, "name": "Ada", "version": 1}

def apply(event):
    if event["version"] <= replica["version"]:
        return
    replica["name"], replica["version"] = event["name"], event["version"]

apply({"name": "Ada Lovelace", "version": 2})
apply({"name": "Ada", "version": 1})          # a late, stale event
print("after old event:", replica["name"], f"(v{replica['version']})")
```

```text
after old event: Ada Lovelace (v2)
```

Версия делает обновление устойчивым и к повтору, и к нарушению порядка.

</details>

## 3. 🔴 Выбрать способ получения данных

**Задача:** Для каждого случая выберите композицию или реплику и объясните: страница заказа показывает имя клиента; сервис доставки проверяет адрес при отгрузке; поиск заказов по имени клиента.

<details><summary>Подсказка</summary>

Подумайте о частоте чтения, допустимом отставании и необходимости фильтра по чужому полю.

</details>

<details><summary>Решение</summary>

- Страница заказа с именем клиента: **реплика** (читают часто, имя меняется редко, отставание допустимо) или композиция на шлюзе, если имя нужно только на одном экране.
- Проверка адреса при отгрузке: **запрос к владельцу** (редкая операция, нужна актуальность).
- Поиск заказов по имени клиента: **реплика или индекс**, наполняемые событиями: композиция не может фильтровать по чужому полю без загрузки всех записей.

</details>
