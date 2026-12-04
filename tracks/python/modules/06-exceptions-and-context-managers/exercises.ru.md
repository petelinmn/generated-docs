---
title: "Упражнения: Исключения и контекстные менеджеры"
lang: ru
track: python
kind: module
doc: exercises
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Исключения и контекстные менеджеры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Безопасный разбор

**Задача:** функция `parse_prices(lines)` превращает строки `"name:price"` в словарь; ошибочные строки пропускает и возвращает их номера отдельно.

**Ожидаемый результат:** `{'pen': 1.5, 'book': 12.0}` и `[2, 4]`.

<details><summary>Подсказка</summary>

Ловите `ValueError` — его дают и распаковка, и `float()`.

</details>

<details><summary>Решение</summary>

```python
def parse_prices(lines: list[str]) -> tuple[dict[str, float], list[int]]:
    prices, bad = {}, []
    for n, line in enumerate(lines, start=1):
        try:
            name, raw = line.split(":")
            price = float(raw)
        except ValueError:
            bad.append(n)
        else:
            prices[name.strip()] = price
    return prices, bad


print(*parse_prices(["pen: 1.5", "broken", "book:12", "lamp:cheap"]))
```

```text
{'pen': 1.5, 'book': 12.0} [2, 4]
```

</details>

## 2. 🟡 Иерархия и причина

**Задача:** библиотека конфигурации: базовое `ConfigError`, подклассы `MissingKey` и `InvalidValue`; `get_int(cfg, key)` превращает `KeyError` и `ValueError` в свои исключения с сохранением причины.

**Ожидаемый результат:** `MissingKey: port` (причина `KeyError`), `InvalidValue: workers='many'` (причина `ValueError`).

<details><summary>Подсказка</summary>

`raise … from e`.

</details>

<details><summary>Решение</summary>

```python
class ConfigError(Exception):
    pass


class MissingKey(ConfigError):
    pass


class InvalidValue(ConfigError):
    pass


def get_int(cfg: dict[str, str], key: str) -> int:
    try:
        raw = cfg[key]
    except KeyError as e:
        raise MissingKey(key) from e
    try:
        return int(raw)
    except ValueError as e:
        raise InvalidValue(f"{key}={raw!r}") from e


cfg = {"workers": "many"}
for key in ("port", "workers"):
    try:
        get_int(cfg, key)
    except ConfigError as e:
        print(f"{type(e).__name__}: {e} (cause {type(e.__cause__).__name__})")
```

```text
MissingKey: port (cause KeyError)
InvalidValue: workers='many' (cause ValueError)
```

</details>

## 3. 🟡 Менеджер транзакции

**Задача:** контекстный менеджер `transaction(store)` работает со словарём: при успехе изменения остаются, при исключении — словарь возвращается в исходное состояние, а исключение пробрасывается.

**Ожидаемый результат:** `{'a': 1, 'b': 2}`, затем `rolled back: boom` и `{'a': 1, 'b': 2}`.

<details><summary>Подсказка</summary>

`@contextmanager`, копия словаря до `yield`, `except: restore; raise`.

</details>

<details><summary>Решение</summary>

```python
from contextlib import contextmanager


@contextmanager
def transaction(store: dict):
    snapshot = dict(store)
    try:
        yield store
    except BaseException:
        store.clear()
        store.update(snapshot)
        raise


data = {"a": 1}
with transaction(data) as d:
    d["b"] = 2
print(data)

try:
    with transaction(data) as d:
        d["c"] = 3
        raise RuntimeError("boom")
except RuntimeError as e:
    print("rolled back:", e)
print(data)
```

```text
{'a': 1, 'b': 2}
rolled back: boom
{'a': 1, 'b': 2}
```

</details>

## 4. 🔴 Проверка всех полей

**Задача:** `validate(order)` проверяет все поля и поднимает `ExceptionGroup` со всеми ошибками; вызывающий код отдельно обрабатывает `ValueError` и `KeyError` через `except*`, а к каждой ошибке добавлена заметка с именем поля.

**Ожидаемый результат:** `missing: ['field: id']`, `invalid: ['qty is out of range [field: qty]', ...]`.

<details><summary>Подсказка</summary>

Собирайте ошибки в список, `e.add_note(...)`, в конце — `raise ExceptionGroup(...)`.

</details>

<details><summary>Решение</summary>

```python
def validate(order: dict) -> None:
    errors: list[Exception] = []
    rules = {"qty": lambda v: v > 0, "price": lambda v: v >= 0}
    if "id" not in order:
        e = KeyError("id")
        e.add_note("field: id")
        errors.append(e)
    for field, ok in rules.items():
        if not ok(order.get(field, 0)):
            e = ValueError(f"{field} is out of range")
            e.add_note(f"field: {field}")
            errors.append(e)
    if errors:
        raise ExceptionGroup("invalid order", errors)


try:
    validate({"qty": 0, "price": -1})
except* KeyError as eg:
    print("missing:", [n for e in eg.exceptions for n in e.__notes__])
except* ValueError as eg:
    print("invalid:", [f"{e} [{e.__notes__[0]}]" for e in eg.exceptions])
```

```text
missing: ['field: id']
invalid: ['qty is out of range [field: qty]', 'price is out of range [field: price]']
```

</details>
