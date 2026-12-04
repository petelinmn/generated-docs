---
title: "Exercises: structlog"
lang: en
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

# Exercises: structlog

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A login log

**Task:** configure structlog for JSON with `sort_keys=True` and a level; log `login` with `user="ann"` and `ok=True`, then `bind(ip=...)` and the event `logout`.

**Expected result:** Two JSON lines; the second has `ip`.

<details><summary>Hint</summary>

`add_log_level`, `JSONRenderer(sort_keys=True)`, `PrintLoggerFactory`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Masking secrets

**Task:** a `mask` processor replaces the values of the `password` and `token` fields with `***`; check it through a `LogCapture` chain.

**Expected result:** `[{'user': 'ann', 'password': '***', 'event': 'signup', 'log_level': 'info'}]`.

<details><summary>Hint</summary>

`LogCapture` last in `processors`; `entries` is the list of records.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Task context in async

**Task:** two concurrent coroutines bind different `job_id` through `bind_contextvars`; the logs of each must carry its own `job_id`. Check through `LogCapture`.

**Expected result:** `[('a', 1), ('b', 2)]` — events `a` and `b` with their `job_id`.

<details><summary>Hint</summary>

`asyncio.gather`; each task runs in its own copy of the context.

</details>

<details><summary>Solution</summary>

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
