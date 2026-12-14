---
title: "Упражнения: зависимости и цепочка поставок"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: зависимости и цепочка поставок

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Затронута ли версия

**Задача:** advisory: уязвимы версии от `12.0.0` до `13.0.1`, не включая `13.0.1`. Проверь список версий.

**Ожидаемый результат:**

```text
[True, True, False, False]
```

<details><summary>Подсказка</summary>

Сравнивай кортежи чисел, а не строки.

</details>

<details><summary>Решение</summary>

```python
def parse(version):
    return tuple(int(part) for part in version.split("."))

def affected(version):
    return parse("12.0.0") <= parse(version) < parse("13.0.1")

print([affected(v) for v in ["12.0.1", "13.0.0", "13.0.1", "9.0.1"]])
```

Строковое сравнение ошиблось бы на `9.0.1`. Настоящие версии сложнее: есть предварительные выпуски.

</details>

## 2. 🟡 Проверка хешей

**Задача:** по словарю «файл — ожидаемый SHA-256» найди файлы, которые не совпали или отсутствуют в списке.

**Ожидаемый результат:**

```text
['b.pkg', 'c.pkg']
```

<details><summary>Подсказка</summary>

Неизвестный файл — тоже ошибка.

</details>

<details><summary>Решение</summary>

```python
import hashlib

def sha(data):
    return hashlib.sha256(data).hexdigest()

LOCK = {"a.pkg": sha(b"alpha"), "b.pkg": sha(b"beta")}

def mismatched(files):
    return sorted(name for name, data in files.items() if LOCK.get(name) != sha(data))

print(mismatched({"a.pkg": b"alpha", "b.pkg": b"beta-evil", "c.pkg": b"new"}))
```

Строгий режим установки делает именно это: всё, чего нет в lock-файле, отклоняется.

</details>

## 3. 🟡 Поиск по SBOM

**Задача:** по перечню компонентов нескольких приложений найди те, где есть `log-lib` версии ниже `2.0`.

**Ожидаемый результат:**

```text
['billing']
```

<details><summary>Подсказка</summary>

`any` внутри генератора.

</details>

<details><summary>Решение</summary>

```python
SBOM = {
    "billing": [("log-lib", "1.4"), ("json", "3.0")],
    "portal": [("log-lib", "2.1")],
    "worker": [("json", "3.0")],
}

def old(version):
    return tuple(map(int, version.split("."))) < (2, 0)

print([app for app, parts in SBOM.items() if any(name == "log-lib" and old(v) for name, v in parts)])
```

Без перечня пришлось бы разбирать каждое приложение вручную.

</details>

## 4. 🔴 Похожие имена

**Задача:** предупреди, если имя нового пакета отличается от известного на одну замену, вставку или удаление символа.

**Ожидаемый результат:**

```text
requests
requests
None
None
```

<details><summary>Подсказка</summary>

Для расстояния 1 достаточно найти первое различие и сравнить хвосты.

</details>

<details><summary>Решение</summary>

```python
KNOWN = ["requests", "numpy"]

def one_edit(a, b):
    if a == b or abs(len(a) - len(b)) > 1:
        return False
    i = next((k for k, (x, y) in enumerate(zip(a, b)) if x != y), min(len(a), len(b)))
    return any((a[i + 1:] == b[i + 1:], a[i:] == b[i + 1:], a[i + 1:] == b[i:]))

def lookalike(name):
    return next((k for k in KNOWN if one_edit(name, k)), None)

for n in ["request", "requezts", "requests", "flask"]:
    print(lookalike(n))
```

Реестры и сканеры используют более сложные эвристики: перестановки, разделители, похожие символы.

</details>
