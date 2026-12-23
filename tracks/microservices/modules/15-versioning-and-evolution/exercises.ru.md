---
title: "Упражнения: Версионирование и эволюция контрактов"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 15-versioning-and-evolution
part: 3
tags: [api-versioning, schema-evolution, backward-compatibility, tolerant-reader, deprecation, schema-registry]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Версионирование и эволюция контрактов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Терпимое чтение

**Задача:** Напишите функцию, возвращающую `name` из JSON и игнорирующую остальные поля; для отсутствующего поля возвращайте `None`.

**Ожидаемый результат:**

Ada None

<details><summary>Подсказка</summary>

Используйте `dict.get`.

</details>

<details><summary>Решение</summary>

```python
import json

def read_name(payload):
    return json.loads(payload).get("name")

print(read_name('{"id": 1, "name": "Ada", "vip": true}'), read_name('{"id": 1, "full_name": "Ada"}'))
```

```text
Ada None
```

Лишнее поле `vip` игнорируется. Отсутствующее поле даёт `None`: потребитель сам решает, как поступить.

</details>

## 2. 🟡 Решение об удалении

**Задача:** Дан словарь использования версий поля по клиентам `{"web": 0, "mobile": 4, "partner": 0}`. Напишите функцию, возвращающую список клиентов, которых нужно предупредить перед удалением.

**Ожидаемый результат:**

['mobile']

<details><summary>Подсказка</summary>

Выберите клиентов с ненулевым использованием.

</details>

<details><summary>Решение</summary>

```python
def to_notify(usage):
    return [client for client, calls in usage.items() if calls > 0]

print(to_notify({"web": 0, "mobile": 4, "partner": 0}))
```

```text
['mobile']
```

Удалять можно, когда список пуст.

</details>

## 3. 🔴 Смена единиц

**Задача:** Поле `amount` в событии хранит рубли, нужно перейти на копейки. Как провести изменение безопасно?

<details><summary>Подсказка</summary>

Схема не знает смысла: нужно новое поле.

</details>

<details><summary>Решение</summary>

Тип остаётся целым, поэтому реестр схем изменение пропустит, а потребители начнут считать неверно. Безопасный путь: добавить новое поле `amount_minor` (копейки) и публиковать оба значения; задокументировать `amount` как устаревшее; перевести потребителей на `amount_minor`, измеряя использование; убрать `amount` при нулевом использовании. Альтернатива — новое событие `OrderPaidV2`.

</details>
