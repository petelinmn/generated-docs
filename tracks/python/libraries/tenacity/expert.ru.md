---
title: "Tenacity: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Tenacity: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, tenacity 9.2.1.

## Справочник

| Стратегия `stop` | Когда останавливаться |
|---|---|
| `stop_after_attempt(n)` | после n попыток |
| `stop_after_delay(s)` | через s секунд с начала |
| `stop_before_delay(s)` | если следующая пауза выйдет за s |
| `stop_never` | никогда (по умолчанию) |
| `stop_when_event_set(event)` | по `threading.Event` |
| `a \| b` | при любом из условий (`stop_any`); `stop_all` — при всех |

| Стратегия `wait` | Пауза |
|---|---|
| `wait_none()` | нет (по умолчанию) |
| `wait_fixed(s)` | постоянная |
| `wait_random(min, max)` | случайная |
| `wait_incrementing(start, increment, max)` | линейный рост |
| `wait_exponential(multiplier, max, min, exp_base)` | экспоненциальная |
| `wait_random_exponential(multiplier, max)` | случайная в пределах экспоненты |
| `wait_exponential_jitter(initial, max, exp_base, jitter)` | экспонента + равномерный джиттер |
| `wait_chain(...)` | по списку стратегий поочерёдно |
| `a + b` | сумма пауз |

| Условие `retry` | Повторять, если |
|---|---|
| `retry_if_exception_type(types)` | исключение этого типа |
| `retry_if_not_exception_type(types)` | исключение не этого типа |
| `retry_unless_exception_type(types)` | пока не появится исключение этого типа |
| `retry_if_exception(pred)` | предикат по исключению |
| `retry_if_exception_cause_type(types)` | причина (`__cause__`) этого типа |
| `retry_if_result(pred)` / `retry_if_not_result(pred)` | предикат по результату |
| `retry_if_exception_message(...)`, `retry_if_not_exception_message(...)` | по тексту ошибки |
| `retry_any(...)`, `retry_all(...)`, `a \| b`, `a & b` | комбинации |

| Параметр `retry`/`Retrying` | Назначение |
|---|---|
| `reraise` | поднять исходную ошибку вместо `RetryError` |
| `retry_error_callback` | вернуть значение вместо `RetryError` |
| `before`, `after`, `before_sleep` | обратные вызовы |
| `sleep` | функция паузы (подмена в тестах) |
| `retry_error_cls` | свой класс итоговой ошибки |

## Внутреннее устройство

Декоратор создаёт объект `Retrying` (или `AsyncRetrying`) и вызывает функцию в цикле. После каждой попытки строится `RetryCallState` (номер, результат или ошибка, время). Последовательность: функция → `retry(state)` решает, повторять ли → `stop(state)` решает, сдаваться ли → `wait(state)` вычисляет паузу → `before_sleep` → `sleep` → следующая попытка. Поэтому `stop_after_delay` не прервёт уже идущую попытку.

```python
from tenacity import RetryError, retry, stop_after_attempt, wait_none


@retry(stop=stop_after_attempt(2), wait=wait_none())
def g() -> None:
    raise KeyError("k")


try:
    g()
except RetryError as e:
    print(type(e).__name__, "| cause:", repr(e.__cause__))
```

```text
RetryError | cause: KeyError('k')
```

`RetryError` связан с исходной ошибкой через `__cause__`. Стратегии — обычные вызываемые объекты `state -> значение`: свою можно написать функцией.

## Подвохи

- **Неидемпотентные операции.** Запрос прошёл, ответ потерялся, повтор выполнит действие второй раз. Нужны ключи идемпотентности или повторять только чтение.
- **`@retry` без параметров** повторяет вечно и любые ошибки, включая баги.
- **Вложенные повторы** умножают попытки: 3 × 3 = 9 запросов; повторяйте на одном уровне.
- **`stop_after_delay`** проверяется между попытками: долгая попытка всё равно дойдёт до конца; ограничьте и таймаут вызова.
- **Повторы без джиттера** при массовом сбое дают шквал запросов (thundering herd).
- **Блокирующая пауза.** Синхронный `@retry` вызывает `time.sleep` и блокирует поток; в async-коде используйте async-функцию, иначе будет блокирован event loop.
- **Секреты в логах:** `before_sleep_log` пишет текст исключений.

## Компромиссы и альтернативы

- **Цикл вручную**: ноль зависимостей, но каждый раз заново пишется логика пауз и условий.
- **`backoff`**: похожая библиотека с декораторами.
- **Встроенные повторы клиентов** (`httpx.HTTPTransport(retries=…)`, urllib3 `Retry`): только для ошибок соединения; для остального нужен tenacity.
- **Предохранитель (circuit breaker)** — отдельный паттерн: повторы лечат кратковременные сбои, предохранитель защищает от долгих.

## Вопросы с собеседований

<details><summary>1. Что делает `@retry` без аргументов?</summary>

Повторяет функцию при **любом** исключении, без ограничения числа попыток и без паузы. Практически всегда нужно задать `stop` и `wait`.

→ [basics](basics.ru.md#retry-и-ограничение-попыток)

</details>

<details><summary>2. Что выбросит функция, когда попытки кончились?</summary>

`RetryError` с последней попыткой в `last_attempt`; `reraise=True` — исходное исключение.

→ [basics](basics.ru.md#что-видит-вызывающий-код)

</details>

<details><summary>3. Как повторять только определённые ошибки?</summary>

`retry=retry_if_exception_type(...)`; остальные ошибки пробрасываются сразу, без повторов.

→ [basics](basics.ru.md#какие-ошибки-повторять)

</details>

<details><summary>4. Зачем джиттер в экспоненциальной паузе?</summary>

Чтобы множество клиентов не повторяли запросы одновременно (thundering herd): случайная добавка разносит попытки по времени.

→ [advanced](advanced.ru.md#экспоненциальная-пауза-и-джиттер)

</details>

<details><summary>5. Как повторять по результату, а не по ошибке?</summary>

`retry_if_result(predicate)`; по исчерпании попыток — `RetryError` (или `retry_error_callback`).

→ [basics](basics.ru.md#какие-ошибки-повторять)

</details>

<details><summary>6. Как тестировать код с повторами без ожидания?</summary>

`wait_none()` в тестах или поддельный `sleep=` в `Retrying`; проверять `statistics`.

→ [advanced](advanced.ru.md#тесты-без-реальных-пауз)

</details>

<details><summary>7. Работает ли `@retry` с async-функциями?</summary>

Да: декоратор сам выбирает вариант (`AsyncRetrying`) и использует `asyncio.sleep`.

→ [advanced](advanced.ru.md#async)

</details>

<details><summary>8. Что нельзя повторять без оглядки?</summary>

Неидемпотентные операции (платёж, создание заказа) — повтор после потерянного ответа удвоит эффект; нужны ключи идемпотентности.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Что такое `TryAgain`?</summary>

Исключение-сигнал: «повтори», независимо от `retry=`; используют внутри функции для своей логики.

→ [advanced](advanced.ru.md#блок-retrying-и-обратные-вызовы)

</details>

<details><summary>10. Чем tenacity лучше самодельного цикла?</summary>

Декларативные условия, комбинируемые стратегии, async, логирование и статистика из коробки; цикл — меньше зависимостей для простого случая.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)
- Аналоги: [C#: Polly](../../../csharp/libraries/polly/overview.ru.md)

## Источники

- [Tenacity: API Reference](https://tenacity.readthedocs.io/en/latest/api.html)
- [Tenacity: документация](https://tenacity.readthedocs.io/en/latest/)
- [AWS: Exponential Backoff And Jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [httpx: Transports (retries)](https://www.python-httpx.org/advanced/transports/)
