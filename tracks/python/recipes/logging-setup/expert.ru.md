---
title: "Настройка логирования: масштаб и грани"
lang: ru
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

# Настройка логирования: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Масштаб: много процессов и сервисов

- **Один формат во всех сервисах.** JSON с едиными полями (`timestamp`, `level`, `service`, `trace_id`, `message`) позволяет искать по всей системе в одном запросе.
- **Сквозной идентификатор.** `trace_id`/`request_id` передаётся между сервисами в заголовках и попадает в каждую запись; на этом основан распределённый трейсинг (OpenTelemetry).
- **Несколько процессов.** Каждый процесс пишет в свой stdout, а платформа собирает потоки; запись в один файл из нескольких процессов небезопасна — нужен сборщик или `QueueHandler` с общей очередью (`multiprocessing`).
- **Сбор логов.** Контейнер пишет в stdout/stderr, агент (Fluent Bit, Vector, Promtail) отправляет в хранилище; приложению не нужно знать о ротации и маршрутизации.
- **Объём и стоимость.** DEBUG в продакшене выключен; уровень меняют без перезапуска (сигнал, админ-эндпоинт), выборочно по логгерам; шумные записи ограничивают семплированием.

## Подвохи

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

- **Обработчик последней надежды.** Без настройки видны только WARNING и выше (в stderr); INFO пропадает без следа.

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

- **Ошибка форматирования не роняет программу.** Неверные аргументы `%d` печатают traceback в stderr (`logging.raiseExceptions`), но выполнение продолжается — отсюда «молчаливо потерянные» записи.
- **`basicConfig` срабатывает один раз.** Повторный вызов без `force=True` ничего не делает; в Jupyter и тестах это источник путаницы.
- **Дублирование записей.** Обработчик на дочернем логгере и на корневом при `propagate=True` выводит запись дважды.
- **`logging` и потоки/процессы.** Потоки безопасны (обработчики берут блокировку); `fork` с работающим `QueueListener` и общим файлом — нет.
- **Блокирующие обработчики в `async`.** Запись в файл или сеть блокирует event loop; используйте `QueueHandler`.
- **Секреты и персональные данные** попадают в логи через `%s` объектов и тексты исключений; маскируйте.
- **Имя `logging.info` — это корневой логгер** и неявный вызов `basicConfig()`, если обработчиков нет.
- **Дорогие аргументы.** Для тяжёлых вычислений проверяйте `if log.isEnabledFor(logging.DEBUG):`.

## Альтернативы

- **structlog**: структурные записи и контекст поверх `logging`.
- **loguru**: простой API, меньше настроек, но другая модель, чем у стандартной библиотеки.
- **OpenTelemetry Logs**: единый стандарт для логов, метрик и трейсов; `logging` интегрируется через обработчик.
- **Только `print` в контейнере**: допустимо для крошечных скриптов, но без уровней и контекста.

## Вопросы с собеседований

<details><summary>1. Зачем `logging.getLogger(__name__)`?</summary>

Имя логгера повторяет путь модуля, образуя иерархию (`app.db.pool`): уровни и обработчики можно настраивать для целых пакетов, а в записи видно, откуда она.

→ [basics](basics.ru.md#логгеры-и-уровни)

</details>

<details><summary>2. Чем `log.debug("x %s", obj)` лучше f-строки?</summary>

Форматирование откладывается: если уровень выключен, строка не строится и `__str__` не вызывается. f-строка форматируется до вызова.

→ [basics](basics.ru.md#ленивое-форматирование)

</details>

<details><summary>3. Что делает `log.exception(...)`?</summary>

Пишет запись уровня ERROR вместе с трейсбэком текущего исключения; вызывать нужно внутри `except`.

→ [basics](basics.ru.md#исключения-в-логе)

</details>

<details><summary>4. Как должна вести себя библиотека с логами?</summary>

Только `getLogger(__name__)` и `NullHandler` на своём верхнем логгере; обработчики, уровни и форматы настраивает приложение.

→ [advanced](advanced.ru.md#логирование-в-библиотеке)

</details>

<details><summary>5. В чём опасность `dictConfig` по умолчанию?</summary>

`disable_existing_loggers=True`: логгеры, созданные до вызова, отключаются. Почти всегда нужно `False`.

→ [advanced](advanced.ru.md#подвохи-dictconfig)

</details>

<details><summary>6. Как добавить `request_id` во все записи?</summary>

Фильтр (`logging.Filter`) или фабрика записей добавляет поле из `ContextVar`; формат использует `%(request_id)s`.

→ [advanced](advanced.ru.md#контекст-запроса-в-записях)

</details>

<details><summary>7. Как не блокировать поток запроса медленным обработчиком?</summary>

`QueueHandler` кладёт запись в очередь, `QueueListener` в отдельном потоке пишет её в файл/сеть.

→ [advanced](advanced.ru.md#очередь-и-отдельный-поток)

</details>

<details><summary>8. Как тестировать логи?</summary>

Фикстура `caplog` в pytest: `caplog.at_level`, `caplog.records`, `caplog.messages`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>9. Что видит программа, если логирование не настроено?</summary>

Записи WARNING и выше выводятся в stderr обработчиком последней надежды (`logging.lastResort`); INFO и ниже пропадают.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда нужен structlog вместо `logging`?</summary>

Когда нужны структурные записи с контекстом (JSON, поля, `bind`); он работает поверх `logging` и не заменяет его.

→ [expert](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [structlog](../../libraries/structlog/overview.ru.md)
- [15 · Конкурентность](../../modules/15-concurrency/overview.ru.md)

## Источники

- [Python: Logging Cookbook (multiple processes, queues)](https://docs.python.org/3/howto/logging-cookbook.html)
- [Python: logging, thread safety](https://docs.python.org/3/library/logging.html#thread-safety)
- [Python: logging.lastResort](https://docs.python.org/3/library/logging.html#logging.lastResort)
- [Python: logging.raiseExceptions](https://docs.python.org/3/library/logging.html#logging.raiseExceptions)
- [OpenTelemetry: Logs](https://opentelemetry.io/docs/concepts/signals/logs/)
