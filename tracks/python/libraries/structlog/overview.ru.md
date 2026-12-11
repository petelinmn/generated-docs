---
title: "structlog"
lang: ru
track: python
kind: library
doc: overview
slug: structlog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-11
---

# structlog

🌐 **Русский** · [English](overview.en.md)

> structlog — библиотека структурного логирования: запись — это событие с полями, а вывод строится конвейером процессоров.

## Коротко

Обычный лог — строка, из которой поля приходится выдирать регулярками. structlog хранит запись как словарь (`event`, `user`, `ms`…), добавляет контекст через `bind`, прогоняет её через цепочку процессоров (уровень, время, исключения) и выводит как JSON для агрегатора или как читаемый текст для разработчика. Работает поверх стандартного `logging` или независимо от него.

## Ключевые идеи

- `log.info("event_name", key=value)` — событие и поля, а не форматированная строка.
- `bind` создаёт новый логгер с контекстом; `contextvars` переносит контекст запроса без передачи логгера.
- Конвейер **процессоров** настраивается один раз через `structlog.configure`.
- Рендерер — последний процессор: `JSONRenderer` для продакшена, `ConsoleRenderer` для разработки.
- Интеграция со `logging` через `ProcessorFormatter`: один формат для своих и чужих логов.
- `capture_logs` — тесты на логи.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Сервис с агрегатором логов (JSON, поиск по полям) | structlog |
| Скрипт или простая утилита | стандартный `logging` |
| Красивый вывод в терминал для человека | [Rich](../rich/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структурные логи, `bind`, конвейер процессоров, JSON и консольный вывод, уровни |
| [2. Продвинутая теория](advanced.ru.md) | контекст запроса через `contextvars`, интеграция со `logging`, исключения, свои процессоры, тесты с `capture_logs` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Rich](../rich/overview.ru.md) — оформление вывода
- Рецепт: настройка логирования
- Аналоги: [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)
- [Рецепт: настройка логирования](../../recipes/logging-setup/overview.ru.md)
Аналог в JavaScript: [Pino](../../../javascript/libraries/pino/overview.ru.md)
