---
title: "07 · Повторы при отправке платежа"
lang: ru
track: python
kind: code-review
doc: task
slug: 07-payment-retry
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 07 · Повторы при отправке платежа 🟡

🌐 **Русский** · [English](07-payment-retry.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Клиент платёжного шлюза получает повторы. Требования:

- `send(payload)` отправляет платёж и может бросить `TimeoutError` (ответа нет, платёж **мог пройти**) или `ValueError` (шлюз отклонил данные).
- Всего не больше 3 попыток.
- Повторяются только временные ошибки (`TimeoutError`, `ConnectionError`).
- Шлюз не списывает дважды, если повторы приходят с одним и тем же ключом идемпотентности `key`.
- Паузы растут: 1 с, 2 с. Если все попытки неудачны, ошибка доходит до вызывающего.

## Код

`payment_retry.py`:

```python
import time
import uuid
from collections.abc import Callable

RETRIES = 3


def pay(send: Callable[[dict], str], amount: int, sleep=time.sleep) -> str | None:
    attempt = 0
    while attempt <= RETRIES:
        payload = {"amount": amount, "key": str(uuid.uuid4())}
        try:
            return send(payload)
        except Exception as error:
            print(f"attempt {attempt} failed: {error}")
            attempt += 1
            sleep(attempt)
    return None
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · важно · четыре попытки вместо трёх**

`attempt` идёт 0, 1, 2, 3 — четыре вызова. `for attempt in range(1, ATTEMPTS + 1)` читается однозначно.

**Комментарий к PR:** «Здесь 4 попытки, а по требованию 3»

</details>

<details><summary>Проблема 2</summary>

**Строка 11 · блокер · новый ключ идемпотентности в каждой попытке**

После `TimeoutError` платёж мог пройти. Повтор с новым ключом шлюз считает новым платежом и списывает деньги ещё раз. Ключ создаётся один раз, до цикла.

**Комментарий к PR:** «Блокер: двойное списание. Ключ должен быть один на все попытки»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · важно · повторяются и постоянные ошибки**

Отклонённые данные не станут верными со второго раза, а ошибки программирования прячутся за повторами. Лови только `TimeoutError` и `ConnectionError`.

**Комментарий к PR:** «Повторять нужно только временные ошибки»

</details>

<details><summary>Проблема 4</summary>

**Строка 17 · важно · паузы не те и лишняя пауза в конце**

Паузы получаются 1, 2, 3, 4 с, причём после последней неудачи ждать незачем. Нужно `2 ** (attempt - 1)` и без паузы после последней попытки.

**Комментарий к PR:** «Паузы 1, 2 с; после последней попытки не ждать»

</details>

<details><summary>Проблема 5</summary>

**Строка 18 · важно · ошибка превращается в `None`**

Вызывающий не узнает, что случилось, и может счесть платёж отклонённым, хотя он мог пройти. Пробрасывай последнее исключение (`raise`).

**Комментарий к PR:** «Пробрось исключение вместо `None`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 8.** Функция паузы передаётся параметром, чтобы тесты не ждали настоящие секунды. Значение по умолчанию — ссылка на функцию, она неизменяема, поэтому ловушки изменяемого дефолта здесь нет.

</details>

<details><summary>Замечания вне счёта</summary>

Сумму лучше проверять до отправки; `print` вместо `logging`; к паузам обычно добавляют случайный разброс (jitter). На практике для повторов берут [Tenacity](../libraries/tenacity/overview.ru.md).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/payment_retry.py](code/fixed/payment_retry.py), [code/tests/test_payment_retry.py](code/tests/test_payment_retry.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_payment_retry.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Исключения и контекстные менеджеры](../modules/06-exceptions-and-context-managers/overview.ru.md)
- [Tenacity](../libraries/tenacity/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Built-in exceptions: OS exceptions](https://docs.python.org/3/library/exceptions.html#os-exceptions)
- [range](https://docs.python.org/3/library/stdtypes.html#range)

</details>
