---
title: "Настройка логирования: production"
lang: ru
track: python
kind: recipe
doc: advanced
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-04
---

# Настройка логирования: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md). Примеры запускались на Python 3.15.2, structlog 26.1.0.

## Настройка словарём

```python
import logging
import logging.config
import sys

LOGGING = {
    "version": 1,
    "disable_existing_loggers": False,
    "formatters": {
        "plain": {"format": "%(levelname)-7s %(name)s: %(message)s"},
    },
    "handlers": {
        "console": {"class": "logging.StreamHandler", "stream": "ext://sys.stdout", "formatter": "plain", "level": "INFO"},
    },
    "loggers": {
        "app": {"level": "DEBUG", "handlers": ["console"], "propagate": False},
        "noisy_lib": {"level": "WARNING"},
    },
    "root": {"level": "WARNING", "handlers": ["console"]},
}
logging.config.dictConfig(LOGGING)

logging.getLogger("app.api").info("request handled")
logging.getLogger("app.api").debug("filtered by the handler (INFO)")
logging.getLogger("noisy_lib").info("hidden: library level is WARNING")
logging.getLogger("other").warning("goes to the root handler")
```

```text
INFO    app.api: request handled
WARNING other: goes to the root handler
```

`dictConfig` описывает форматтеры, обработчики и логгеры данными (словарём, JSON или YAML) — конфигурацию можно хранить в файле и менять без правки кода. Обратите внимание: дочерний `app.api` пишется обработчиком `console` (`propagate: False` у `app` не даёт дублировать записи в корень), а `noisy_lib` ограничен уровнем WARNING.

## Подвохи dictConfig

```python
import logging
import logging.config

existing = logging.getLogger("created_before_config")   # e.g. a module imported earlier
logging.config.dictConfig({"version": 1})                # disable_existing_loggers defaults to True
print("disabled:", existing.disabled)

existing2 = logging.getLogger("another")
logging.config.dictConfig({"version": 1, "disable_existing_loggers": False})
print("disabled:", existing2.disabled)
```

```text
disabled: True
disabled: False
```

`disable_existing_loggers` по умолчанию `True`: все логгеры, созданные до вызова `dictConfig`, **отключаются** (например, в модулях, импортированных раньше). Почти всегда нужно `"disable_existing_loggers": False`.

## Логирование в библиотеке

```python
import logging
import sys

# --- inside the library: never configure handlers, only get a logger
lib_log = logging.getLogger("mylib")
lib_log.addHandler(logging.NullHandler())      # no "no handlers" noise if the app configures nothing


def work() -> None:
    lib_log.info("mylib did something")


# --- the application decides what to do with it
work()                                          # silent: INFO is below the last-resort WARNING level
print("--- after the application configures logging")
logging.basicConfig(level=logging.INFO, format="%(name)s: %(message)s", stream=sys.stdout)
work()
```

```text
--- after the application configures logging
mylib: mylib did something
```

Библиотека получает логгер и добавляет `NullHandler`, но не задаёт ни уровня, ни форматов, ни обработчиков. Приложение решает, что делать с записями. Без `NullHandler` и без настройки в приложении Python выводит WARNING и выше в stderr через обработчик последней надежды.

## Контекст запроса в записях

```python
import logging
import sys
from contextvars import ContextVar

request_id: ContextVar[str] = ContextVar("request_id", default="-")


class RequestIdFilter(logging.Filter):
    def filter(self, record: logging.LogRecord) -> bool:
        record.request_id = request_id.get()   # a field every record now has
        return True


handler = logging.StreamHandler(sys.stdout)
handler.setFormatter(logging.Formatter("[%(request_id)s] %(levelname)s %(message)s"))
handler.addFilter(RequestIdFilter())
log = logging.getLogger("app")
log.addHandler(handler)
log.setLevel(logging.INFO)

log.info("no request yet")
token = request_id.set("req-42")
log.info("handling")
request_id.reset(token)
log.info("done")
```

```text
[-] INFO no request yet
[req-42] INFO handling
[-] INFO done
```

Фильтр добавляет в каждую запись поле из `ContextVar`; формат использует `%(request_id)s`. Так сквозной идентификатор запроса попадает во все логи без передачи его параметром. `ContextVar` корректно работает и в `async`-коде.

## Файлы и ротация

```python
import logging
from logging.handlers import RotatingFileHandler
from pathlib import Path

handler = RotatingFileHandler("app.log", maxBytes=100, backupCount=2, encoding="utf-8")
handler.setFormatter(logging.Formatter("%(message)s"))
log = logging.getLogger("rot")
log.addHandler(handler)
log.setLevel(logging.INFO)

for i in range(12):
    log.info("record number %02d", i)
handler.close()
print(sorted(p.name for p in Path(".").glob("app.log*")))
print("newest file ends with:", Path("app.log").read_text().strip().splitlines()[-1])
```

```text
['app.log', 'app.log.1', 'app.log.2']
newest file ends with: record number 11
```

`RotatingFileHandler` ограничивает размер файла и хранит `backupCount` копий; `TimedRotatingFileHandler` ротирует по времени. В контейнерах чаще пишут в stdout, а ротацией занимается платформа.

## JSON-логи

```python
import json
import logging
import sys


class JsonFormatter(logging.Formatter):
    def format(self, record: logging.LogRecord) -> str:
        payload = {"level": record.levelname, "logger": record.name, "message": record.getMessage()}
        if record.exc_info:
            payload["exception"] = self.formatException(record.exc_info).splitlines()[-1]
        return json.dumps(payload)


handler = logging.StreamHandler(sys.stdout)
handler.setFormatter(JsonFormatter())
log = logging.getLogger("app")
log.addHandler(handler)
log.setLevel(logging.INFO)

log.info("user %s logged in", "ann")
try:
    1 / 0
except ZeroDivisionError:
    log.exception("calculation failed")
```

```text
{"level": "INFO", "logger": "app", "message": "user ann logged in"}
{"level": "ERROR", "logger": "app", "message": "calculation failed", "exception": "ZeroDivisionError: division by zero"}
```

Для агрегаторов (Elasticsearch, Loki) логи пишут JSON, по одной записи на строку. Свой `Formatter` прост, но обширные потребности (контекст, `bind`, процессоры) удобнее закрыть через [structlog](../../libraries/structlog/overview.ru.md):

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
    foreign_pre_chain=[structlog.stdlib.add_log_level],
))
logging.getLogger().addHandler(handler)
logging.getLogger().setLevel(logging.INFO)

structlog.get_logger("app").info("order_created", order_id=7)
logging.getLogger("third.party").warning("plain stdlib record")
```

```text
{"event": "order_created", "level": "info", "order_id": 7}
{"event": "plain stdlib record", "level": "warning"}
```

## Очередь и отдельный поток

```python
import logging
import queue
import sys
from logging.handlers import QueueHandler, QueueListener

records: queue.SimpleQueue = queue.SimpleQueue()
console = logging.StreamHandler(sys.stdout)
console.setFormatter(logging.Formatter("%(threadName)s: %(message)s"))

listener = QueueListener(records, console)      # a background thread does the slow I/O
listener.start()

log = logging.getLogger("app")
log.addHandler(QueueHandler(records))           # the caller only puts a record into the queue
log.setLevel(logging.INFO)
log.info("logged without blocking on I/O")

listener.stop()                                 # flushes the queue
```

```text
MainThread: logged without blocking on I/O
```

`QueueHandler` кладёт запись в очередь и не блокируется на медленном вводе-выводе; `QueueListener` в своём потоке отдаёт записи настоящим обработчикам. Тот же механизм описывается в `dictConfig`:

```python
import logging
import logging.config
import sys

logging.config.dictConfig({
    "version": 1,
    "handlers": {
        "console": {"class": "logging.StreamHandler", "stream": "ext://sys.stdout"},
        "queue": {"class": "logging.handlers.QueueHandler", "handlers": ["console"], "respect_handler_level": True},
    },
    "root": {"level": "INFO", "handlers": ["queue"]},
})
queue_handler = logging.getHandlerByName("queue")   # Python 3.12+
queue_handler.listener.start()                      # dictConfig creates the listener but does not start it
logging.getLogger("app").info("through a queue, configured from a dict")
queue_handler.listener.stop()                       # flushes the queue; normally registered with atexit
```

```text
through a queue, configured from a dict
```

## Тесты

`service.py`:

```python
import logging

log = logging.getLogger(__name__)


def charge(amount: int) -> bool:
    if amount <= 0:
        log.warning("rejected amount %d", amount)
        return False
    log.info("charged %d", amount)
    return True
```

`test_service.py`:

```python
import logging

from service import charge


def test_rejects_non_positive(caplog):
    with caplog.at_level(logging.WARNING, logger="service"):
        assert charge(0) is False
    assert [r.levelname for r in caplog.records] == ["WARNING"]
    assert "rejected amount 0" in caplog.text


def test_info_is_recorded(caplog):
    caplog.set_level(logging.INFO)
    charge(5)
    assert caplog.messages == ["charged 5"]
```

```console
$ pytest -q
..                                                                       [100%]
2 passed
```

Фикстура `caplog` перехватывает записи: `caplog.at_level(...)` задаёт уровень, `caplog.records`/`messages` — результат. Тесты проверяют, что важные события залогированы, не читая stderr.

## Лучшие практики

- Настройка — в точке входа; модули — только `getLogger(__name__)`.
- Один формат на всё приложение, с временем, уровнем, именем логгера.
- Контекст запроса — через фильтр/`ContextVar` или structlog.
- Для сервисов — JSON в stdout, а не файлы.
- Не логируйте секреты и персональные данные; маскируйте на уровне форматтера/фильтра.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [structlog](../../libraries/structlog/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)

## Источники

- [Python: logging.config](https://docs.python.org/3/library/logging.config.html)
- [Python: logging.handlers](https://docs.python.org/3/library/logging.handlers.html)
- [Python: Logging Cookbook](https://docs.python.org/3/howto/logging-cookbook.html)
- [Python: Configuring logging for a library](https://docs.python.org/3/howto/logging.html#configuring-logging-for-a-library)
- [pytest: caplog](https://docs.pytest.org/en/stable/how-to/logging.html)
- [structlog: Standard Library Integration](https://www.structlog.org/en/stable/standard-library.html)
