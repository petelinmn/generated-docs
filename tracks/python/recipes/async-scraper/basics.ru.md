---
title: "Асинхронный скрейпер: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-24
---

# Асинхронный скрейпер: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 14 · asyncio](../../modules/14-asyncio/basics.ru.md), [httpx](../../libraries/httpx/overview.ru.md), [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md), [tenacity](../../libraries/tenacity/overview.ru.md) · **Время:** ~30 мин.

## О чём этот рецепт

Сбор данных со страниц упирается не в процессор, а в ожидание: запрос ушёл, и программа простаивает, пока придёт ответ. Если ходить по адресам по очереди, время растёт как сумма всех ожиданий. Страницы друг от друга не зависят, поэтому их можно запрашивать одновременно, и общее время приближается к самому долгому запросу. Рецепт собирает асинхронный сборщик из библиотек трека: [httpx](../../libraries/httpx/overview.ru.md) загружает, [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md) разбирает, [tenacity](../../libraries/tenacity/overview.ru.md) повторяет при сбоях, а `asyncio` управляет параллелизмом.

К концу рецепта читатель умеет:

- загружать несколько страниц одновременно через один `AsyncClient`;
- ограничивать число параллельных запросов семафором;
- повторять временные сбои и не терять остальные страницы из-за одной плохой;
- проверять сборщик без сети с помощью подставного сервера.

## Как устроен асинхронный сборщик

Аналогия: официанты и кухня. Один официант (поток выполнения) принимает заказы у десятков столов. Отправив заказ на кухню, он не стоит и не ждёт у окна, а идёт к другому столу; когда блюдо готово, возвращается к первому. Столики — это страницы, кухня — сайт. Но у кухни есть предел: если официант засыпет её сотней заказов разом, она не справится, поэтому одновременных заказов на кухню ограничивают.

```mermaid
flowchart TD
    A["Список адресов"] --> B["gather: запустить все корутины"]
    B --> C{"Семафор: свободно ≤ limit?"}
    C -->|ждать| C
    C -->|войти| D["get_html: запрос httpx"]
    D --> E{"Ошибка?"}
    E -->|5xx / сеть| F["tenacity: повторить"]
    F --> D
    E -->|4xx| G["Записать error КОД"]
    E -->|успех| H["Beautiful Soup: заголовок"]
    G --> I["Словарь результатов"]
    H --> I
```

Новые термины:

- **Корутина (coroutine)** — функция `async def`, которая умеет приостанавливаться на `await`, уступая место другим.
- **Семафор (`asyncio.Semaphore`)** — счётчик допусков: внутри блока одновременно находится не больше заданного числа корутин.
- **`gather`** — запуск набора корутин одновременно и сбор их результатов в порядке аргументов.
- **Подставной сервер (mock)** — функция вместо сети, возвращающая заранее заданные ответы; тесты становятся быстрыми и повторяемыми.
- **Вежливость (politeness)** — ограничение частоты запросов и соблюдение правил сайта, чтобы не нагружать чужой сервер.

Примеры запускались на Python 3.15.2, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1.

## Задача

Достать заголовки нескольких страниц. Запросы к сети медленные, но независимые — их можно выполнять одновременно. Чтобы примеры работали без сети и давали одинаковый результат, используется поддельный сервер на `httpx.MockTransport`: он отвечает с задержкой 50 мс, на `/flaky` два раза возвращает 503, а неизвестные адреса — 404.

`fakesite.py`:

```python
import asyncio

import httpx

PAGES = {
    "/": '<a href="/p1">One</a> <a href="/p2">Two</a> <a href="/p4">Four</a> <a href="/flaky">Flaky</a> <a href="/missing">Gone</a>',
    "/p1": "<html><head><title>Page 1</title></head><body><a href='/p2'>next</a></body></html>",
    "/p2": "<html><head><title>Page 2</title></head><body><a href='/p4'>next</a></body></html>",
    "/p4": "<html><head><title>Page 4</title></head><body></body></html>",
    "/flaky": "<html><head><title>Flaky page</title></head></html>",
}
STATS = {"active": 0, "max_active": 0, "calls": {}}


async def handler(request: httpx.Request) -> httpx.Response:
    """A fake server: 50 ms latency, /flaky answers 503 twice, unknown paths give 404."""
    path = request.url.path
    STATS["calls"][path] = STATS["calls"].get(path, 0) + 1
    STATS["active"] += 1
    STATS["max_active"] = max(STATS["max_active"], STATS["active"])
    try:
        await asyncio.sleep(0.05)
        if path == "/flaky" and STATS["calls"][path] <= 2:
            return httpx.Response(503)
        if path in PAGES:
            return httpx.Response(200, text=PAGES[path])
        return httpx.Response(404)
    finally:
        STATS["active"] -= 1


def make_client() -> httpx.AsyncClient:
    return httpx.AsyncClient(transport=httpx.MockTransport(handler), base_url="https://site.test", timeout=5.0)
```

## Минимальное решение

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

- `make_client()` — один `AsyncClient` на всё приложение; `async with` закрывает соединения.
- `fetch_title` — корутина: запрос, разбор, заголовок.
- `asyncio.gather(*...)` запускает все корутины одновременно и возвращает результаты в порядке аргументов.

## Зачем параллельно

```python
import asyncio
import time

from fakesite import make_client


async def main() -> None:
    paths = ["/p1", "/p2", "/p4"]
    async with make_client() as client:
        start = time.perf_counter()
        for path in paths:                                   # one after another
            await client.get(path)
        sequential = time.perf_counter() - start

        start = time.perf_counter()
        await asyncio.gather(*(client.get(p) for p in paths))   # all at once
        concurrent = time.perf_counter() - start
    print("sequential is slower:", sequential > concurrent * 2)


asyncio.run(main())
```

```text
sequential is slower: True
```

Пока один запрос ждёт ответ, другие уже в пути; общее время — по самому долгому, а не сумма. С реальными сайтами выигрыш во много раз.

## Ссылки со страницы

```python
import asyncio
from urllib.parse import urljoin

from bs4 import BeautifulSoup

from fakesite import make_client


async def main() -> None:
    async with make_client() as client:
        response = await client.get("/")
        soup = BeautifulSoup(response.text, "html.parser")
        links = [urljoin(str(response.url), a["href"]) for a in soup.find_all("a", href=True)]
    print(links)


asyncio.run(main())
```

```text
['https://site.test/p1', 'https://site.test/p2', 'https://site.test/p4', 'https://site.test/flaky', 'https://site.test/missing']
```

`urljoin` превращает относительные ссылки в абсолютные (см. [Beautiful Soup](../../libraries/beautifulsoup/advanced.ru.md)).

## Ошибки новичка

- Создавать `AsyncClient` на каждый запрос: нет повторного использования соединений.
- `gather` по тысяче адресов без ограничения: тысяча соединений и бан от сайта.
- Блокирующий код (`requests`, `time.sleep`) внутри корутины: останавливает весь event loop.
- Игнорировать коды ответов: страница `404` разбирается как «пустая».
- Нет `User-Agent` и тайм-аутов.

## Сценарий: обход каталога с лимитом и повторами

Нужно собрать заголовки всех страниц, на которые ведут ссылки с главной. Условия: не более двух запросов одновременно, временные сбои (`503`) повторять до трёх раз, а страница с `404` не должна обрушить обход — её результат записывается как ошибка. Подставной сервер из `fakesite.py` (выше) отвечает с задержкой 50 мс и на `/flaky` дважды возвращает `503`.

```python
import asyncio
from urllib.parse import urljoin

import httpx
from bs4 import BeautifulSoup
from tenacity import retry, retry_if_exception, stop_after_attempt, wait_none

from fakesite import STATS, make_client


def transient(exc: BaseException) -> bool:
    return isinstance(exc, httpx.TransportError) or (
        isinstance(exc, httpx.HTTPStatusError) and exc.response.status_code >= 500
    )


@retry(retry=retry_if_exception(transient), stop=stop_after_attempt(3), wait=wait_none(), reraise=True)
async def get_html(client: httpx.AsyncClient, path: str) -> str:
    response = await client.get(path)
    response.raise_for_status()
    return response.text


async def crawl(paths: list[str], limit: int = 2) -> dict[str, str]:
    """Return {path: title or error}; never lets one bad page break the rest."""
    sem = asyncio.Semaphore(limit)                  # at most `limit` requests at once

    async with make_client() as client:
        async def one(path: str) -> tuple[str, str]:
            async with sem:
                try:
                    html = await get_html(client, path)
                except httpx.HTTPStatusError as e:
                    return path, f"error {e.response.status_code}"
                title = BeautifulSoup(html, "html.parser").title
                return path, title.string if title else "no title"

        return dict(await asyncio.gather(*(one(p) for p in paths)))


async def main() -> None:
    async with make_client() as client:
        root = BeautifulSoup((await client.get("/")).text, "html.parser")
    paths = [urljoin("https://site.test/", a["href"]).removeprefix("https://site.test") for a in root.find_all("a", href=True)]
    results = await crawl(paths)
    for path, title in results.items():
        print(f"{path:10} {title}")
    print("max parallel requests:", STATS["max_active"], "| /flaky calls:", STATS["calls"]["/flaky"])


asyncio.run(main())
```

```text
/p1        Page 1
/p2        Page 2
/p4        Page 4
/flaky     Flaky page
/missing   error 404
max parallel requests: 2 | /flaky calls: 3
```

### Разбор

- Пять адресов обработаны за один вызов `crawl`; результат — словарь `{адрес: заголовок или ошибка}` в порядке входного списка.
- `/flaky` получил `503` дважды и `200` с третьего раза: `tenacity` повторил запрос внутри `get_html` (счётчик показывает 3 обращения), страница в итоге разобрана как обычная.
- `/missing` вернул `404`: `raise_for_status()` бросил `HTTPStatusError`, предикат `transient` не счёл его временным, повтора не было, и запись `error 404` попала в результат. Остальные страницы не пострадали, потому что ошибка поймана внутри `one`.
- `Semaphore(2)` удерживал не более двух запросов одновременно: `max parallel requests: 2` — значение, которое сам подставной сервер насчитал в `STATS["max_active"]`.
- Пять адресов по 50 мс при двух параллельных запросах дают три «волны» вместо пяти последовательных, и выигрыш растёт с числом страниц.
- `title.string if title else "no title"` защищает от страницы без заголовка: `soup.title` вернул бы `None`.

## Вежливость и устойчивость

Параллелизм — оружие обоюдоострое. Сотня одновременных запросов к одному сайту выглядит как атака, и сайт вправе заблокировать клиента. Поэтому лимит параллелизма — не оптимизация, а обязательная часть сборщика: проверка с `limit=10` показала, что все пять запросов уходят одновременно (`max_active == 5`), а `limit=2` удерживает два. Для реальных сайтов лимит выбирают малым (единицы), добавляют паузу между запросами, уважают `robots.txt` и условия использования, указывают `User-Agent` с контактом.

Устойчивость — вторая задача. В обходе тысячи страниц хоть одна упадёт, поэтому ошибку одной страницы нужно локализовать, как здесь: результат ошибки — тоже результат. Предел повторов важен: проверка с `stop_after_attempt(2)` оставила `/flaky` с итогом `error 503` — сборщик честно сообщил, что страницу получить не удалось, вместо бесконечных попыток. Все ошибки следует записать в журнал ([рецепт логирования](../logging-setup/overview.ru.md)) и выдать итоговую сводку: сколько страниц собрано, сколько нет и почему.

Блокирующий код в корутине — главный враг асинхронного сборщика. Вызов `requests.get` или `time.sleep` внутри `async def` останавливает цикл событий, и все «параллельные» запросы выстраиваются в очередь. Для тяжёлой синхронной работы (разбор огромных документов) используют `asyncio.to_thread` ([рецепт фоновых задач](../background-tasks/overview.ru.md)).

## Что делать с собранными данными

Заголовки в словаре — лишь промежуточный результат. Обычно сборщик продолжает работу: данные проверяют (например, моделями [Pydantic](../../libraries/pydantic/overview.ru.md): страница без заголовка или с пустой ценой — повод для предупреждения), сохраняют в базу ([модуль 20](../../modules/20-databases/basics.ru.md)) и сравнивают с предыдущим обходом, чтобы находить изменения. Сохранять лучше порциями по мере получения, а не всё в конце: тогда падение на тысячной странице не стоит потери предыдущих девятисот девяноста девяти.

Отдельный вопрос — повторные запуски. Если обход прерван, повторять его целиком расточительно и невежливо к сайту. Помните адреса, уже обработанные успешно, и пропускайте их; для страниц, на которые ведут ссылки друг на друга, ведите множество посещённых адресов, чтобы не ходить по кругу. Эти приёмы — следующий уровень рецепта, а базовая схема остаётся прежней: ограниченный параллелизм, повторы временных сбоев и локализация ошибок.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| десятки и сотни страниц, ожидание сети | `asyncio` + `AsyncClient` | одновременные запросы в одном потоке |
| единицы страниц, разовый запуск | обычный `httpx.Client` в цикле | проще кода |
| тысячи страниц, очередь, повторы, хранение | Scrapy | готовый обходчик с планировщиком |
| данные доступны через API | [httpx](../../libraries/httpx/overview.ru.md) + JSON | стабильнее и разрешено |
| страница строится JavaScript | браузерная автоматизация | в HTML нет данных |
| тяжёлый разбор документов на процессоре | процессы ([модуль 15](../../modules/15-concurrency/basics.ru.md)) | асинхронность процессор не ускоряет |

Сравнение: в C# аналог — `HttpClient` с `Task.WhenAll` и `SemaphoreSlim`; в JavaScript — `Promise.all` с пулом. Конструкции те же: запустить набор задач и ограничить параллелизм счётчиком.

## Попробуйте сами

1. Запустите `crawl(paths, limit=10)`. Сколько запросов окажется одновременно в работе?
2. Уменьшите число попыток до двух. Что станет с `/flaky`?
3. Что произойдёт, если убрать `try/except` вокруг `get_html` в функции `one`?
4. Почему здесь нельзя заменить `await client.get(...)` на `requests.get(...)`?

<details>
<summary>Ответы</summary>

1. Пять: все адреса стартуют сразу (`max_active == 5`), семафор больше не сдерживает.
2. Итог `error 503`: после второй неудачной попытки `tenacity` пробрасывает исходное исключение (`reraise=True`), а `one` записывает код ошибки.
3. Исключение `HTTPStatusError` от `/missing` выйдет из `gather` и прервёт весь обход: остальные результаты будут потеряны.
4. `requests.get` блокирует поток и цикл событий: запросы выстроились бы в очередь, и параллельности не было бы.

</details>

## Итоги

- Ожидание сети — повод для асинхронности: `gather` запускает запросы одновременно, общее время близко к самому долгому.
- Один `AsyncClient` на весь обход; блокирующий код в корутинах недопустим.
- Параллелизм ограничивают семафором: это вопрос вежливости и защиты от блокировки.
- Временные сбои повторяет tenacity, постоянные (4xx) записываются как результат-ошибка.
- Ошибка одной страницы не должна ронять обход; сборщик проверяют на подставном сервере без сети.

**Дальше:** [производственный уровень](advanced.ru.md) добавляет паузы между запросами, дедупликацию адресов и сохранение результатов.

## Связанные материалы

- [Production](advanced.ru.md)
- [httpx](../../libraries/httpx/overview.ru.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md)

## Источники

- [asyncio: gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: MockTransport](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Beautiful Soup: документация](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
