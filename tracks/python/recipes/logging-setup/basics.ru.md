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
updated: 2026-12-24
---

# Настройка логирования: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md), [04 · Модули и пакеты](../../modules/04-modules-and-packages/basics.ru.md) · **Время:** ~25 мин.

## О чём этот рецепт

Работающее приложение невидимо: пока всё хорошо, никто не знает, что оно делает, а когда что-то сломалось, остаётся гадать. Журнал (лог) — запись о ходе работы, по которой восстанавливают события. Хороший журнал отвечает на вопросы: что делала программа, когда и где возникла ошибка, какие были входные данные. Рецепт показывает настройку стандартного модуля `logging`: уровни, форматы, вывод одновременно в консоль и в файл.

К концу рецепта читатель умеет:

- создавать логгеры по модулям и выбирать уровень записи;
- настраивать вывод в консоль и в файл с разными уровнями и форматами;
- записывать исключения с трассировкой;
- понимать иерархию логгеров и не получать дублей и потерянных записей.

## Как устроено логирование

Аналогия: система оповещения на заводе. В цехах стоят датчики (логгеры), каждый называется по цеху. Датчик сообщает о событии с важностью: «информация», «предупреждение», «авария». Сообщения идут в пульты (обработчики): на экран дежурного показывают всё важное, в архив — всё подряд. Формат записи (форматтер) определяет, как выглядит строка.

```mermaid
flowchart LR
    A["shop.orders: log.info(...)"] --> B{"Уровень записи ≥ уровня логгера?"}
    B -->|нет| X["Отброшено"]
    B -->|да| C["Обработчик console: уровень INFO"]
    B -->|да| D["Обработчик file: уровень DEBUG"]
    C --> E["Форматтер console → экран"]
    D --> F["Форматтер file → файл"]
```

Новые термины:

- **Логгер (logger)** — объект, через который код пишет записи; имена через точку образуют дерево (`shop` → `shop.orders`).
- **Уровень (level)** — важность записи: `DEBUG` 10, `INFO` 20, `WARNING` 30, `ERROR` 40, `CRITICAL` 50.
- **Обработчик (handler)** — получатель записей: консоль, файл, сервер журналов.
- **Форматтер (formatter)** — шаблон строки записи: уровень, имя, сообщение, время.
- **Распространение (propagate)** — передача записи от логгера к обработчикам родителей вверх по дереву.

Примеры запускались на Python 3.15.2.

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

## Сценарий: журнал магазина в консоль и в файл

Приложение магазина состоит из модулей `orders` и `payments`. Требования: в консоль идут записи от `INFO` (оператору не нужны мелочи), в файл — всё от `DEBUG` в формате, удобном для разбора (с именем функции). Ошибка оплаты записывается с трассировкой. Конфигурация задаётся один раз словарём `dictConfig` в точке входа.

```python
import logging
import logging.config
import sys
import tempfile
from pathlib import Path

LOG_FILE = Path(tempfile.mkdtemp()) / "shop.log"

logging.config.dictConfig({
    "version": 1,
    "disable_existing_loggers": False,
    "formatters": {
        "console": {"format": "%(levelname)-7s %(name)s: %(message)s"},
        "file": {"format": "%(levelname)s|%(name)s|%(funcName)s|%(message)s"},
    },
    "handlers": {
        "console": {"class": "logging.StreamHandler", "stream": sys.stdout, "level": "INFO", "formatter": "console"},
        "file": {"class": "logging.FileHandler", "filename": str(LOG_FILE), "encoding": "utf-8", "level": "DEBUG", "formatter": "file"},
    },
    "loggers": {
        "shop": {"level": "DEBUG", "handlers": ["console", "file"], "propagate": False},
    },
})

orders = logging.getLogger("shop.orders")
payments = logging.getLogger("shop.payments")


def place_order(order_id: int, card: str) -> bool:
    orders.info("placing order %d", order_id)
    orders.debug("validating %d lines", 3)
    try:
        charge(order_id, card)
    except ConnectionError:
        orders.exception("order %d failed", order_id)
        return False
    return True


def charge(order_id: int, card: str) -> None:
    payments.debug("charging order %d", order_id)
    if card == "bad":
        raise ConnectionError("gateway down")
    payments.info("charged order %d", order_id)


place_order(1, "ok")
place_order(2, "bad")
print("--- file ---")
for line in LOG_FILE.read_text(encoding="utf-8").splitlines():
    if not line.startswith(("  ", "Traceback", "~", "^")) and not line.startswith("ConnectionError"):
        print(line)
    elif line.startswith("ConnectionError"):
        print(line)
logging.shutdown()
```

Вывод (пути в трассировке сокращены до `a.py`; после `--- file ---` показано содержимое файла без строк трассировки, кроме последней):

```text
INFO    shop.orders: placing order 1
INFO    shop.payments: charged order 1
INFO    shop.orders: placing order 2
ERROR   shop.orders: order 2 failed
Traceback (most recent call last):
  File "a.py", line 33, in place_order
    charge(order_id, card)
    ~~~~~~^^^^^^^^^^^^^^^^
  File "a.py", line 43, in charge
    raise ConnectionError("gateway down")
ConnectionError: gateway down
--- file ---
INFO|shop.orders|place_order|placing order 1
DEBUG|shop.orders|place_order|validating 3 lines
DEBUG|shop.payments|charge|charging order 1
INFO|shop.payments|charge|charged order 1
INFO|shop.orders|place_order|placing order 2
DEBUG|shop.orders|place_order|validating 3 lines
DEBUG|shop.payments|charge|charging order 2
ERROR|shop.orders|place_order|order 2 failed
ConnectionError: gateway down
```

### Разбор

- В консоли нет `DEBUG`-записей (`validating 3 lines`, `charging order`): уровень обработчика `console` — `INFO`. В файле они есть: уровень обработчика `file` — `DEBUG`. Один логгер, два получателя, разные пороги.
- Уровень логгера `shop` — `DEBUG`: он пропускает всё, а решение «показывать ли» принимают обработчики. Если бы на логгере стоял `INFO`, `DEBUG`-записи не дошли бы до файла.
- Логгеры `shop.orders` и `shop.payments` — потомки `shop` и не имеют своих обработчиков: записи поднимаются к `shop`. Поэтому конфигурируют родителя один раз, а в модулях пишут `logging.getLogger("shop.orders")` (на практике — `getLogger(__name__)`).
- `orders.exception(...)` внутри `except` записал `ERROR` и трассировку; в консоль она попала целиком, а в файле формат `file` добавляет имя функции `place_order` и после строки записи следует та же трассировка.
- `propagate: False` у `shop` запрещает передачу записей корневому логгеру: иначе при наличии у корня обработчика каждая запись была бы выведена дважды (проверено: дубли появляются).
- Формат `file` с `|` и именем функции легко разбирать скриптом или загружать в систему сбора журналов; формат консоли короче и рассчитан на глаза.
- `logging.shutdown()` в конце сбрасывает буферы и закрывает файл: в долгоживущем приложении об этом заботится сам интерпретатор при выходе.

## Типичные ловушки конфигурации

Самая коварная ловушка — `disable_existing_loggers`. Если значение `True` (по умолчанию в `dictConfig`), все логгеры, созданные **до** настройки и не упомянутые в конфигурации, отключаются, и их записи пропадают без ошибки. Проверка: логгер `thirdparty`, созданный до `dictConfig` с `True`, имеет `disabled == True`, и `warning` молча теряется; при `False` запись выводится. Поэтому в приложениях ставят `False`. (Потомки логгеров, упомянутых в конфигурации, например `shop.early` при настроенном `shop`, не отключаются.)

Вторая ловушка — настройка не в том месте. Конфигурацию выполняют один раз, в точке входа приложения, а не в библиотеках и не при импорте модулей: иначе импорт чужого модуля меняет вывод всей программы. Библиотека лишь получает логгер (`getLogger(__name__)`) и пишет записи, а решение о выводе принимает приложение.

Третья — содержимое записей. В журнал нельзя писать пароли, токены, номера карт и персональные данные: журналы копируются, хранятся годами и читаются многими. Соблюдайте и объём: запись на каждой итерации цикла из миллиона элементов заполнит диск. Файл журнала растёт бесконечно, если не ограничить его: для этого служат `RotatingFileHandler` (по размеру) и `TimedRotatingFileHandler` (по времени), а в контейнерах журнал обычно пишут в `stdout`, и ротацию делает платформа.

Выбор уровня — часть дисциплины команды. `DEBUG` — подробности для разработчика, которые в продакшене обычно выключены. `INFO` — вехи работы приложения: запуск, завершение операций. `WARNING` — нештатное, но обработанное событие, на которое стоит обратить внимание. `ERROR` — операция не удалась. `CRITICAL` — приложение не может продолжать работу. Если все записи имеют один уровень, по журналу нельзя отфильтровать важное.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| короткий скрипт | `basicConfig` | одна строка настройки |
| приложение с несколькими получателями | `dictConfig` | консоль, файл, уровни, форматы в одном месте |
| нужен JSON и контекст запроса | [structlog](../../libraries/structlog/overview.ru.md) | поля вместо строк |
| красивая консоль при разработке | `RichHandler` ([Rich](../../libraries/rich/overview.ru.md)) | цвет и трассировки |
| контейнер или Kubernetes | вывод в `stdout`, сбор платформой | не писать файлы внутри контейнера |
| библиотека | только `getLogger(__name__)` | не навязывать вывод приложению |

Сравнение: в C# аналог — `ILogger<T>` из `Microsoft.Extensions.Logging` с провайдерами вывода и уровнями; в Java — SLF4J и Logback. Общий принцип тот же: код пишет в логгер, а вывод настраивается снаружи.

## Попробуйте сами

1. Поставьте `propagate: True` у `shop` и добавьте обработчик корневому логгеру. Что произойдёт с записями?
2. Создайте логгер `thirdparty` до `dictConfig` с `disable_existing_loggers: True`. Что станет с его записями?
3. Какой уровень вернёт `getEffectiveLevel()` у логгера без своего уровня, если у корня `INFO`?
4. Чего не хватит в консоли, если у обработчика `console` убрать уровень `INFO`?

<details>
<summary>Ответы</summary>

1. Каждая запись выводится дважды: сначала обработчиком `shop`, затем — корня (в проверке две строки `shop.x propagate=True`).
2. Логгер получает `disabled = True`, его `warning` теряется молча; при `False` запись выводится.
3. `20` (`INFO`): логгер без своего уровня берёт уровень ближайшего предка с заданным уровнем.
4. Ничего не пропадёт, а добавится лишнее: в консоль пойдут и `DEBUG`-записи (уровень логгера `DEBUG` их пропускает), и оператор утонет в деталях.

</details>

## Итоги

- Логгеры создают по модулям (`getLogger(__name__)`); имена через точку образуют дерево.
- Уровень логгера и уровни обработчиков работают вместе: один поток записей можно показывать на консоли коротко, а в файл писать подробно.
- Конфигурацию делают один раз в точке входа (`dictConfig`, `disable_existing_loggers: False`), а библиотеки только пишут.
- Исключения записывают через `log.exception(...)`; секреты в журнал не попадают.
- `propagate` управляет передачей родителям: лишняя передача даёт дубли.

**Дальше:** [производственный уровень](advanced.ru.md) добавляет ротацию файлов, JSON-формат и контекст запроса; структурированные записи даёт [structlog](../../libraries/structlog/overview.ru.md).

## Связанные материалы

- [Production](advanced.ru.md)
- [structlog](../../libraries/structlog/overview.ru.md)

## Источники

- [Python: logging](https://docs.python.org/3/library/logging.html)
- [Python: Logging HOWTO](https://docs.python.org/3/howto/logging.html)
- [Python: Logging Cookbook](https://docs.python.org/3/howto/logging-cookbook.html)
