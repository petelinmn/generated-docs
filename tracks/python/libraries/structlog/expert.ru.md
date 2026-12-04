---
title: "structlog: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# structlog: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, structlog 26.1.0.

## Справочник

| Процессор | Что делает |
|---|---|
| `merge_contextvars` | подмешивает поля `contextvars` (ставить первым) |
| `add_log_level` / `stdlib.add_log_level` | поле `level` |
| `stdlib.add_logger_name` | имя логгера |
| `TimeStamper(fmt, utc, key)` | временная метка |
| `StackInfoRenderer` | `stack_info=True` → поле `stack` |
| `format_exc_info` | `exc_info` → строка трейсбэка |
| `dict_tracebacks` | `exc_info` → структура |
| `set_exc_info` | `exception()` → `exc_info=True` |
| `CallsiteParameterAdder` | файл, функция, строка вызова |
| `UnicodeDecoder`, `EventRenamer`, `ExceptionRenderer` | служебные |
| `JSONRenderer`, `KeyValueRenderer`, `LogfmtRenderer` | рендереры |
| `dev.ConsoleRenderer` | читаемый вывод |
| `stdlib.ProcessorFormatter.wrap_for_formatter` | отдать запись форматтеру `logging` |

| Элемент `configure` | Значение |
|---|---|
| `processors` | конвейер |
| `wrapper_class` | класс логгера: `make_filtering_bound_logger(level)`, `stdlib.BoundLogger`, `AsyncBoundLogger` |
| `logger_factory` | `PrintLoggerFactory`, `WriteLoggerFactory`, `BytesLoggerFactory`, `stdlib.LoggerFactory` |
| `context_class` | тип словаря контекста (`dict` по умолчанию) |
| `cache_logger_on_first_use` | зафиксировать логгер при первом вызове |

Методы логгера: `debug`, `info`, `warning`, `error`, `critical`, `exception`, `log(level, ...)`; асинхронные варианты `ainfo`, `awarning`… у фильтрующего логгера.

## Внутреннее устройство

`structlog.get_logger()` возвращает ленивый прокси: настоящий логгер строится при первой записи по текущей конфигурации. Вызов `log.info("x", a=1)` собирает `event_dict` из контекста и аргументов, затем передаёт его по цепочке: каждый процессор получает `(logger, method_name, event_dict)`. Последний процессор возвращает строку (или байты, или кортеж аргументов) — она передаётся методу **обёрнутого логгера** (`print`, `write`, `logging.Logger.info`). Фильтрующий логгер (`make_filtering_bound_logger`) заменяет методы ниже порога пустыми функциями: отключённый уровень почти ничего не стоит.

## Подвохи

- **Порядок процессоров.** Рендерер — последним; `format_exc_info` — до него; `merge_contextvars` — первым, иначе поля контекста не попадут в вывод.
- **`cache_logger_on_first_use=True`** фиксирует конфигурацию при первом вызове логгера; последующий `configure` на созданные логгеры не повлияет (особенно заметно в тестах).
- **`bind` возвращает новый логгер:** `log.bind(a=1)` без присваивания ничего не меняет.
- **Контекст `contextvars` не очищается сам:** без `clear_contextvars()` на входе запроса поля предыдущего запроса попадут в логи следующего (в потоках и пулах).
- **Время и порядок ключей:** `TimeStamper` и порядок полей делают вывод недетерминированным; в тестах — `capture_logs` или `sort_keys=True` без времени.
- **Секреты:** любое поле попадает в лог — маскируйте в процессоре.
- **Свой тип в JSON:** `JSONRenderer` вызывает `repr` для неизвестных типов (`default=`); передавайте простые значения.

## Компромиссы и альтернативы

- **Стандартный `logging` + JSON-форматтер** (`python-json-logger`): меньше новых понятий, но контекст и процессоры придётся строить самому.
- **loguru**: простой API, меньше настроек, но другой подход к стандартному `logging`.
- **OpenTelemetry logs**: стандарт для трейсинга; structlog кладёт `trace_id` как обычное поле.
- **structlog**: гибкий конвейер и контекст ценой настройки и порядка процессоров.

## Вопросы с собеседований

<details><summary>1. Что такое структурное логирование?</summary>

Каждая запись — событие с набором именованных полей (`event`, `user`, `ms`), а не строка; вывод — JSON или `key=value`, который удобно искать и агрегировать.

→ [basics](basics.ru.md#зачем-структурные-логи)

</details>

<details><summary>2. Что делает `bind`?</summary>

Возвращает **новый** логгер с добавленным контекстом; исходный не меняется. Контекст попадает в каждую следующую запись.

→ [basics](basics.ru.md#bind-и-контекст)

</details>

<details><summary>3. Что такое процессор?</summary>

Функция `(logger, method_name, event_dict) -> event_dict | str | bytes`: конвейер преобразует запись шаг за шагом; последний должен вернуть то, что принимает логгер (строку для печати).

→ [basics](basics.ru.md#конвейер-процессоров)

</details>

<details><summary>4. Как не передавать логгер через все функции?</summary>

`structlog.contextvars`: `bind_contextvars(...)` на входе запроса и процессор `merge_contextvars` — поля попадают во все записи этого запроса/задачи, в том числе в async.

→ [advanced](advanced.ru.md#контекст-запроса-через-contextvars)

</details>

<details><summary>5. Как сочетать structlog и стандартный `logging`?</summary>

`structlog.stdlib.ProcessorFormatter` на обработчике: записи structlog и чужих библиотек выводятся одним рендерером (`foreign_pre_chain` — для чужих).

→ [advanced](advanced.ru.md#интеграция-со-logging)

</details>

<details><summary>6. Как тестировать логи?</summary>

`structlog.testing.capture_logs()` — список словарей событий; `LogCapture` как процессор.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>7. Как отбросить запись в процессоре?</summary>

`raise structlog.DropEvent`.

→ [advanced](advanced.ru.md#свои-процессоры)

</details>

<details><summary>8. Почему порядок процессоров важен?</summary>

Каждый видит результат предыдущего: рендерер должен быть **последним**, `format_exc_info` — до него, `merge_contextvars` — первым.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Что значит `cache_logger_on_first_use`?</summary>

Конфигурация логгера фиксируется при первом вызове (быстрее); повторный `configure` после этого не повлияет на уже созданные логгеры.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда structlog избыточен?</summary>

Маленький скрипт, где достаточно `logging`; приложение без агрегатора логов и без потребности в полях контекста.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Рецепт: настройка логирования
- Аналоги: [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)

## Источники

- [structlog: API Reference](https://www.structlog.org/en/stable/api.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Performance](https://www.structlog.org/en/stable/performance.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
