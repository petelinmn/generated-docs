---
title: "Tenacity: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Tenacity: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, tenacity 9.2.1.

## Установка

```console
uv add tenacity
```

## retry и ограничение попыток

```python
from tenacity import retry, stop_after_attempt, wait_fixed

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_fixed(0))
def flaky() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("down")
    return "ok"


print(flaky(), calls)
```

```text
ok {'n': 3}
```

- `stop_after_attempt(3)` — не больше трёх попыток (вызов + два повтора).
- `wait_fixed(0)` — пауза между попытками (здесь нулевая ради быстрого примера; в коде — секунды).
- Без `stop` декоратор повторяет **бесконечно**, без `wait` — без пауз.

## Что видит вызывающий код

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def bad() -> None:
    raise ValueError("x")


@retry(stop=stop_after_attempt(2), wait=wait_none(), reraise=True)
def bad_reraise() -> None:
    raise ValueError("x")


try:
    bad()
except RetryError as e:
    print("RetryError, last error:", repr(e.last_attempt.exception()), "attempt", e.last_attempt.attempt_number)

try:
    bad_reraise()
except ValueError as e:
    print("original error:", e)
```

```text
RetryError, last error: ValueError('x') attempt 2
original error: x
```

По умолчанию после последней попытки поднимается `RetryError`; ошибка функции лежит в `last_attempt`. С `reraise=True` вызывающий код получает исходное исключение — чаще всего это удобнее, так как существующие `except` продолжают работать.

## Какие ошибки повторять

```python
from tenacity import RetryError, retry, retry_if_exception_type, retry_if_result, stop_after_attempt, wait_none


@retry(retry=retry_if_exception_type(KeyError), stop=stop_after_attempt(3), wait=wait_none())
def only_key() -> None:
    raise ValueError("not in the retry list")


try:
    only_key()
except ValueError as e:
    print("not retried:", e, "| attempts:", only_key.statistics["attempt_number"])


@retry(retry=retry_if_result(lambda r: r is None), stop=stop_after_attempt(3), wait=wait_none())
def poll() -> None:
    return None


try:
    poll()
except RetryError as e:
    print("gave up, last result:", e.last_attempt.result())
```

```text
not retried: not in the retry list | attempts: 1
gave up, last result: None
```

Без `retry=` повторяется любое исключение — включая баги вроде `TypeError`. Повторяйте **только** временные ошибки: `retry_if_exception_type((ConnectionError, TimeoutError))`. `retry_if_result` повторяет по значению (опрос «готово ли»).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)
- Аналоги: [C#: Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [Tenacity: документация](https://tenacity.readthedocs.io/en/latest/)
- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity на GitHub: README](https://github.com/jd/tenacity)
