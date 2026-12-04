---
title: "Logging setup: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-04
---

# Logging setup: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2.

## Scale: many processes and services

- **One format across services.** JSON with common fields (`timestamp`, `level`, `service`, `trace_id`, `message`) lets you search the whole system in one query.
- **A request-wide identifier.** `trace_id`/`request_id` is passed between services in headers and lands in every record; distributed tracing (OpenTelemetry) is based on this.
- **Several processes.** Each process writes to its own stdout and the platform collects the streams; writing to one file from several processes is unsafe — you need a collector or a `QueueHandler` with a shared queue (`multiprocessing`).
- **Log collection.** A container writes to stdout/stderr, an agent (Fluent Bit, Vector, Promtail) sends to storage; the application need not know about rotation and routing.
- **Volume and cost.** DEBUG is off in production; the level is changed without a restart (a signal, an admin endpoint), selectively per logger; noisy records are limited by sampling.

## Gotchas

```python
import logging

log = logging.getLogger("unconfigured")
log.info("not shown: INFO is below the last-resort level")
log.warning("shown on stderr by the last-resort handler")
print(logging.lastResort.level == logging.WARNING)
```

```text
True
shown on stderr by the last-resort handler
```

- **The last-resort handler.** Without configuration only WARNING and above are visible (on stderr); INFO disappears without a trace.

```python
import io
import logging
import sys

logging.basicConfig(level=logging.INFO, stream=sys.stdout, format="%(message)s")
log = logging.getLogger("app")

real_stderr, sys.stderr = sys.stderr, io.StringIO()   # catch the diagnostics logging prints
log.info("%d items", "not a number")                  # a formatting error does not crash the program
diagnostics, sys.stderr = sys.stderr.getvalue(), real_stderr
print("program continues")
print([line for line in diagnostics.splitlines() if line.startswith(("TypeError", "Message"))])
```

```text
program continues
['TypeError: format argument 1: %d requires a real number, not str', "Message: '%d items'"]
```

- **A formatting error does not crash the program.** Wrong `%d` arguments print a traceback to stderr (`logging.raiseExceptions`), but execution continues — hence "silently lost" records.
- **`basicConfig` takes effect once.** A repeated call without `force=True` does nothing; in Jupyter and tests this is a source of confusion.
- **Duplicate records.** A handler on a child logger and on the root with `propagate=True` outputs the record twice.
- **`logging` and threads/processes.** Threads are safe (handlers take a lock); `fork` with a running `QueueListener` and a shared file is not.
- **Blocking handlers in `async`.** Writing to a file or network blocks the event loop; use `QueueHandler`.
- **Secrets and personal data** get into logs through the `%s` of objects and exception texts; mask them.
- **The name `logging.info` is the root logger** and an implicit `basicConfig()` call if there are no handlers.
- **Expensive arguments.** For heavy computations check `if log.isEnabledFor(logging.DEBUG):`.

## Alternatives

- **structlog**: structured records and context on top of `logging`.
- **loguru**: a simple API, fewer settings, but a different model from the standard library.
- **OpenTelemetry Logs**: one standard for logs, metrics and traces; `logging` integrates through a handler.
- **Only `print` in a container**: acceptable for tiny scripts, but no levels and no context.

## Interview questions

<details><summary>1. Why `logging.getLogger(__name__)`?</summary>

The logger name follows the module path, forming a hierarchy (`app.db.pool`): levels and handlers can be configured for whole packages, and a record shows where it came from.

→ [basics](basics.en.md#loggers-and-levels)

</details>

<details><summary>2. Why is `log.debug("x %s", obj)` better than an f-string?</summary>

Formatting is deferred: if the level is off, the string is not built and `__str__` is not called. An f-string is formatted before the call.

→ [basics](basics.en.md#lazy-formatting)

</details>

<details><summary>3. What does `log.exception(...)` do?</summary>

Writes an ERROR record together with the traceback of the current exception; call it inside `except`.

→ [basics](basics.en.md#exceptions-in-the-log)

</details>

<details><summary>4. How should a library behave with logs?</summary>

Only `getLogger(__name__)` and a `NullHandler` on its top logger; handlers, levels and formats are set by the application.

→ [advanced](advanced.en.md#logging-in-a-library)

</details>

<details><summary>5. What is the danger of `dictConfig` by default?</summary>

`disable_existing_loggers=True`: loggers created before the call are disabled. Almost always you need `False`.

→ [advanced](advanced.en.md#dictconfig-gotchas)

</details>

<details><summary>6. How do you add `request_id` to all records?</summary>

A filter (`logging.Filter`) or a record factory adds a field from a `ContextVar`; the format uses `%(request_id)s`.

→ [advanced](advanced.en.md#request-context-in-records)

</details>

<details><summary>7. How do you avoid blocking the request thread with a slow handler?</summary>

`QueueHandler` puts the record into a queue, `QueueListener` writes it to a file/the network in a separate thread.

→ [advanced](advanced.en.md#a-queue-and-a-separate-thread)

</details>

<details><summary>8. How do you test logs?</summary>

The pytest `caplog` fixture: `caplog.at_level`, `caplog.records`, `caplog.messages`.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>9. What does a program see if logging is not configured?</summary>

WARNING and above are printed to stderr by the last-resort handler (`logging.lastResort`); INFO and below disappear.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. When do you need structlog instead of `logging`?</summary>

When you need structured records with context (JSON, fields, `bind`); it works on top of `logging` and does not replace it.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Production](advanced.en.md)
- [structlog](../../libraries/structlog/overview.en.md)
- [15 · Concurrency](../../modules/15-concurrency/overview.en.md)

## Sources

- [Python: Logging Cookbook (multiple processes, queues)](https://docs.python.org/3/howto/logging-cookbook.html)
- [Python: logging, thread safety](https://docs.python.org/3/library/logging.html#thread-safety)
- [Python: logging.lastResort](https://docs.python.org/3/library/logging.html#logging.lastResort)
- [Python: logging.raiseExceptions](https://docs.python.org/3/library/logging.html#logging.raiseExceptions)
- [OpenTelemetry: Logs](https://opentelemetry.io/docs/concepts/signals/logs/)
