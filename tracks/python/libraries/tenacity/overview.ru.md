---
title: "Tenacity"
lang: ru
track: python
kind: library
doc: overview
slug: tenacity
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-11
---

# Tenacity

🌐 **Русский** · [English](overview.en.md)

> Tenacity — библиотека повторных попыток: декоратор `@retry` и набор стратегий остановки, ожидания и условий повтора.

## Коротко

Сеть, базы и внешние API время от времени отвечают ошибкой, которая через секунду проходит. Tenacity оборачивает вызов: повторяет при выбранных ошибках или результатах, делает паузы между попытками и сдаётся по правилам. Работает с обычными и `async`-функциями.

## Ключевые идеи

- `@retry(stop=..., wait=..., retry=...)`: **когда сдаться**, **сколько ждать**, **что повторять**.
- Без `stop` повторы бесконечны, а без `retry=` повторяется любая ошибка.
- Итоговая ошибка — `RetryError`; `reraise=True` возвращает исходное исключение.
- Экспоненциальная пауза с джиттером защищает сервер от шквала повторов.
- `Retrying`/`AsyncRetrying` — те же правила для блока кода.
- Повторять можно только идемпотентные операции.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Временные сбои сети и внешних API | tenacity |
| Один повтор в простом скрипте | цикл `for`/`while` |
| Защита от долгих и каскадных сбоев | tenacity + предохранитель (circuit breaker) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `@retry`, условия остановки и ожидания, какие ошибки повторять, `reraise`, повтор по результату |
| [2. Продвинутая теория](advanced.ru.md) | экспоненциальная пауза с джиттером, `Retrying` как блок, async, логирование, статистика, тесты без реальных пауз |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [httpx](../httpx/overview.ru.md) — запросы, которые стоит повторять
- [14 · Asyncio](../../modules/14-asyncio/overview.ru.md)
- Рецепт: async-скрейпер
- Аналоги: [C#: Polly](../../../csharp/libraries/polly/overview.ru.md)
- [Рецепт: асинхронный скрейпер](../../recipes/async-scraper/overview.ru.md)
- [JavaScript: fetch с повторами](../../../javascript/recipes/fetch-with-retry/overview.ru.md)
