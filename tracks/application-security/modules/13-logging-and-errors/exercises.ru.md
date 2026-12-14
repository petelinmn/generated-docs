---
title: "Упражнения: логи и обработка ошибок"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: логи и обработка ошибок

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Безопасный отказ

**Задача:** функция возвращает `True`, только если проверка вернула именно `True`; исключение и любое другое значение означают отказ.

**Ожидаемый результат:**

```text
True False False False
```

<details><summary>Подсказка</summary>

`is True`.

</details>

<details><summary>Решение</summary>

```python
def allowed(check):
    try:
        return check() is True
    except Exception:
        return False

def boom():
    raise TimeoutError

print(allowed(lambda: True), allowed(lambda: "false"), allowed(lambda: None), allowed(boom))
```

Строка `"false"` в Python истинна, поэтому простое `if check():` впустило бы.

</details>

## 2. 🟡 Маскирование во вложенных данных

**Задача:** замаскируй значения ключей `password` и `token` на любой глубине.

**Ожидаемый результат:**

```text
{'user': 'a', 'auth': {'password': '***'}, 'items': [{'token': '***'}]}
```

<details><summary>Подсказка</summary>

Рекурсия по словарям и спискам.

</details>

<details><summary>Решение</summary>

```python
HIDDEN = {"password", "token"}

def redact(value):
    if isinstance(value, dict):
        return {k: "***" if k.lower() in HIDDEN else redact(v) for k, v in value.items()}
    if isinstance(value, list):
        return [redact(v) for v in value]
    return value

print(redact({"user": "a", "auth": {"password": "x"}, "items": [{"token": "y"}]}))
```

Функция не изменяет исходные данные, а строит новые.

</details>

## 3. 🟡 Общий ответ с идентификатором

**Задача:** выполни обработчик; при исключении запиши тип ошибки и идентификатор в список лога, а клиенту верни только идентификатор.

**Ожидаемый результат:**

```text
(200, 'ok')
(500, 'error id: req-2')
['req-2 ValueError']
```

<details><summary>Подсказка</summary>

Идентификатор передай параметром.

</details>

<details><summary>Решение</summary>

```python
LOG = []

def handle(action, request_id):
    try:
        return 200, action()
    except Exception as e:
        LOG.append(f"{request_id} {type(e).__name__}")
        return 500, f"error id: {request_id}"

def fail():
    raise ValueError("password=s3cr3t")

print(handle(lambda: "ok", "req-1"))
print(handle(fail, "req-2"))
print(LOG)
```

Сообщение исключения не записано: в нём мог быть секрет. В настоящем коде стек пишут в защищённый лог.

</details>

## 4. 🔴 Обнаружение перебора

**Задача:** по списку событий найди пользователей, получивших отказ на 3 и более разных объектах.

**Ожидаемый результат:**

```text
['mallory']
```

<details><summary>Подсказка</summary>

Словарь «пользователь — множество объектов».

</details>

<details><summary>Решение</summary>

```python
from collections import defaultdict

EVENTS = [("mallory", 1, 404), ("mallory", 2, 403), ("alice", 7, 404), ("alice", 7, 404),
          ("alice", 7, 404), ("mallory", 3, 404), ("bob", 5, 200)]

def suspects(events, threshold=3):
    seen = defaultdict(set)
    for user, obj, status in events:
        if status in (403, 404):
            seen[user].add(obj)
    return sorted(u for u, objects in seen.items() if len(objects) >= threshold)

print(suspects(EVENTS))
```

Считать разные объекты лучше, чем все отказы: повторное обновление сломанной ссылки не даст ложного срабатывания.

</details>
