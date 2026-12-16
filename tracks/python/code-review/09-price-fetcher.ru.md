---
title: "09 · Параллельный опрос поставщиков"
lang: ru
track: python
kind: code-review
doc: task
slug: 09-price-fetcher
part: 3
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 09 · Параллельный опрос поставщиков 🔴

🌐 **Русский** · [English](09-price-fetcher.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис опрашивает поставщиков на `asyncio`. Требования:

- `fetch(name)` — корутина, возвращает цену; может зависнуть или упасть.
- Одновременно не больше `limit` запросов.
- Ответ дольше `timeout` секунд или ошибка — поставщика просто нет в результате.
- Отмена всей операции должна отменять запросы.
- Результат сообщается аудиту в фоне (`audit(result)`), ответ его не ждёт, но запись не должна потеряться.

## Код

`price_fetcher.py`:

```python
import asyncio
import time


async def fetch_prices(names, fetch, audit, limit=5, timeout=1.0) -> dict[str, int]:
    prices = {}
    semaphore = asyncio.Semaphore(limit)

    async def one(name):
        async with asyncio.Semaphore(limit):
            for _ in range(2):
                try:
                    prices[name] = await fetch(name)
                    return
                except:
                    time.sleep(0.05)

    await asyncio.wait_for(
        asyncio.gather(*(one(n) for n in names)),
        timeout,
    )

    asyncio.create_task(audit(prices))
    return prices
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · блокер · ограничение не работает**

Каждый вызов создаёт **свой** семафор и сразу его занимает — никто никого не ждёт. Все запросы уходят разом, поставщик банит клиента. Используй общий `semaphore`, созданный выше.

**Комментарий к PR:** «Блокер: новый семафор на каждый запрос, лимита нет»

</details>

<details><summary>Проблема 2</summary>

**Строка 15 · важно · отмена проглатывается**

Голый `except:` ловит `asyncio.CancelledError` (это `BaseException`). Отменённый запрос повторяется, отмена и таймаут перестают работать. Лови `Exception`.

**Комментарий к PR:** «`except Exception`, иначе отмена не работает»

</details>

<details><summary>Проблема 3</summary>

**Строка 16 · блокер · блокирующий сон в корутине**

`time.sleep` останавливает весь event loop: на это время замирают все запросы и весь сервис. Нужно `await asyncio.sleep`.

**Комментарий к PR:** «Блокер: `time.sleep` стопорит event loop»

</details>

<details><summary>Проблема 4</summary>

**Строка 18 · важно · общий таймаут вместо таймаута на поставщика**

Один зависший поставщик отменяет всё и роняет функцию с `TimeoutError`, хотя остальные уже ответили. Таймаут нужен внутри `one`: `async with asyncio.timeout(timeout)`.

**Комментарий к PR:** «Таймаут должен быть на каждый запрос»

</details>

<details><summary>Проблема 5</summary>

**Строка 23 · важно · задача без ссылки может исчезнуть**

Event loop хранит только слабую ссылку на задачу. Если не сохранить свою, задачу может удалить сборщик мусора до завершения, а её исключение останется незамеченным. Складывай задачи в набор и удаляй по `add_done_callback`.

**Комментарий к PR:** «Сохрани ссылку на фоновую задачу»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 13.** Запись в общий словарь из нескольких корутин безопасна без блокировок: все они работают в одном потоке, а переключение происходит только на `await`, не посреди присваивания.

</details>

<details><summary>Замечания вне счёта</summary>

Порядок ключей результата зависит от того, кто ответил раньше. `audit` получает тот же словарь, что и вызывающий: если вызывающий его меняет, передай копию.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/price_fetcher.py](code/fixed/price_fetcher.py), [code/tests/test_price_fetcher.py](code/tests/test_price_fetcher.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_price_fetcher.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Asyncio](../modules/14-asyncio/overview.ru.md)
- [Потоки и процессы](../modules/15-concurrency/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [asyncio.create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [Task cancellation](https://docs.python.org/3/library/asyncio-task.html#task-cancellation)

</details>
