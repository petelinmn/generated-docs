---
title: "10 · Ограничитель частоты запросов"
lang: ru
track: python
kind: code-review
doc: task
slug: 10-rate-limiter
part: 3
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 10 · Ограничитель частоты запросов 🔴

🌐 **Русский** · [English](10-rate-limiter.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Ограничитель используется из нескольких потоков веб-сервера. Требования:

- Не больше `limit` разрешений на пользователя за `window` секунд (скользящее окно).
- `allow` потокобезопасен.
- Отклонённый запрос не расходует квоту.
- Переводы системных часов не влияют на работу.
- Память не растёт бесконечно из-за пользователей, которые больше не приходят: для этого есть `cleanup`.

## Код

`rate_limiter.py`:

```python
import threading
import time
from collections.abc import Callable


class RateLimiter:
    def __init__(self, limit: int, window: float, clock: Callable[[], float] = time.time):
        self.limit = limit
        self.window = window
        self.clock = clock
        self.calls: dict[str, list[float]] = {}
        self.lock = threading.Lock()

    def allow(self, user: str) -> bool:
        now = self.clock()
        calls = self.calls.setdefault(user, [])
        calls[:] = [t for t in calls if now - t < self.window]
        calls.append(now)

        if len(calls) > self.limit:
            return False
        return True

    def cleanup(self) -> None:
        now = self.clock()
        for user, calls in self.calls.items():
            if not calls or now - calls[-1] >= self.window:
                del self.calls[user]
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · важно · настенные часы вместо монотонных**

`time.time` прыгает при синхронизации и переводе часов: назад — пользователь заблокирован надолго, вперёд — лимит сбрасывается. Для интервалов нужен `time.monotonic`.

**Комментарий к PR:** «Интервалы считаем через `time.monotonic`»

</details>

<details><summary>Проблема 2</summary>

**Строка 16 · блокер · блокировка объявлена, но не используется**

Проверка и изменение списка не атомарны: два потока одновременно видят свободное место, а `calls[:] = …` может стереть чужую запись. GIL от этого не защищает, а в сборках без GIL тем более. Всё тело `allow` — под `with self.lock`.

**Комментарий к PR:** «Блокер: `self.lock` не берётся нигде»

</details>

<details><summary>Проблема 3</summary>

**Строки 18 и 20 · важно · отклонённые запросы расходуют квоту**

Время записывается до проверки. Клиент, который повторяет запрос чаще окна, не разблокируется никогда, а список растёт. Сначала проверь `>= self.limit`, потом добавляй.

**Комментарий к PR:** «Добавляй отметку только для разрешённого запроса»

</details>

<details><summary>Проблема 4</summary>

**Строка 26 · важно · удаление из словаря во время обхода**

После первого `del` следующий шаг цикла бросает `RuntimeError: dictionary changed size during iteration`. Обходи копию `list(self.calls.items())` и держи блокировку.

**Комментарий к PR:** «`cleanup` падает на первом же удалении»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 17.** Присваивание срезу меняет тот же список, на который ссылается словарь, — это намеренно: обычное `calls = [...]` создало бы новый список, и в словаре остался бы старый.

</details>

<details><summary>Замечания вне счёта</summary>

`if …: return False; return True` можно свернуть. Ограничитель живёт в памяти одного процесса: при нескольких воркерах лимит умножается — нужен общий счётчик, например в [Redis](../../redis/overview.ru.md). `deque` был бы быстрее списка.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/rate_limiter.py](code/fixed/rate_limiter.py), [code/tests/test_rate_limiter.py](code/tests/test_rate_limiter.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_rate_limiter.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Потоки и процессы](../modules/15-concurrency/overview.ru.md)
- [Декораторы и замыкания](../modules/10-decorators-and-closures/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [time.monotonic](https://docs.python.org/3/library/time.html#time.monotonic)
- [threading.Lock](https://docs.python.org/3/library/threading.html#lock-objects)

</details>
