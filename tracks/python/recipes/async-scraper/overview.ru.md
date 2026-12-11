---
title: "Асинхронный скрейпер"
lang: ru
track: python
kind: recipe
doc: overview
slug: async-scraper
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-11
---

# Асинхронный скрейпер

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как написать асинхронный сборщик данных со страниц — быстро, но вежливо: с ограничением параллелизма, повторами и обработкой ошибок.

## Коротко

Скрейпер большую часть времени ждёт ответы сети. [asyncio](../../modules/14-asyncio/overview.ru.md) позволяет держать много запросов «в полёте» в одном потоке, [httpx](../../libraries/httpx/overview.ru.md) делает запросы, [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md) разбирает HTML, [tenacity](../../libraries/tenacity/overview.ru.md) повторяет временные сбои. Главное — не перегрузить сайт: ограничить параллелизм и частоту. Все примеры работают без сети: поддельный сервер (`httpx.MockTransport`).

## Ключевые идеи

- `AsyncClient` один на всё приложение (переиспользует соединения).
- `asyncio.gather`/`TaskGroup` запускают запросы параллельно.
- `Semaphore` ограничивает число одновременных запросов.
- Повторять только временные ошибки (сеть, `5xx`, `429`), с экспоненциальной паузой.
- Одна плохая страница не должна ронять остальные.
- Очередь с воркерами и множество увиденных адресов — для обхода сайта.
- `User-Agent`, `robots.txt`, лимит частоты — вежливость.

## Минимальный пример

```python
import asyncio

from bs4 import BeautifulSoup

from fakesite import make_client


async def fetch_title(client, path: str) -> tuple[str, str]:
    response = await client.get(path)
    soup = BeautifulSoup(response.text, "html.parser")
    return path, soup.title.string


async def main() -> None:
    async with make_client() as client:
        results = await asyncio.gather(*(fetch_title(client, p) for p in ["/p1", "/p2", "/p4"]))
    for path, title in results:
        print(path, "->", title)


asyncio.run(main())
```

```text
/p1 -> Page 1
/p2 -> Page 2
/p4 -> Page 4
```

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Сотни–тысячи статичных страниц, ожидание сети | этот рецепт |
| Страницы строит JavaScript | Playwright |
| У сайта есть API | API, а не HTML |
| Большой регулярный обход с хранилищем и расписанием | Scrapy |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | асинхронные запросы `httpx`, разбор `BeautifulSoup`, `asyncio.gather`, заголовки страниц |
| [2. Продвинутая теория](advanced.ru.md) | ограничение параллелизма `Semaphore`, повторы `tenacity`, тайм-ауты, обработка ошибок, вежливость к серверу |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [httpx](../../libraries/httpx/overview.ru.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md) · [tenacity](../../libraries/tenacity/overview.ru.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.ru.md)
- Рецепт: фоновые задачи
- Аналоги: [C#: устойчивый HTTP-клиент](../../../csharp/recipes/http-client-resilience/overview.ru.md)
