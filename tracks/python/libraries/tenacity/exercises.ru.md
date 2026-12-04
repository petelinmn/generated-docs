---
title: "Упражнения: Tenacity"
lang: ru
track: python
kind: library
doc: exercises
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Tenacity

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Повтор чтения

**Задача:** функция `read_config()` падает с `OSError` два раза, на третий возвращает `"cfg"`. Оберните её так, чтобы вызов вернул `cfg` без пауз, и выведите число попыток.

**Ожидаемый результат:** `cfg 3`.

<details><summary>Подсказка</summary>

`stop_after_attempt(3)`, `wait_none()`, `statistics`.

</details>

<details><summary>Решение</summary>

```python
from tenacity import retry, retry_if_exception_type, stop_after_attempt, wait_none

calls = {"n": 0}


@retry(retry=retry_if_exception_type(OSError), stop=stop_after_attempt(3), wait=wait_none())
def read_config() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise OSError("busy")
    return "cfg"


print(read_config(), read_config.statistics["attempt_number"])
```

```text
cfg 3
```

</details>

## 2. 🟡 Опрос готовности

**Задача:** функция `status()` возвращает `"pending"` дважды, затем `"done"`. Повторяйте по результату до `done`, не более 5 попыток; паузы (линейно 1, 2, …) запишите в список, не ожидая.

**Ожидаемый результат:** `done [1.0, 2.0]`.

<details><summary>Подсказка</summary>

`retry_if_result(lambda s: s != "done")`, `wait_incrementing(start=1, increment=1)`, `sleep=list.append`.

</details>

<details><summary>Решение</summary>

```python
from tenacity import Retrying, retry_if_result, stop_after_attempt, wait_incrementing

answers = iter(["pending", "pending", "done"])
slept: list[float] = []

retrying = Retrying(retry=retry_if_result(lambda s: s != "done"), stop=stop_after_attempt(5),
                    wait=wait_incrementing(start=1, increment=1), sleep=slept.append)
print(retrying(lambda: next(answers)), slept)
```

```text
done [1.0, 2.0]
```

</details>

## 3. 🔴 Надёжный клиент

**Задача:** асинхронная `fetch()` падает с `TimeoutError` дважды, затем возвращает `"data"`; при `ValueError` повторять нельзя. Нужно: до 4 попыток, экспоненциальная пауза без реального ожидания (подмена `sleep`), `reraise=True`. Покажите успех и то, что `ValueError` не повторяется.

**Ожидаемый результат:** `data 3 [1.0, 2.0]` и `ValueError 1`.

<details><summary>Подсказка</summary>

`AsyncRetrying` принимает `sleep` как корутину.

</details>

<details><summary>Решение</summary>

```python
import asyncio

from tenacity import AsyncRetrying, retry_if_exception_type, stop_after_attempt, wait_exponential

slept: list[float] = []


async def fake_sleep(seconds: float) -> None:
    slept.append(seconds)


def make() -> AsyncRetrying:
    return AsyncRetrying(retry=retry_if_exception_type(TimeoutError), stop=stop_after_attempt(4),
                         wait=wait_exponential(multiplier=1), sleep=fake_sleep, reraise=True)


async def main() -> None:
    calls = {"n": 0}

    async def fetch() -> str:
        calls["n"] += 1
        if calls["n"] < 3:
            raise TimeoutError
        return "data"

    print(await make()(fetch), calls["n"], slept)

    bad = {"n": 0}

    async def validate() -> None:
        bad["n"] += 1
        raise ValueError("bad payload")

    try:
        await make()(validate)
    except ValueError as e:
        print(type(e).__name__, bad["n"])


asyncio.run(main())
```

```text
data 3 [1.0, 2.0]
ValueError 1
```

</details>
