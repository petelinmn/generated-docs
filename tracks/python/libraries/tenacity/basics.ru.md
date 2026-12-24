---
title: "Tenacity: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-24
---

# Tenacity: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md), [10 · Декораторы](../../modules/10-decorators-and-closures/basics.ru.md) · **Время:** ~1 ч

## О чём эта библиотека

Вызовы по сети и к внешним сервисам иногда проваливаются по временным причинам: сеть моргнула, сервис перегружен, база перезапускается. Через секунду тот же запрос обычно проходит. Самодельные циклы `for attempt in range(3)` с `try/except` и `sleep` быстро становятся громоздкими и ошибочными: забыли ограничение, повторили то, что повторять нельзя, пауза одинаковая для всех. Tenacity выносит политику повторов в декоратор ([модуль 10](../../modules/10-decorators-and-closures/basics.ru.md)): сколько раз, как долго ждать, какие ошибки повторять.

К концу материала читатель умеет:

- ограничивать число попыток и выбирать паузы между ними;
- повторять только временные ошибки, а не любые;
- решать, что увидит вызывающий код после последней неудачи;
- проверять политику повторов без реального ожидания.

## Как работают повторы

Аналогия: звонок в занятую службу. Первый раз не дозвонились — подождали и набрали снова; не дозвонились — ждём дольше. После нескольких попыток разумно остановиться и сообщить, что связи нет. Если же в ответ слышим «такого номера не существует», перезванивать бессмысленно. Tenacity кодирует именно эти правила: **когда остановиться**, **сколько ждать**, **что считать поводом повторить**.

```mermaid
flowchart TD
    A["Вызов функции"] --> B{"Исключение?"}
    B -->|нет| C["Вернуть результат"]
    B -->|да| D{"Повторять эту ошибку?"}
    D -->|нет| E["Пробросить сразу"]
    D -->|да| F{"Лимит попыток исчерпан?"}
    F -->|да| G["RetryError или исходное исключение"]
    F -->|нет| H["Пауза (wait)"]
    H --> A
```

Новые термины:

- **Временная (transient) ошибка** — сбой, который проходит сам: обрыв соединения, ответ 503, тайм-аут.
- **Постоянная ошибка** — повтор не поможет: неверный запрос (400), нет прав (403), ошибка в коде.
- **Экспоненциальная пауза (backoff)** — паузы растут (0,5 → 1 → 2 → 4 секунды), чтобы не добивать перегруженный сервис частыми запросами.
- **Идемпотентность** — повтор запроса не меняет результат; повторять безопасно только такие операции.

Установка: `pip install tenacity`. Примеры запускались на Python 3.15.2, tenacity 9.2.1.

## Установка

```console
uv add tenacity
```

## retry и ограничение попыток

```python
from tenacity import retry, stop_after_attempt, wait_fixed

calls = {"n": 0}


@retry(stop=stop_after_attempt(3), wait=wait_fixed(0))
def flaky() -> str:
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("down")
    return "ok"


print(flaky(), calls)
```

```text
ok {'n': 3}
```

- `stop_after_attempt(3)` — не больше трёх попыток (вызов + два повтора).
- `wait_fixed(0)` — пауза между попытками (здесь нулевая ради быстрого примера; в коде — секунды).
- Без `stop` декоратор повторяет **бесконечно**, без `wait` — без пауз.

## Что видит вызывающий код

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def bad() -> None:
    raise ValueError("x")


@retry(stop=stop_after_attempt(2), wait=wait_none(), reraise=True)
def bad_reraise() -> None:
    raise ValueError("x")


try:
    bad()
except RetryError as e:
    print("RetryError, last error:", repr(e.last_attempt.exception()), "attempt", e.last_attempt.attempt_number)

try:
    bad_reraise()
except ValueError as e:
    print("original error:", e)
```

```text
RetryError, last error: ValueError('x') attempt 2
original error: x
```

По умолчанию после последней попытки поднимается `RetryError`; ошибка функции лежит в `last_attempt`. С `reraise=True` вызывающий код получает исходное исключение — чаще всего это удобнее, так как существующие `except` продолжают работать.

## Какие ошибки повторять

```python
from tenacity import RetryError, retry, retry_if_exception_type, retry_if_result, stop_after_attempt, wait_none


@retry(retry=retry_if_exception_type(KeyError), stop=stop_after_attempt(3), wait=wait_none())
def only_key() -> None:
    raise ValueError("not in the retry list")


try:
    only_key()
except ValueError as e:
    print("not retried:", e, "| attempts:", only_key.statistics["attempt_number"])


@retry(retry=retry_if_result(lambda r: r is None), stop=stop_after_attempt(3), wait=wait_none())
def poll() -> None:
    return None


try:
    poll()
except RetryError as e:
    print("gave up, last result:", e.last_attempt.result())
```

```text
not retried: not in the retry list | attempts: 1
gave up, last result: None
```

Без `retry=` повторяется любое исключение — включая баги вроде `TypeError`. Повторяйте **только** временные ошибки: `retry_if_exception_type((ConnectionError, TimeoutError))`. `retry_if_result` повторяет по значению (опрос «готово ли»).

## Сценарий: надёжный вызов внешнего API

Клиент из [библиотеки httpx](../httpx/overview.ru.md) вызывает внешний сервис. Сетевые сбои и ответы `5xx` нужно повторять с нарастающей паузой, а `4xx` — нет: неверный запрос не станет верным. Паузы в примере собираются в список вместо реального ожидания (параметр `sleep=`), поэтому пример быстр и детерминирован.

```python
import httpx
from tenacity import (
    RetryCallState, retry, retry_if_exception, stop_after_attempt, wait_exponential,
)

waits: list[float] = []                       # collect pauses instead of really sleeping
calls = {"n": 0}


def server(request: httpx.Request) -> httpx.Response:
    calls["n"] += 1
    path = request.url.path
    if path == "/flaky":
        return httpx.Response(503) if calls["n"] < 4 else httpx.Response(200, json={"ok": True})
    return httpx.Response(400, json={"error": "bad request"})


client = httpx.Client(base_url="https://api.example.com", transport=httpx.MockTransport(server))


def transient(exc: BaseException) -> bool:
    """Retry network failures and 5xx; never retry 4xx - the request itself is wrong."""
    if isinstance(exc, httpx.TransportError):
        return True
    return isinstance(exc, httpx.HTTPStatusError) and exc.response.status_code >= 500


def log_attempt(state: RetryCallState) -> None:
    print(f"attempt {state.attempt_number} failed, next pause {state.next_action.sleep}s")


@retry(
    retry=retry_if_exception(transient),
    stop=stop_after_attempt(5),
    wait=wait_exponential(multiplier=0.5, max=4),
    before_sleep=log_attempt,
    sleep=waits.append,
    reraise=True,
)
def fetch(path: str) -> dict:
    r = client.get(path)
    r.raise_for_status()
    return r.json()


print(fetch("/flaky"), "after", calls["n"], "calls")
calls["n"] = 0
try:
    fetch("/bad")
except httpx.HTTPStatusError as e:
    print("not retried:", e.response.status_code, "calls:", calls["n"])
print("pauses:", waits)
```

```text
attempt 1 failed, next pause 0.5s
attempt 2 failed, next pause 1.0s
attempt 3 failed, next pause 2.0s
{'ok': True} after 4 calls
not retried: 400 calls: 1
pauses: [0.5, 1.0, 2.0]
```

### Разбор

- Первые три вызова `/flaky` вернули `503`, четвёртый — `200`: функция вернула данные после 4 обращений. Вызывающий код ничего не заметил, кроме задержки.
- Паузы `0.5, 1.0, 2.0` — результат `wait_exponential(multiplier=0.5, max=4)`: каждая вдвое длиннее предыдущей, потолок 4 секунды. Если бы все пять попыток провалились, паузы были бы `0.5, 1.0, 2.0, 4.0` (проверено отдельным запуском).
- `/bad` вернул `400`: предикат `transient` сказал «не повторять», исключение вышло сразу, обращение к серверу было одно.
- `before_sleep=log_attempt` вызывается перед каждой паузой и получает состояние попытки (`attempt_number`, `next_action.sleep`): так в журнал попадает история повторов.
- `reraise=True` отдаёт вызывающему исходное исключение `HTTPStatusError`, а не обёртку `RetryError`: существующие `except httpx.HTTPStatusError` продолжают работать.
- Предикат `transient` — обычная функция: политику «что повторять» можно проверить тестом отдельно от сети.

## Какие повторы вредны

Повтор — не бесплатная страховка. Во-первых, он **умножает нагрузку**: если сервис перегружен и тысяча клиентов повторяет запросы без пауз, они добивают его. Поэтому паузы растут, а в больших системах к ним добавляют случайный разброс (`wait_random_exponential`), чтобы клиенты не били в одну секунду. Во-вторых, повтор **небезопасен для операций с побочными эффектами**: если `POST /pay` дошёл до сервера, но ответ потерялся, повтор спишет деньги дважды; такие вызовы повторяют только с ключом идемпотентности. В-третьих, **повтор программных ошибок бессмыслен**: без `retry=` декоратор повторяет любое исключение, и `TypeError` из-за бага будет пробован все пять раз, прежде чем показаться (проверено: 5 попыток).

Нужен и общий предел времени: пять попыток с паузами по 30 секунд превращают сбой в двухминутное ожидание. Для ограничения по времени есть `stop_after_delay`, а `stop_after_attempt(3) | stop_after_delay(10)` останавливается по первому из условий. Обработчик веб-запроса обычно не должен ждать больше пары секунд: пользователь уйдёт раньше, а повторы лучше вынести в фоновую задачу.

## Как проверять политику повторов

Повторы — код, который срабатывает редко и в неудобное время, поэтому его нужно проверять заранее. Реальные паузы в тестах недопустимы: пять попыток с экспоненциальной паузой растянут тест на секунды. Способ из сценария — передать `sleep=` собственную функцию, которая записывает паузу вместо ожидания: тест быстрый, а список пауз можно сравнить с ожидаемым. Второй приём — «ненадёжный» заменитель сервера, который падает заданное число раз и затем отвечает успешно (как `/flaky` с `MockTransport`): так проверяют, что функция в итоге возвращает результат и что число обращений совпадает с ожидаемым.

Отдельно проверяют границы политики. Тест «после лимита вызывающий видит исходное исключение» защищает от случайной смены `reraise`. Тест «ошибка 400 не повторяется» защищает от расширения предиката, которое незаметно превратит каждую ошибку клиента в пять запросов к серверу. Такие проверки дёшевы, а ошибки в политике повторов обнаруживаются обычно во время сбоя, когда исправлять их труднее всего.

Наконец, повторы нужно видеть в работе. Запись каждой попытки (`before_sleep`) вместе со счётчиком и паузой даёт возможность заметить, что сервис «болеет»: если в журнале всё чаще встречаются повторы, это признак проблемы раньше, чем полный отказ. Хорошо настроенные повторы скрывают сбои от пользователя, но не от разработчиков.

Остаётся вопрос, где ставить повторы. Правило: на самом узком вызове, который может временно сломаться (одно обращение к API), а не на всей бизнес-операции. Если обернуть повтором функцию, внутри которой несколько шагов с побочными эффектами, при сбое на последнем шаге повторятся и предыдущие. Кроме того, повторы не следует вкладывать друг в друга: три уровня по три попытки дают девять обращений к уже больному сервису, а ожидание вырастает кратно.

Итоговое правило для проектирования: повтор — это решение о том, что сбой временный и безопасно повторить именно эту операцию. Если нет уверенности ни в том, ни в другом, лучше показать ошибку сразу.

## Когда что использовать

| Ситуация | Решение | Почему |
|---|---|---|
| вызов внешнего API по сети | tenacity: повтор временных ошибок | сбои кратковременны |
| ответ 4xx, ошибка валидации | не повторять | запрос неверен, повтор бесполезен |
| операция не идемпотентна | ключ идемпотентности или без повтора | иначе дубликаты |
| сервис устойчиво недоступен | автоматический выключатель (circuit breaker) | повторы лишь нагружают |
| повтор нужен в фоне, не в запросе | очередь задач ([рецепт](../../recipes/background-tasks/overview.ru.md)) | пользователь не ждёт |
| готовый клиент уже умеет повторы | его собственные настройки | не дублировать |

Сравнение: в C# аналог — Polly ([материал](../../../csharp/libraries/polly/overview.ru.md)) со стратегиями повтора и выключателем; в Tenacity политика задаётся параметрами декоратора.

## Попробуйте сами

1. Пусть все пять попыток падают с `ConnectionError`. Какие паузы будут и сколько вызовов?
2. Уберите `reraise=True`. Что получит вызывающий код после последней неудачи?
3. Уберите `retry=`. Сколько раз попробуется функция, бросающая `TypeError`?
4. Почему в сценарии `/bad` вызвал сервер один раз?

<details>
<summary>Ответы</summary>

1. Паузы `[0.5, 1.0, 2.0, 4.0]`, пять вызовов (пауз на одну меньше, чем попыток: после последней ждать нечего).
2. `RetryError`, внутри которого последняя попытка (`e.last_attempt.exception()`).
3. Пять раз: без предиката повторяется любое исключение, включая программные ошибки.
4. Предикат `transient` вернул `False` для кода 400, поэтому повтор не планировался и исключение сразу вышло наружу.

</details>

## Итоги

- `@retry` превращает ненадёжный вызов в надёжный: политика задаётся `stop`, `wait`, `retry`.
- Повторяют только временные ошибки; предикат `retry=` отделяет сбой сети от неверного запроса.
- Паузы растут экспоненциально и ограничены потолком; число попыток и общее время ограничивают.
- `reraise=True` сохраняет исходное исключение; `before_sleep` пишет историю повторов.
- Повтор безопасен только для идемпотентных операций.

**Дальше:** [продвинутый уровень](advanced.ru.md) разбирает асинхронные повторы, комбинирование условий остановки и тесты; сам вызов выполняет [httpx](../httpx/overview.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)
- Аналоги: [C#: Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [Tenacity: документация](https://tenacity.readthedocs.io/en/latest/)
- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity на GitHub: README](https://github.com/jd/tenacity)
