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
updated: 2026-12-24
---

# structlog: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md), [10 · Декораторы](../../modules/10-decorators-and-closures/basics.ru.md) · **Время:** ~1,5 ч

## О чём эта библиотека

Когда сервис работает в продакшене, единственный способ понять, что произошло, — его журнал. Журнал из строк «user ann logged in after 2 attempts» удобен для чтения глазами, но по нему трудно искать: «все входы, где попыток больше одной» требует регулярных выражений. Structlog предлагает хранить записи как набор полей: событие, пользователь, число попыток. Такие записи легко отправить в систему сбора журналов, фильтровать и считать (подробнее об этом — в [треке наблюдаемости](../../../observability/overview.ru.md)).

К концу материала читатель умеет:

- настроить structlog и писать записи с полями вместо склеенных строк;
- привязывать контекст (идентификатор запроса) ко всем записям;
- добавлять собственные обработчики записей, например для маскировки секретов;
- выбирать формат: читаемый для разработки и JSON для продакшена.

## Как устроен конвейер записи

Аналогия: конвейер на почте. Письмо (запись) движется по ленте; на каждой станции с ним что-то делают: ставят штамп времени, проверяют, закрашивают лишнее, и в конце упаковывают в конверт нужного формата. Structlog — такая лента: запись начинается как словарь, проходит цепочку **процессоров** и на последнем шаге превращается в строку.

```mermaid
flowchart LR
    A["log.info('payment_started', order_id=17)"] --> B["Словарь: event + поля"]
    B --> C["merge_contextvars: добавить контекст запроса"]
    C --> D["add_log_level: уровень"]
    D --> E["mask_secrets: скрыть секреты"]
    E --> F["JSONRenderer: строка"]
    F --> G["Вывод"]
```

Новые термины:

- **Структурированный журнал** — запись как набор именованных полей, а не одна строка.
- **Процессор** — функция, получающая словарь записи и возвращающая изменённый; последний процессор превращает словарь в строку.
- **Привязка (bind)** — добавление полей, которые попадут во все следующие записи этого логгера.
- **Контекстные переменные (contextvars)** — механизм Python, хранящий значение отдельно для каждого запроса или асинхронной задачи; он не даёт данным одного запроса попасть в записи другого.
- **Уровень** — важность записи: `debug`, `info`, `warning`, `error`.

Установка: `pip install structlog`. Примеры запускались на Python 3.15.2, structlog 26.1.0.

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

## Сценарий: журнал обработки платежа

Обработка запроса оплачивает заказ. В журнале нужно: идентификатор запроса в каждой записи (чтобы собрать всю историю одного запроса), номер карты ни при каких условиях не должен попасть в файл, формат — JSON.

```python
import logging

import structlog


def mask_secrets(logger, method_name, event_dict):
    """Processor: hide sensitive values before rendering."""
    for key in ("card", "password"):
        if key in event_dict:
            event_dict[key] = "***"
    return event_dict


structlog.configure(
    processors=[
        structlog.contextvars.merge_contextvars,
        structlog.processors.add_log_level,
        mask_secrets,
        structlog.processors.JSONRenderer(sort_keys=True),
    ],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)
log = structlog.get_logger()


def pay(order_id: int, card: str) -> bool:
    log.info("payment_started", order_id=order_id, card=card)
    ok = card.endswith("1")
    if not ok:
        log.warning("payment_declined", order_id=order_id, reason="bad_card")
    return ok


def handle_request(request_id: str, order_id: int, card: str) -> None:
    structlog.contextvars.bind_contextvars(request_id=request_id)   # added to every record below
    try:
        pay(order_id, card)
        log.info("request_done")
    finally:
        structlog.contextvars.clear_contextvars()


handle_request("r-1", 17, "4111-1111")
handle_request("r-2", 18, "4000-0002")
log.info("outside_request")
```

```text
{"card": "***", "event": "payment_started", "level": "info", "order_id": 17, "request_id": "r-1"}
{"event": "request_done", "level": "info", "request_id": "r-1"}
{"card": "***", "event": "payment_started", "level": "info", "order_id": 18, "request_id": "r-2"}
{"event": "payment_declined", "level": "warning", "order_id": 18, "reason": "bad_card", "request_id": "r-2"}
{"event": "request_done", "level": "info", "request_id": "r-2"}
{"event": "outside_request", "level": "info"}
```

### Разбор

- `bind_contextvars(request_id=...)` вызван один раз в начале запроса, но поле `request_id` появилось во **всех** записях запроса, включая те, что пишет функция `pay`, которой идентификатор не передавался. Это работа процессора `merge_contextvars`.
- После `clear_contextvars()` в конце запроса контекст очищен: запись `outside_request` не содержит `request_id`. Забыть очистку значит получить в чужих записях чужой идентификатор.
- Процессор `mask_secrets` — обычная функция с тремя параметрами, возвращающая словарь. Поле `card` во всех записях заменено на `***`, а вызывающий код передаёт номер как обычно. Защита стоит в одном месте, а не в каждом вызове.
- Порядок процессоров важен: `mask_secrets` стоит **до** `JSONRenderer`, иначе скрывать будет нечего — словарь уже превратится в строку.
- Записи уровня `warning` (`payment_declined`) содержат причину отказа отдельным полем `reason`: по ним можно искать «все отказы по причине `bad_card`» без разбора текста.
- `sort_keys=True` делает порядок полей стабильным, чтобы вывод было удобно сравнивать.

## Что писать в журнал

Событие — это короткое устойчивое имя того, что произошло (`payment_declined`), а не предложение с подставленными значениями. Значения идут полями: `order_id=18`, `reason=bad_card`. Тогда запрос в системе журналов выглядит как фильтр по полю, а не как регулярное выражение, а имя события можно использовать для счётчиков и оповещений.

Уровни выбирают по смыслу для эксплуатации. `info` — штатные вехи (начало и конец обработки). `warning` — нештатная, но обработанная ситуация (отказ платежа, повтор). `error` — сбой, требующий внимания. `debug` — подробности для разработки; в продакшене их отсекает `make_filtering_bound_logger(logging.INFO)`, и записи ниже порога не стоят ничего, кроме вызова функции.

Для исключений используют `log.exception("boom")` внутри `except`. Без процессора `format_exc_info` в записи окажется лишь `"exc_info": true`; с ним появляется поле `exception` с текстом трассировки (последняя строка — `ZeroDivisionError: division by zero`). Поэтому `format_exc_info` включают в конфигурацию для продакшена.

Данные, которые нельзя писать в журнал, — пароли, токены, номера карт, персональные данные. Маскировку делают процессором, а не надеждой на дисциплину разработчиков: один забытый вызов раскрывает секрет навсегда, потому что журналы копируются в системы хранения.

## Журнал в связке со стандартным logging

Большинство библиотек пишут в стандартный `logging`, и в продакшене нужно, чтобы их сообщения попадали в тот же поток и тот же формат, что и записи приложения. Structlog умеет работать поверх `logging`: приложение пишет через `structlog.get_logger()`, а итоговая строка уходит в обычные обработчики с их уровнями и местами вывода. Это даёт единую точку управления: уровни, файлы и отправка на сервер настраиваются как всегда, а структура полей сохраняется. Подробности — в [продвинутой теории](advanced.ru.md).

Для асинхронного кода контекстные переменные особенно важны: в одном потоке выполняются сотни задач, и обычный глобальный контекст перемешал бы их записи, а `contextvars` хранит значение отдельно для каждой задачи ([модуль 14](../../modules/14-asyncio/basics.ru.md)).

Наконец, журнал нужен и разработчику, и эксплуатации, а их потребности различаются. Разработчик читает вывод в терминале, и ему удобны цвет и выровненные колонки (`ConsoleRenderer`). Система сбора журналов читает JSON, и ей нужны стабильные имена полей. Конфигурацию делают зависимой от окружения: если вывод идёт в терминал, включают читаемый формат, иначе JSON. Так одни и те же вызовы `log.info(...)` работают везде.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| сервис в продакшене, журналы собираются системой | structlog + JSON | поля, поиск, контекст запроса |
| разработка, чтение глазами | `ConsoleRenderer` | цвет и выравнивание |
| простой скрипт, пара сообщений | `logging` ([рецепт](../../recipes/logging-setup/overview.ru.md)) | стандартная библиотека |
| красивый вывод отчёта пользователю | [Rich](../rich/overview.ru.md) | это не журнал |
| метрики и трассировка запросов | OpenTelemetry ([трек](../../../observability/overview.ru.md)) | журнал отвечает «что случилось», метрики — «как часто» |
| библиотека, которую используют другие | стандартный `logging` | не навязывать зависимость |

Сравнение: в C# аналог — Serilog ([материал](../../../csharp/libraries/serilog/overview.ru.md)) с шаблонами сообщений и свойствами; идея та же — запись как набор полей.

## Попробуйте сами

1. Вызовите `log.exception("boom")` внутри `except ZeroDivisionError`. Что окажется в записи без `format_exc_info`, а что с ним?
2. Передайте в запись вложенные данные: `log.info("msg", user={"id": 1}, items=[1, 2])`. Как их покажет `JSONRenderer`?
3. Поставьте `mask_secrets` после `JSONRenderer`. Что случится?
4. Забудьте `clear_contextvars()`. Где это проявится?

<details>
<summary>Ответы</summary>

1. Без процессора: `{"exc_info": true, "event": "boom"}` — трассировки нет. С `format_exc_info` перед `JSONRenderer`: поля `event` и `exception`, где последняя строка текста — `ZeroDivisionError: division by zero`.
2. Как вложенный JSON: `{"user": {"id": 1}, "items": [1, 2], "event": "msg"}` (без `sort_keys` порядок полей — по вставке, `event` в конце).
3. Процессор после рендерера получает строку вместо словаря, и присваивание `event_dict[key] = "***"` падает: `TypeError: 'str' object does not support item assignment`. Порядок «обработчики, затем рендерер» обязателен.
4. В записях следующего запроса, обработанного тем же потоком или задачей, останется `request_id` предыдущего, пока его не перезапишут: ошибка видна лишь по неверным идентификаторам в журнале.

</details>

## Итоги

- Structlog хранит записи журнала как словари с полями; конвейер процессоров обрабатывает запись и последним шагом превращает её в строку.
- Событие — устойчивое имя, значения — поля; запросы по полям заменяют регулярные выражения.
- `bind` и контекстные переменные добавляют `request_id` ко всем записям запроса; контекст очищают в конце.
- Секреты скрывает процессор до рендерера; исключения требуют `format_exc_info`.
- В разработке — `ConsoleRenderer`, в продакшене — `JSONRenderer`.

**Дальше:** [продвинутый уровень](advanced.ru.md) связывает structlog со стандартным `logging` и асинхронным кодом; сами записи становятся основой наблюдаемости в [одноимённом треке](../../../observability/overview.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Rich](../rich/overview.ru.md)
- Аналоги: [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)

## Источники

- [structlog: Getting Started](https://www.structlog.org/en/stable/getting-started.html)
- [structlog: Basics](https://www.structlog.org/en/stable/basics.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
