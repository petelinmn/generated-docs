---
title: "structlog: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# structlog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Python 3.15.2, structlog 26.1.0.

## Request context through contextvars

```python
import logging

import structlog
from structlog.contextvars import bind_contextvars, bound_contextvars, clear_contextvars, merge_contextvars

structlog.configure(
    processors=[merge_contextvars, structlog.processors.add_log_level, structlog.processors.JSONRenderer(sort_keys=True)],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)
log = structlog.get_logger()

bind_contextvars(request_id="abc")   # e.g. in a web middleware
log.info("handling")
clear_contextvars()

with bound_contextvars(job=5):       # a temporary scope
    log.info("inside")
log.info("outside")
```

```text
{"event": "handling", "level": "info", "request_id": "abc"}
{"event": "inside", "job": 5, "level": "info"}
{"event": "outside", "level": "info"}
```

`bind_contextvars` puts fields into `contextvars`, and the `merge_contextvars` processor (it must be **first**) mixes them into every record. This way a `request_id` from middleware lands in all logs of the request, including in `async` code, and the logger need not be passed as a parameter. `clear_contextvars` at the end of the request, `bound_contextvars` — a temporary scope.

## Custom processors

```python
import structlog


def add_service(logger, method_name, event_dict):
    event_dict["service"] = "api"
    return event_dict


def drop_noisy(logger, method_name, event_dict):
    if event_dict.get("event") == "noisy":
        raise structlog.DropEvent
    return event_dict


structlog.configure(
    processors=[drop_noisy, add_service, structlog.processors.JSONRenderer(sort_keys=True)],
    logger_factory=structlog.PrintLoggerFactory(),
)
log = structlog.get_logger()
log.info("noisy")
log.info("kept", b=1)
```

```text
{"b": 1, "event": "kept", "service": "api"}
```

A processor takes `logger`, `method_name` and `event_dict` and returns the changed dict. `raise structlog.DropEvent` drops the record. This is the place for masking passwords, adding the service version and so on.

## Exceptions

```python
import io
import json

import structlog

out = io.StringIO()
structlog.configure(
    processors=[structlog.processors.dict_tracebacks, structlog.processors.JSONRenderer()],
    logger_factory=structlog.WriteLoggerFactory(file=out),
)
log = structlog.get_logger()
try:
    1 / 0
except ZeroDivisionError:
    log.exception("calculation_failed")

record = json.loads(out.getvalue())
error = record["exception"][0]
print(record["event"], "|", error["exc_type"], "|", error["exc_value"], "|", sorted(error)[:4])
```

```text
calculation_failed | ZeroDivisionError | division by zero | ['exc_notes', 'exc_type', 'exc_value', 'exceptions']
```

`log.exception(...)` makes an `error`-level record with `exc_info`. `format_exc_info` turns the traceback into a string, `dict_tracebacks` — into a structure (handy for JSON aggregators).

## Integration with logging

```python
import logging
import sys

import structlog

structlog.configure(
    processors=[structlog.stdlib.add_log_level, structlog.stdlib.ProcessorFormatter.wrap_for_formatter],
    logger_factory=structlog.stdlib.LoggerFactory(),
    wrapper_class=structlog.stdlib.BoundLogger,
)
handler = logging.StreamHandler(sys.stdout)
handler.setFormatter(structlog.stdlib.ProcessorFormatter(
    processor=structlog.processors.JSONRenderer(sort_keys=True),
    foreign_pre_chain=[structlog.stdlib.add_log_level],   # for records not made by structlog
))
root = logging.getLogger()
root.addHandler(handler)
root.setLevel(logging.INFO)

structlog.get_logger("app").info("via_structlog", k=1)
logging.getLogger("some.library").info("via plain logging")
```

```text
{"event": "via_structlog", "k": 1, "level": "info"}
{"event": "via plain logging", "level": "info"}
```

`ProcessorFormatter` on a standard handler turns `logging` records into structlog events. One renderer formats both your own logs (`structlog.get_logger`) and those of foreign libraries (`foreign_pre_chain`).

## Time

```python
import structlog
from structlog.testing import LogCapture

capture = LogCapture()
structlog.configure(processors=[structlog.processors.TimeStamper(fmt="iso", utc=True, key="ts"), capture])
structlog.get_logger().info("tick")
print(sorted(capture.entries[0]), capture.entries[0]["ts"].endswith("Z"))
```

```text
['event', 'log_level', 'ts'] True
```

`TimeStamper(fmt="iso", utc=True)` adds a timestamp; the key is changed with the `key` parameter.

## Tests

```python
import structlog
from structlog.testing import capture_logs


def checkout(user: str) -> None:
    structlog.get_logger().info("checkout", user=user, items=3)


with capture_logs() as logs:
    checkout("ann")
print(logs)
assert logs == [{"user": "ann", "items": 3, "event": "checkout", "log_level": "info"}]
```

```text
[{'user': 'ann', 'items': 3, 'event': 'checkout', 'log_level': 'info'}]
```

`capture_logs` replaces the processors and returns a list of event dicts (the level — in the `log_level` field). For a pytest fixture — `LogCapture` as the only processor.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- Recipe: logging setup
- [Rich](../rich/overview.en.md)

## Sources

- [structlog: Context Variables](https://www.structlog.org/en/stable/contextvars.html)
- [structlog: Standard Library Integration](https://www.structlog.org/en/stable/standard-library.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
- [structlog: Testing](https://www.structlog.org/en/stable/testing.html)
- [structlog: Exceptions](https://www.structlog.org/en/stable/exceptions.html)
