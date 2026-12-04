---
title: "Упражнения: structlog"
lang: ru
track: python
kind: library
doc: exercises
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: structlog

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Лог входа

**Задача:** настройте structlog на JSON с `sort_keys=True` и уровнем; запишите `login` с `user="ann"` и `ok=True`, затем `bind(ip=...)` и событие `logout`.

**Ожидаемый результат:** Две JSON-строки; у второй есть `ip`.

<details><summary>Подсказка</summary>

`add_log_level`, `JSONRenderer(sort_keys=True)`, `PrintLoggerFactory`.

</details>

<details><summary>Решение</summary>

```python
import logging

import structlog

structlog.configure(
    processors=[structlog.processors.add_log_level, structlog.processors.JSONRenderer(sort_keys=True)],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)
log = structlog.get_logger()
log.info("login", user="ann", ok=True)
log.bind(ip="10.0.0.1").info("logout", user="ann")
```

```text
{"event": "login", "level": "info", "ok": true, "user": "ann"}
{"event": "logout", "ip": "10.0.0.1", "level": "info", "user": "ann"}
```

</details>

## 2. 🟡 Маскировка секретов

**Задача:** процессор `mask` заменяет значения полей `password` и `token` на `***`; проверьте через `capture_logs`-подобную цепочку `LogCapture`.

**Ожидаемый результат:** `[{'user': 'ann', 'password': '***', 'event': 'signup', 'log_level': 'info'}]`.

<details><summary>Подсказка</summary>

`LogCapture` последним в `processors`; `entries` — список записей.

</details>

<details><summary>Решение</summary>

```python
import structlog
from structlog.testing import LogCapture

SECRET_KEYS = {"password", "token"}


def mask(logger, method_name, event_dict):
    for key in SECRET_KEYS & event_dict.keys():
        event_dict[key] = "***"
    return event_dict


capture = LogCapture()
structlog.configure(processors=[mask, capture])
structlog.get_logger().info("signup", user="ann", password="s3cret")
print(capture.entries)
```

```text
[{'user': 'ann', 'password': '***', 'event': 'signup', 'log_level': 'info'}]
```

</details>

## 3. 🔴 Контекст задачи в async

**Задача:** две параллельные корутины привязывают разный `job_id` через `bind_contextvars`; в логах каждой должен быть её `job_id`, а не чужой. Проверьте через `LogCapture`.

**Ожидаемый результат:** `[('a', 1), ('b', 2)]` — по событиям `a` и `b` с их `job_id`.

<details><summary>Подсказка</summary>

`asyncio.gather`; каждая задача выполняется в своей копии контекста.

</details>

<details><summary>Решение</summary>

```python
import asyncio

import structlog
from structlog.contextvars import bind_contextvars, merge_contextvars
from structlog.testing import LogCapture

capture = LogCapture()
structlog.configure(processors=[merge_contextvars, capture])


async def work(name: str, job_id: int) -> None:
    bind_contextvars(job_id=job_id)
    await asyncio.sleep(0)            # let the other task run in between
    structlog.get_logger().info(name)


async def main() -> None:
    await asyncio.gather(work("a", 1), work("b", 2))


asyncio.run(main())
print(sorted((e["event"], e["job_id"]) for e in capture.entries))
```

```text
[('a', 1), ('b', 2)]
```

</details>
