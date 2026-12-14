---
title: "Упражнения: десериализация и XML"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: десериализация и XML

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 JSON вместо pickle

**Задача:** сохрани и загрузи корзину как JSON; при загрузке проверь, что это список объектов с `name` (строка) и `qty` (положительное целое).

**Ожидаемый результат:**

```text
[{'name': 'tea', 'qty': 2}]
invalid cart
```

<details><summary>Подсказка</summary>

`bool` — подкласс `int`, проверь тип точно.

</details>

<details><summary>Решение</summary>

```python
import json

def load_cart(text):
    data = json.loads(text)
    ok = isinstance(data, list) and all(
        isinstance(i, dict) and i.keys() == {"name", "qty"} and isinstance(i["name"], str)
        and type(i["qty"]) is int and i["qty"] > 0 for i in data)
    if not ok:
        raise ValueError("invalid cart")
    return data

print(load_cart(json.dumps([{"name": "tea", "qty": 2}])))
try:
    load_cart('[{"name": "tea", "qty": -1}]')
except ValueError as e:
    print(e)
```

Формат безопасен, а значения всё равно проверяются.

</details>

## 2. 🟡 Запрет DTD

**Задача:** разбери XML, отклоняя любой документ с DTD.

**Ожидаемый результат:**

```text
hello
DTD is not allowed
```

<details><summary>Подсказка</summary>

У парсера Expat есть обработчик начала объявления DOCTYPE.

</details>

<details><summary>Решение</summary>

```python
from xml.parsers import expat

def parse_text(xml):
    parts = []
    def forbid(*args):
        raise ValueError("DTD is not allowed")
    p = expat.ParserCreate()
    p.StartDoctypeDeclHandler = forbid
    p.CharacterDataHandler = parts.append
    p.Parse(xml, True)
    return "".join(parts)

print(parse_text("<r>hello</r>"))
try:
    parse_text('<!DOCTYPE r [<!ENTITY a "x">]><r>&a;</r>')
except ValueError as e:
    print(e)
```

Отклонить весь DTD проще и надёжнее, чем отдельно ловить каждый вид сущностей.

</details>

## 3. 🟡 Дубликаты ключей

**Задача:** заставь `json.loads` отклонять объекты с повторяющимися ключами.

**Ожидаемый результат:**

```text
{'a': 1}
duplicate key: a
```

<details><summary>Подсказка</summary>

Параметр `object_pairs_hook`.

</details>

<details><summary>Решение</summary>

```python
import json

def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate key: {key}")
        result[key] = value
    return result

print(json.loads('{"a": 1}', object_pairs_hook=unique))
try:
    json.loads('{"a": 1, "a": 2}', object_pairs_hook=unique)
except ValueError as e:
    print(e)
```

Хук вызывается для каждого объекта, в том числе вложенного.

</details>

## 4. 🔴 Типы по списку

**Задача:** восстанови фигуру по полю `kind`, создавая только разрешённые классы.

**Ожидаемый результат:**

```text
Circle(r=2)
unknown kind: os.system
```

<details><summary>Подсказка</summary>

Словарь «имя — класс», а не `getattr` или `eval`.

</details>

<details><summary>Решение</summary>

```python
import json
from dataclasses import dataclass

@dataclass
class Circle:
    r: int

@dataclass
class Square:
    side: int

KINDS = {"circle": Circle, "square": Square}

def load(text):
    data = json.loads(text)
    kind = data.pop("kind")
    if kind not in KINDS:
        raise ValueError(f"unknown kind: {kind}")
    return KINDS[kind](**data)

print(load('{"kind": "circle", "r": 2}'))
try:
    load('{"kind": "os.system", "r": 1}')
except ValueError as e:
    print(e)
```

Данные выбирают только из того, что разрешила программа. Типы полей `dataclass` сам не проверяет.

</details>
