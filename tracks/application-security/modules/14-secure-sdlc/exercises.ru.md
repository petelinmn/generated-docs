---
title: "Упражнения: безопасная разработка"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Упражнения: безопасная разработка

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Негативные тесты

**Задача:** проверь функцию `can_delete(role)` на всех ролях и напечатай те, кому разрешено.

**Ожидаемый результат:**

```text
['admin']
```

<details><summary>Подсказка</summary>

Перечисли и неизвестную роль, и пустую.

</details>

<details><summary>Решение</summary>

```python
def can_delete(role):
    return role == "admin"

ROLES = ["admin", "editor", "user", "", "ADMIN", None]
allowed = [r for r in ROLES if can_delete(r)]
assert allowed == ["admin"]
print(allowed)
```

Проверка полного списка разрешённых ловит и лишний доступ, который тест «админ может» не заметил бы.

</details>

## 2. 🟡 Исправить разборщик

**Задача:** исправь разбор так, чтобы любой ввод давал либо результат, либо `ValueError`, и проверь это на 10000 случайных строк.

**Ожидаемый результат:**

```text
no unexpected errors
```

<details><summary>Подсказка</summary>

Проверь, что `len(data) >= 2 + data[0]`.

</details>

<details><summary>Решение</summary>

```python
import random

def parse_header(data):
    if not data or len(data) < 2 + data[0]:
        raise ValueError("truncated")
    return data[1:1 + data[0]], data[1 + data[0]]

rng = random.Random(1)
for _ in range(10000):
    try:
        parse_header(rng.randbytes(rng.randrange(0, 8)))
    except ValueError:
        pass
print("no unexpected errors")
```

Свойство «только ожидаемые ошибки» — простой и полезный оракул.

</details>

## 3. 🟡 Маленький анализатор

**Задача:** найди в исходнике Python вызовы `eval` и `pickle.loads` по синтаксическому дереву.

**Ожидаемый результат:**

```text
[(2, 'eval'), (3, 'pickle.loads')]
```

<details><summary>Подсказка</summary>

`ast.walk` и `ast.Call`; имя получи через `ast.unparse(node.func)`.

</details>

<details><summary>Решение</summary>

```python
import ast

BANNED = {"eval", "pickle.loads"}

def scan(source):
    found = [(n.lineno, ast.unparse(n.func)) for n in ast.walk(ast.parse(source))
             if isinstance(n, ast.Call) and ast.unparse(n.func) in BANNED]
    return sorted(found)

code = 'text = "eval(x)"\neval(text)\npickle.loads(data)\n'
print(scan(code))
```

Текст внутри строки не считается вызовом — в отличие от поиска по тексту. Но псевдоним `from pickle import loads` такой анализатор пропустит.

</details>

## 4. 🔴 Приоритет находок

**Задача:** отсортируй находки: сначала достижимые извне и уже эксплуатируемые, затем по серьёзности.

**Ожидаемый результат:**

```text
['B', 'C', 'A']
```

<details><summary>Подсказка</summary>

Ключ сортировки — кортеж.

</details>

<details><summary>Решение</summary>

```python
findings = [
    {"id": "A", "cvss": 9.8, "reachable": False, "exploited": False},
    {"id": "B", "cvss": 7.5, "reachable": True, "exploited": True},
    {"id": "C", "cvss": 8.8, "reachable": True, "exploited": False},
]

ordered = sorted(findings, key=lambda f: (f["reachable"], f["exploited"], f["cvss"]), reverse=True)
print([f["id"] for f in ordered])
```

Самая высокая оценка оказалась последней: уязвимый код недостижим. Это решение нужно перепроверять при изменениях.

</details>
