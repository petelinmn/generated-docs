---
title: "structlog: базовая теория"
lang: ru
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

# structlog: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, structlog 26.1.0.

## Установка

```console
uv add structlog
```

## Зачем структурные логи

Строка `user ann logged in after 2 attempts` читается человеком, но по ней трудно искать «все входы с attempts > 1». Структурная запись хранит поля отдельно: `{"event": "user_login", "user": "ann", "attempts": 2}`.

## Первая настройка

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

- `add_log_level` добавляет поле `level`.
- `JSONRenderer` — последний процессор: превращает словарь в строку.
- `make_filtering_bound_logger(logging.INFO)` отбрасывает записи ниже INFO — `debug` не напечатан.
- Событие — первый аргумент (`event`), поля — именованные аргументы.

## Вывод для разработчика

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

`ConsoleRenderer` печатает читаемую строку (`colors=True` по умолчанию; ключи сортируются — `sort_keys=True`). Обычно в разработке берут его, в проде — JSON.

## bind и контекст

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

`bind` не меняет исходный логгер, а возвращает новый — безопасно делиться логгером между потоками. `unbind` и `try_unbind` убирают ключи, `new` заменяет весь контекст.

## Конфигурация по умолчанию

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

Без `configure` structlog работает с цветным консольным выводом и фильтрующим логгером — подходит для экспериментов; для приложения настройте явно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Rich](../rich/overview.ru.md)
- Аналоги: [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)

## Источники

- [structlog: Getting Started](https://www.structlog.org/en/stable/getting-started.html)
- [structlog: Basics](https://www.structlog.org/en/stable/basics.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
