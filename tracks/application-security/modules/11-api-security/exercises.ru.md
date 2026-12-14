---
title: "Упражнения: безопасность API"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 11-api-security
part: 3
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Упражнения: безопасность API

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Поля по роли

**Задача:** верни профиль: всем — `id` и `name`, админу ещё `email`.

**Ожидаемый результат:**

```text
{'id': 1, 'name': 'a'}
{'id': 1, 'name': 'a', 'email': 'a@b.c'}
```

<details><summary>Подсказка</summary>

Список разрешённых полей для каждой роли.

</details>

<details><summary>Решение</summary>

```python
FIELDS = {"user": ("id", "name"), "admin": ("id", "name", "email")}
row = {"id": 1, "name": "a", "email": "a@b.c", "password_hash": "x"}

def view(data, role):
    return {k: data[k] for k in FIELDS.get(role, ())}

print(view(row, "user"))
print(view(row, "admin"))
```

Неизвестная роль не получает ничего.

</details>

## 2. 🟡 Лимит запросов

**Задача:** напиши фиксированное окно: не больше 3 запросов за 60 секунд на ключ; время передаётся параметром.

**Ожидаемый результат:**

```text
[True, True, True, False, True]
```

<details><summary>Подсказка</summary>

Номер окна — `now // 60`.

</details>

<details><summary>Решение</summary>

```python
class Limiter:
    def __init__(self, limit, window):
        self.limit, self.window, self.counts = limit, window, {}

    def allow(self, key, now):
        slot = (key, now // self.window)
        self.counts[slot] = self.counts.get(slot, 0) + 1
        return self.counts[slot] <= self.limit

l = Limiter(3, 60)
print([l.allow("a", t) for t in (0, 1, 2, 3, 60)])
```

На границе окон можно получить двойную норму; скользящее окно это исправляет. Старые ключи в настоящем коде нужно удалять.

</details>

## 3. 🟡 Стоимость запроса

**Задача:** для дерева запроса вида `{поле: {вложенные}}` посчитай глубину и отклони запросы глубже 3.

**Ожидаемый результат:**

```text
2 True
4 False
```

<details><summary>Подсказка</summary>

Рекурсия: глубина — 1 плюс максимум по детям.

</details>

<details><summary>Решение</summary>

```python
def depth(node):
    return max((1 + depth(child) for child in node.values()), default=0)

for query in [{"user": {"name": {}}}, {"user": {"friends": {"friends": {"name": {}}}}}]:
    print(depth(query), depth(query) <= 3)
```

Настоящие серверы считают и стоимость: поле со списком из 100 элементов дороже одиночного.

</details>

## 4. 🔴 Защита от повтора webhook

**Задача:** принимай событие один раз по его идентификатору и только в пределах 300 секунд.

**Ожидаемый результат:**

```text
accepted
duplicate
expired
```

<details><summary>Подсказка</summary>

Сначала проверь время, затем множество виденных идентификаторов.

</details>

<details><summary>Решение</summary>

```python
seen = set()

def accept(event_id, timestamp, now):
    if abs(now - timestamp) > 300:
        return "expired"
    if event_id in seen:
        return "duplicate"
    seen.add(event_id)
    return "accepted"

print(accept("e1", 1000, 1010))
print(accept("e1", 1000, 1020))
print(accept("e2", 1000, 2000))
```

В нескольких экземплярах идентификаторы хранят в общей базе с уникальным индексом. Подпись проверяется до всего этого.

</details>
