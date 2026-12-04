---
title: "structlog: продвинутая теория"
lang: ru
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

# structlog: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Python 3.15.2, structlog 26.1.0.

## Контекст запроса через contextvars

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

`bind_contextvars` кладёт поля в `contextvars`, а процессор `merge_contextvars` (он должен стоять **первым**) подмешивает их в каждую запись. Так `request_id` из middleware попадает во все логи запроса, в том числе в `async`-коде, и логгер не нужно передавать параметром. `clear_contextvars` в конце запроса, `bound_contextvars` — временная область.

## Свои процессоры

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

Процессор принимает `logger`, `method_name` и `event_dict`, возвращает изменённый словарь. `raise structlog.DropEvent` отбрасывает запись. Здесь это место для маскировки паролей, добавления версии сервиса и т. п.

## Исключения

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

`log.exception(...)` вызывает запись уровня `error` с `exc_info`. `format_exc_info` превращает трейсбэк в строку, `dict_tracebacks` — в структуру (удобно для JSON-агрегаторов).

## Интеграция со logging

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

`ProcessorFormatter` на стандартном обработчике превращает записи `logging` в события structlog. Один рендерер оформляет и свои логи (`structlog.get_logger`), и чужих библиотек (`foreign_pre_chain`).

## Время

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

`TimeStamper(fmt="iso", utc=True)` добавляет временную метку; ключ меняется параметром `key`.

## Тесты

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

`capture_logs` подменяет процессоры и возвращает список словарей событий (уровень — в поле `log_level`). Для pytest-фикстуры — `LogCapture` как единственный процессор.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- Рецепт: настройка логирования
- [Rich](../rich/overview.ru.md)

## Источники

- [structlog: Context Variables](https://www.structlog.org/en/stable/contextvars.html)
- [structlog: Standard Library Integration](https://www.structlog.org/en/stable/standard-library.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
- [structlog: Testing](https://www.structlog.org/en/stable/testing.html)
- [structlog: Exceptions](https://www.structlog.org/en/stable/exceptions.html)
