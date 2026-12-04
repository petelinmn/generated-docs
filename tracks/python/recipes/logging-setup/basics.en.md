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
updated: 2026-12-04
---

# Logging setup: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2. **Time:** ~25 min.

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

## Related materials

- [Production](advanced.en.md)
- [structlog](../../libraries/structlog/overview.en.md)

## Sources

- [Python: logging](https://docs.python.org/3/library/logging.html)
- [Python: Logging HOWTO](https://docs.python.org/3/howto/logging.html)
- [Python: Logging Cookbook](https://docs.python.org/3/howto/logging-cookbook.html)
