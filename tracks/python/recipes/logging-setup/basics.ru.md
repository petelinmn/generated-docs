---
title: "Настройка логирования: минимальное решение"
lang: ru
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

# Настройка логирования: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2. **Время:** ~25 мин.

## Задача

Приложение должно сообщать, что оно делает: запуск, предупреждения, ошибки с трейсбэком. `print` для этого не подходит: нет уровней, времени, места записи и возможности направить вывод в файл или систему сбора логов, не меняя код.

## Логгеры и уровни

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

- `basicConfig(...)` настраивает корневой логгер: уровень, формат и поток (по умолчанию stderr; здесь stdout ради примера). Вызывается один раз, в точке входа приложения.
- `logging.getLogger(__name__)` — логгер модуля. Имена через точку образуют дерево.
- Уровни по возрастанию: `DEBUG` (10), `INFO` (20), `WARNING` (30), `ERROR` (40), `CRITICAL` (50). Запись ниже уровня не выводится.
- Аргументы `%d`, `%s` подставляются самим `logging`.

Иерархия: дочерний логгер наследует уровень и обработчики родителя, но может задать свой:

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

## Ленивое форматирование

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

Форматирование в стиле `"%s", value` выполняется только если запись реально выводится. F-строка собирается до вызова — даже когда уровень выключен. На дорогих объектах (`__str__` читает данные) это заметно.

## Исключения в логе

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

`log.exception("...")` внутри `except` — это `log.error(..., exc_info=True)`: пишется сообщение и трейсбэк. Не печатайте исключение через `str(e)` — потеряете трейсбэк.

## Ошибки новичка

- `print` вместо логгера.
- Вызывать `basicConfig` в библиотеке или в нескольких модулях: сработает только первый вызов.
- Использовать корневой логгер (`logging.info(...)`) везде вместо `getLogger(__name__)`.
- Логировать секреты (пароли, токены, персональные данные).
- Писать `log.error(str(e))` вместо `log.exception(...)`: трейсбэк теряется.

## Связанные материалы

- [Production](advanced.ru.md)
- [structlog](../../libraries/structlog/overview.ru.md)

## Источники

- [Python: logging](https://docs.python.org/3/library/logging.html)
- [Python: Logging HOWTO](https://docs.python.org/3/howto/logging.html)
- [Python: Logging Cookbook](https://docs.python.org/3/howto/logging-cookbook.html)
