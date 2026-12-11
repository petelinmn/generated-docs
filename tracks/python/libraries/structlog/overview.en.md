---
title: "structlog"
lang: en
track: python
kind: library
doc: overview
slug: structlog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-11
---

# structlog

🌐 [Русский](overview.ru.md) · **English**

> structlog is a structured logging library: a record is an event with fields, and the output is built by a pipeline of processors.

## In short

An ordinary log is a string from which you have to dig fields out with regexes. structlog keeps a record as a dict (`event`, `user`, `ms`…), adds context through `bind`, passes it through a chain of processors (level, time, exceptions) and prints it as JSON for an aggregator or as readable text for a developer. It works on top of the standard `logging` or independently of it.

## Key ideas

- `log.info("event_name", key=value)` — an event and fields, not a formatted string.
- `bind` creates a new logger with context; `contextvars` carries the request context without passing the logger around.
- The pipeline of **processors** is configured once through `structlog.configure`.
- The renderer is the last processor: `JSONRenderer` for production, `ConsoleRenderer` for development.
- Integration with `logging` through `ProcessorFormatter`: one format for your own and foreign logs.
- `capture_logs` — tests for logs.

## Minimal example

```python
import logging

import structlog

structlog.configure(
    processors=[
        structlog.processors.add_log_level,
        structlog.processors.JSONRenderer(sort_keys=True),
    ],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)

log = structlog.get_logger()
log.info("user_login", user="ann", attempts=2)
log.debug("hidden: below INFO")
request_log = log.bind(request_id="r1")
request_log.warning("slow_request", ms=1200)
```

```text
{"attempts": 2, "event": "user_login", "level": "info", "user": "ann"}
{"event": "slow_request", "level": "warning", "ms": 1200, "request_id": "r1"}
```

## When to use and when not

| Task | Choice |
|---|---|
| A service with a log aggregator (JSON, search by fields) | structlog |
| A script or a simple utility | the standard `logging` |
| Nice terminal output for a human | [Rich](../rich/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | structured logs, `bind`, the processor pipeline, JSON and console output, levels |
| [2. Advanced theory](advanced.en.md) | request context through `contextvars`, integration with `logging`, exceptions, custom processors, tests with `capture_logs` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [Rich](../rich/overview.en.md) — output formatting
- Recipe: logging setup
- Analogues: [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)
- [Recipe: logging setup](../../recipes/logging-setup/overview.en.md)
Analogue in JavaScript: [Pino](../../../javascript/libraries/pino/overview.en.md)
