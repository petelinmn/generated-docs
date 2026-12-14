---
title: "Logging setup"
lang: en
track: python
kind: recipe
doc: overview
slug: logging-setup
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-11
---

# Logging setup

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to set up logging in an application and in a library on the standard `logging` — from `basicConfig` to JSON, rotation and tests.

## In short

Logs are the main way to understand what happened in a program. The standard `logging` module builds a hierarchy of loggers (`app.db.pool`), handlers (where to write) and formatters (what a record looks like). The application configures all this once at startup (`basicConfig` or `dictConfig`), and modules simply write to `logging.getLogger(__name__)`. A library configures nothing.

## Key ideas

- A logger per module: `log = logging.getLogger(__name__)`.
- Levels `DEBUG … CRITICAL`; the level is set by both the logger and the handler.
- Lazy formatting: `log.info("x %s", value)`, not an f-string.
- `log.exception` in `except` writes the traceback.
- Configuration in one place of the application; libraries — only a `NullHandler`.
- For production: JSON and request context; for speed — a queue.

## Minimal example

```python
import logging
import sys

logging.basicConfig(level=logging.INFO, format="%(levelname)s %(name)s: %(message)s", stream=sys.stdout)
log = logging.getLogger(__name__)

log.debug("below the level: not shown")
log.info("started on port %d", 8000)
log.warning("disk is %s", "almost full")
log.error("cannot connect to %s", "db")
```

```text
INFO __main__: started on port 8000
WARNING __main__: disk is almost full
ERROR __main__: cannot connect to db
```

## When to use and when not

| Situation | Choice |
|---|---|
| Any application, a library | the standard `logging` |
| Structured records with context are needed | [structlog](../../libraries/structlog/overview.en.md) on top of `logging` |
| Nice terminal output during development | `RichHandler` from [Rich](../../libraries/rich/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `logging.getLogger(__name__)`, levels, format, `basicConfig`, exceptions in the log |
| [2. Advanced theory](advanced.en.md) | `dictConfig`, handlers and rotation, filters with context, logging in a library, JSON, a queue, `caplog` tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [structlog](../../libraries/structlog/overview.en.md) · [Rich](../../libraries/rich/overview.en.md)
- [06 · Exceptions and context managers](../../modules/06-exceptions-and-context-managers/overview.en.md)
- [Recipe: configuration management](../config-management/overview.en.md)
- Analogues: [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)
- Application security: [Logging and error handling](../../../application-security/modules/13-logging-and-errors/overview.en.md)
