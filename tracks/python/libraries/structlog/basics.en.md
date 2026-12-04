---
title: "structlog: basics"
lang: en
track: python
kind: library
doc: basics
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# structlog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, structlog 26.1.0.

## Installation

```console
uv add structlog
```

## Why structured logs

The string `user ann logged in after 2 attempts` is readable by a human, but it is hard to search "all logins with attempts > 1". A structured record keeps the fields separate: `{"event": "user_login", "user": "ann", "attempts": 2}`.

## First configuration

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

- `add_log_level` adds the `level` field.
- `JSONRenderer` is the last processor: it turns the dict into a string.
- `make_filtering_bound_logger(logging.INFO)` drops records below INFO — `debug` is not printed.
- The event is the first argument (`event`), the fields are keyword arguments.

## Output for a developer

```python
import structlog

structlog.configure(
    processors=[structlog.processors.add_log_level, structlog.dev.ConsoleRenderer(colors=False)],
    logger_factory=structlog.PrintLoggerFactory(),
)
structlog.get_logger().info("dev_message", x=1, name="a b")
```

```text
[info     ] dev_message                    name='a b' x=1
```

`ConsoleRenderer` prints a readable line (`colors=True` by default; keys are sorted — `sort_keys=True`). Usually it is used in development and JSON in production.

## bind and context

```python
import structlog

log = structlog.get_logger().bind(service="api")
child = log.bind(user="ann")
print(log._context, child._context)         # bind returns a new logger; the old one is unchanged
print(child.unbind("user")._context)
print(child.try_unbind("missing")._context)  # no error for a missing key
print(child.new(request_id="r1")._context)   # new() drops the old context
```

```text
{'service': 'api'} {'service': 'api', 'user': 'ann'}
{'service': 'api'}
{'service': 'api', 'user': 'ann'}
{'request_id': 'r1'}
```

`bind` does not change the original logger but returns a new one — it is safe to share a logger between threads. `unbind` and `try_unbind` remove keys, `new` replaces the whole context.

## The default configuration

```python
import structlog

print(structlog.is_configured())
log = structlog.get_logger()
print(type(log).__name__)            # a lazy proxy: the real logger is created on the first call
print(type(log.bind(a=1)).__name__)  # filtering logger with the default config
```

```text
False
BoundLoggerLazyProxy
BoundLoggerFilteringAtNotset
```

Without `configure` structlog works with colored console output and a filtering logger — fine for experiments; configure an application explicitly.

## Related materials

- [Advanced theory](advanced.en.md)
- [Rich](../rich/overview.en.md)
- Analogues: [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)

## Sources

- [structlog: Getting Started](https://www.structlog.org/en/stable/getting-started.html)
- [structlog: Basics](https://www.structlog.org/en/stable/basics.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
