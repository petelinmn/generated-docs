---
title: "Настройка логирования"
lang: ru
track: python
kind: recipe
doc: overview
slug: logging-setup
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-11
---

# Настройка логирования

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как настроить логирование в приложении и в библиотеке на стандартном `logging` — от `basicConfig` до JSON, ротации и тестов.

## Коротко

Логи — основной способ понять, что происходило в программе. Стандартный модуль `logging` строит иерархию логгеров (`app.db.pool`), обработчики (куда писать) и форматтеры (как выглядит запись). Приложение настраивает всё это один раз при старте (`basicConfig` или `dictConfig`), а модули просто пишут в `logging.getLogger(__name__)`. Библиотека не настраивает ничего.

## Ключевые идеи

- Логгер на модуль: `log = logging.getLogger(__name__)`.
- Уровни `DEBUG … CRITICAL`; уровень задаёт и логгер, и обработчик.
- Ленивое форматирование: `log.info("x %s", value)`, не f-строка.
- `log.exception` в `except` пишет трейсбэк.
- Настройка — в одном месте приложения; библиотеки — только `NullHandler`.
- Для продакшена: JSON и контекст запроса; для скорости — очередь.

## Минимальный пример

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

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Любое приложение, библиотека | стандартный `logging` |
| Нужны структурные записи с контекстом | [structlog](../../libraries/structlog/overview.ru.md) поверх `logging` |
| Красивый вывод в терминал при разработке | `RichHandler` из [Rich](../../libraries/rich/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `logging.getLogger(__name__)`, уровни, формат, `basicConfig`, исключения в логе |
| [2. Продвинутая теория](advanced.ru.md) | `dictConfig`, обработчики и ротация, фильтры с контекстом, логирование в библиотеке, JSON, очередь, тесты `caplog` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [structlog](../../libraries/structlog/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)
- [06 · Исключения и контекстные менеджеры](../../modules/06-exceptions-and-context-managers/overview.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)
- Аналоги: [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)
- Безопасность приложений: [Логи и обработка ошибок](../../../application-security/modules/13-logging-and-errors/overview.ru.md)
