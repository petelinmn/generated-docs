---
title: "Exercises: Exceptions and context managers"
lang: en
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

# Exercises: Exceptions and context managers

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Safe parsing

**Task:** a function `parse_prices(lines)` turns `"name:price"` lines into a dict; bad lines are skipped and their numbers are returned separately.

**Expected result:** `{'pen': 1.5, 'book': 12.0}` and `[2, 4]`.

<details><summary>Hint</summary>

Catch `ValueError` — both unpacking and `float()` raise it.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A hierarchy and a cause

**Task:** a configuration library: a base `ConfigError`, subclasses `MissingKey` and `InvalidValue`; `get_int(cfg, key)` turns `KeyError` and `ValueError` into its own exceptions, keeping the cause.

**Expected result:** `MissingKey: port` (cause `KeyError`), `InvalidValue: workers='many'` (cause `ValueError`).

<details><summary>Hint</summary>

`raise … from e`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 A transaction manager

**Task:** a context manager `transaction(store)` works with a dict: on success the changes stay, on an exception the dict returns to its original state and the exception propagates.

**Expected result:** `{'a': 1, 'b': 2}`, then `rolled back: boom` and `{'a': 1, 'b': 2}`.

<details><summary>Hint</summary>

`@contextmanager`, a copy of the dict before `yield`, `except: restore; raise`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 Validating all fields

**Task:** `validate(order)` checks all fields and raises an `ExceptionGroup` with all errors; the calling code handles `ValueError` and `KeyError` separately with `except*`, and each error has a note with the field name.

**Expected result:** `missing: ['field: id']`, `invalid: ['qty is out of range [field: qty]', ...]`.

<details><summary>Hint</summary>

Collect the errors in a list, `e.add_note(...)`, at the end — `raise ExceptionGroup(...)`.

</details>

<details><summary>Solution</summary>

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
