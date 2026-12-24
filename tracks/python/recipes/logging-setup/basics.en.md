---
title: "Logging setup: the minimal solution"
lang: en
track: python
kind: recipe
doc: basics
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-24
---

# Logging setup: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md), [04 · Modules and packages](../../modules/04-modules-and-packages/basics.en.md) · **Time:** ~25 min.

## What this recipe is about

A running application is invisible: while everything is fine nobody knows what it does, and when something has broken one is left guessing. A log is a record of the course of work from which events are reconstructed. A good log answers the questions: what the program was doing, when and where an error arose, what the input data was. The recipe shows how to set up the standard `logging` module: levels, formats, output to both the console and a file.

By the end of the recipe the reader can:

- create loggers per module and choose the level of a record;
- configure output to the console and a file with different levels and formats;
- record exceptions with a traceback;
- understand the logger hierarchy and avoid duplicates and lost records.

## How logging works

An analogy: an alert system at a factory. Sensors (loggers) stand in the workshops, each named after its workshop. A sensor reports an event with an importance: "information", "warning", "emergency". Messages go to consoles (handlers): the duty officer's screen shows everything important, the archive everything at all. The record format (the formatter) determines what a line looks like.

```mermaid
flowchart LR
    A["shop.orders: log.info(...)"] --> B{"Record level ≥ logger level?"}
    B -->|no| X["Dropped"]
    B -->|yes| C["Handler console: level INFO"]
    B -->|yes| D["Handler file: level DEBUG"]
    C --> E["Formatter console → screen"]
    D --> F["Formatter file → file"]
```

New terms:

- **Logger** — an object through which code writes records; dotted names form a tree (`shop` → `shop.orders`).
- **Level** — the importance of a record: `DEBUG` 10, `INFO` 20, `WARNING` 30, `ERROR` 40, `CRITICAL` 50.
- **Handler** — a recipient of records: a console, a file, a log server.
- **Formatter** — a template of a record's line: level, name, message, time.
- **Propagation** — passing a record from a logger to the handlers of its parents up the tree.

The examples were run on Python 3.15.2.

## The task

An application must report what it does: startup, warnings, errors with a traceback. `print` is not suitable: there are no levels, time, place of the record and no way to direct output to a file or a log collection system without changing code.

## Loggers and levels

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

- `basicConfig(...)` configures the root logger: level, format and stream (stderr by default; stdout here for the example). Called once, at the application entry point.
- `logging.getLogger(__name__)` — a module logger. Dotted names form a tree.
- Levels in ascending order: `DEBUG` (10), `INFO` (20), `WARNING` (30), `ERROR` (40), `CRITICAL` (50). A record below the level is not output.
- The arguments `%d`, `%s` are substituted by `logging` itself.

Hierarchy: a child logger inherits the level and handlers of its parent but can set its own:

```python
import logging
import sys

logging.basicConfig(level=logging.WARNING, format="%(name)s %(levelname)s %(message)s", stream=sys.stdout)

logging.getLogger("app.db").setLevel(logging.DEBUG)   # a child logger with its own level
logging.getLogger("app.db").debug("query ran")
logging.getLogger("app.web").debug("hidden: inherits WARNING from the root")
logging.getLogger("app.web").warning("slow request")
print(logging.getLogger("app.db.pool").parent.name, logging.getLogger("app.db.pool").getEffectiveLevel())
```

```text
app.db DEBUG query ran
app.web WARNING slow request
app.db 10
```

## Lazy formatting

```python
import logging

log = logging.getLogger("app")
log.setLevel(logging.INFO)


class Expensive:
    def __str__(self) -> str:
        print("  (formatting happened)")
        return "value"


print("debug, % style, disabled level:")
log.debug("data: %s", Expensive())        # the argument is not formatted
print("debug, f-string, disabled level:")
log.debug(f"data: {Expensive()}")         # formatted before the call, then discarded
```

```text
debug, % style, disabled level:
debug, f-string, disabled level:
  (formatting happened)
```

Formatting in the style `"%s", value` happens only if the record is actually output. An f-string is built before the call — even when the level is off. On expensive objects (`__str__` reads data) this is noticeable.

## Exceptions in the log

```python
import logging
import sys

logging.basicConfig(level=logging.INFO, format="%(levelname)s: %(message)s", stream=sys.stdout)
log = logging.getLogger("app")

try:
    int("x")
except ValueError:
    log.exception("failed to parse")   # ERROR + the traceback of the current exception
```

```text
ERROR: failed to parse
Traceback (most recent call last):
  File "snippet.py", line 8, in <module>
    int("x")
    ~~~^^^^^
ValueError: invalid literal for int() with base 10: 'x'
```

`log.exception("...")` inside `except` is `log.error(..., exc_info=True)`: the message and the traceback are written. Do not print the exception through `str(e)` — you lose the traceback.

## Beginner mistakes

- `print` instead of a logger.
- Calling `basicConfig` in a library or in several modules: only the first call takes effect.
- Using the root logger (`logging.info(...)`) everywhere instead of `getLogger(__name__)`.
- Logging secrets (passwords, tokens, personal data).
- Writing `log.error(str(e))` instead of `log.exception(...)`: the traceback is lost.

## A scenario: the shop's log to a console and a file

The shop application consists of the modules `orders` and `payments`. Requirements: records from `INFO` go to the console (an operator does not need trifles), everything from `DEBUG` goes to the file in a format convenient for parsing (with the function name). A payment error is recorded with a traceback. The configuration is set once with a `dictConfig` dictionary at the entry point.

```python
import logging
import logging.config
import sys
import tempfile
from pathlib import Path

LOG_FILE = Path(tempfile.mkdtemp()) / "shop.log"

logging.config.dictConfig({
    "version": 1,
    "disable_existing_loggers": False,
    "formatters": {
        "console": {"format": "%(levelname)-7s %(name)s: %(message)s"},
        "file": {"format": "%(levelname)s|%(name)s|%(funcName)s|%(message)s"},
    },
    "handlers": {
        "console": {"class": "logging.StreamHandler", "stream": sys.stdout, "level": "INFO", "formatter": "console"},
        "file": {"class": "logging.FileHandler", "filename": str(LOG_FILE), "encoding": "utf-8", "level": "DEBUG", "formatter": "file"},
    },
    "loggers": {
        "shop": {"level": "DEBUG", "handlers": ["console", "file"], "propagate": False},
    },
})

orders = logging.getLogger("shop.orders")
payments = logging.getLogger("shop.payments")


def place_order(order_id: int, card: str) -> bool:
    orders.info("placing order %d", order_id)
    orders.debug("validating %d lines", 3)
    try:
        charge(order_id, card)
    except ConnectionError:
        orders.exception("order %d failed", order_id)
        return False
    return True


def charge(order_id: int, card: str) -> None:
    payments.debug("charging order %d", order_id)
    if card == "bad":
        raise ConnectionError("gateway down")
    payments.info("charged order %d", order_id)


place_order(1, "ok")
place_order(2, "bad")
print("--- file ---")
for line in LOG_FILE.read_text(encoding="utf-8").splitlines():
    if not line.startswith(("  ", "Traceback", "~", "^")) and not line.startswith("ConnectionError"):
        print(line)
    elif line.startswith("ConnectionError"):
        print(line)
logging.shutdown()
```

Output (paths in the traceback are shortened to `a.py`; after `--- file ---` the file contents are shown without traceback lines except the last):

```text
INFO    shop.orders: placing order 1
INFO    shop.payments: charged order 1
INFO    shop.orders: placing order 2
ERROR   shop.orders: order 2 failed
Traceback (most recent call last):
  File "a.py", line 33, in place_order
    charge(order_id, card)
    ~~~~~~^^^^^^^^^^^^^^^^
  File "a.py", line 43, in charge
    raise ConnectionError("gateway down")
ConnectionError: gateway down
--- file ---
INFO|shop.orders|place_order|placing order 1
DEBUG|shop.orders|place_order|validating 3 lines
DEBUG|shop.payments|charge|charging order 1
INFO|shop.payments|charge|charged order 1
INFO|shop.orders|place_order|placing order 2
DEBUG|shop.orders|place_order|validating 3 lines
DEBUG|shop.payments|charge|charging order 2
ERROR|shop.orders|place_order|order 2 failed
ConnectionError: gateway down
```

### Walkthrough

- The console has no `DEBUG` records (`validating 3 lines`, `charging order`): the `console` handler's level is `INFO`. The file has them: the `file` handler's level is `DEBUG`. One logger, two recipients, different thresholds.
- The `shop` logger's level is `DEBUG`: it lets everything through, and the decision "whether to show" is made by the handlers. If the logger had `INFO`, `DEBUG` records would not reach the file.
- The loggers `shop.orders` and `shop.payments` are descendants of `shop` and have no handlers of their own: records rise to `shop`. So the parent is configured once, and modules write `logging.getLogger("shop.orders")` (in practice `getLogger(__name__)`).
- `orders.exception(...)` inside `except` recorded `ERROR` and the traceback; it reached the console whole, and in the file the `file` format adds the function name `place_order` and the same traceback follows the record line.
- `propagate: False` on `shop` forbids passing records to the root logger: otherwise, when the root has a handler, every record would be printed twice (checked: duplicates appear).
- The `file` format with `|` and the function name is easy to parse with a script or load into a log collection system; the console format is shorter and meant for eyes.
- `logging.shutdown()` at the end flushes buffers and closes the file: in a long-lived application the interpreter does this itself on exit.

## Typical configuration traps

The most insidious trap is `disable_existing_loggers`. If the value is `True` (the default in `dictConfig`), all loggers created **before** configuration and not mentioned in it are disabled, and their records vanish without an error. A check: the `thirdparty` logger created before `dictConfig` with `True` has `disabled == True` and its `warning` is silently lost; with `False` the record is printed. So applications set `False`. (Descendants of loggers mentioned in the configuration, for example `shop.early` when `shop` is configured, are not disabled.)

The second trap is configuring in the wrong place. Configuration is done once, at the application entry point, not in libraries and not on module import: otherwise importing someone else's module changes the output of the whole program. A library only gets a logger (`getLogger(__name__)`) and writes records, and the application decides on output.

The third is the content of records. Passwords, tokens, card numbers and personal data must not be written to a log: logs are copied, kept for years and read by many. Mind the volume too: a record at every iteration of a loop over a million elements will fill a disk. A log file grows endlessly unless limited: `RotatingFileHandler` (by size) and `TimedRotatingFileHandler` (by time) serve this, and in containers the log is usually written to `stdout` and rotation is done by the platform.

Choosing a level is part of a team's discipline. `DEBUG` is detail for a developer, usually switched off in production. `INFO` is the milestones of the application's work: startup, completion of operations. `WARNING` is an abnormal but handled event worth attention. `ERROR` is a failed operation. `CRITICAL` means the application cannot continue. If all records have one level, the important cannot be filtered out of the log.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| a short script | `basicConfig` | one line of setup |
| an application with several recipients | `dictConfig` | console, file, levels, formats in one place |
| JSON and request context are needed | [structlog](../../libraries/structlog/overview.en.md) | fields instead of strings |
| a pretty console in development | `RichHandler` ([Rich](../../libraries/rich/overview.en.md)) | colour and tracebacks |
| a container or Kubernetes | output to `stdout`, collected by the platform | do not write files inside a container |
| a library | only `getLogger(__name__)` | do not force output on the application |

Comparison: in C# the analogue is `ILogger<T>` from `Microsoft.Extensions.Logging` with output providers and levels; in Java — SLF4J and Logback. The general principle is the same: code writes to a logger and output is configured from outside.

## Try it yourself

1. Set `propagate: True` on `shop` and add a handler to the root logger. What happens to the records?
2. Create the `thirdparty` logger before `dictConfig` with `disable_existing_loggers: True`. What becomes of its records?
3. What level does `getEffectiveLevel()` return for a logger with no level of its own if the root has `INFO`?
4. What will be missing in the console if the `console` handler's level `INFO` is removed?

<details>
<summary>Answers</summary>

1. Each record is printed twice: first by the `shop` handler, then by the root's (in the check two lines `shop.x propagate=True`).
2. The logger gets `disabled = True`, its `warning` is lost silently; with `False` the record is printed.
3. `20` (`INFO`): a logger without a level of its own takes the level of the nearest ancestor with a set level.
4. Nothing disappears, but extra is added: `DEBUG` records go to the console too (the logger's level `DEBUG` lets them through), and the operator drowns in detail.

</details>

## Summary

- Loggers are created per module (`getLogger(__name__)`); dotted names form a tree.
- The logger's level and the handlers' levels work together: one stream of records can be shown briefly on the console and written in detail to a file.
- Configuration is done once at the entry point (`dictConfig`, `disable_existing_loggers: False`), and libraries only write.
- Exceptions are recorded through `log.exception(...)`; secrets do not get into a log.
- `propagate` controls passing to parents: extra passing gives duplicates.

**Next:** the [production level](advanced.en.md) adds file rotation, a JSON format and request context; structured records are provided by [structlog](../../libraries/structlog/overview.en.md).

## Related materials

- [Production](advanced.en.md)
- [structlog](../../libraries/structlog/overview.en.md)

## Sources

- [Python: logging](https://docs.python.org/3/library/logging.html)
- [Python: Logging HOWTO](https://docs.python.org/3/howto/logging.html)
- [Python: Logging Cookbook](https://docs.python.org/3/howto/logging-cookbook.html)
