---
title: "Асинхронный скрейпер: масштаб и грани"
lang: ru
track: python
kind: recipe
doc: expert
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Асинхронный скрейпер: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Очередь обхода

Обход сайта растёт по мере находок: нужны очередь адресов, фиксированное число воркеров и множество уже виденных адресов.

```python
import asyncio
from urllib.parse import urljoin, urlsplit

import httpx
from bs4 import BeautifulSoup

from fakesite import STATS, make_client


async def worker(client: httpx.AsyncClient, queue: asyncio.Queue, seen: set[str], titles: dict[str, str]) -> None:
    while True:
        path = await queue.get()
        try:
            response = await client.get(path)
            if response.status_code == 200:
                soup = BeautifulSoup(response.text, "html.parser")
                titles[path] = soup.title.string if soup.title else "(no title)"
                for a in soup.find_all("a", href=True):
                    link = urlsplit(urljoin(str(response.url), a["href"])).path
                    if link not in seen:                    # the frontier never repeats a page
                        seen.add(link)
                        queue.put_nowait(link)
        finally:
            queue.task_done()


async def crawl(start: str, workers: int = 3) -> dict[str, str]:
    queue: asyncio.Queue[str] = asyncio.Queue()
    seen, titles = {start}, {}
    queue.put_nowait(start)
    async with make_client() as client:
        tasks = [asyncio.create_task(worker(client, queue, seen, titles)) for _ in range(workers)]
        await queue.join()                                  # wait until every queued page is processed
        for task in tasks:
            task.cancel()
    return titles


titles = asyncio.run(crawl("/"))
print(dict(sorted(titles.items())))
print("pages fetched:", sum(STATS["calls"].values()), "| max in flight:", STATS["max_active"])
```

```text
{'/': '(no title)', '/p1': 'Page 1', '/p2': 'Page 2', '/p4': 'Page 4'}
pages fetched: 6 | max in flight: 3
```

- `queue.join()` возвращается, когда обработаны все добавленные адреса; воркеры после этого отменяют.
- Множество `seen` не даёт обходить страницу дважды (здесь `/p2` найдена и на главной, и на `/p1`, но запрошена один раз; без `seen` обход зациклился бы на взаимных ссылках).
- `/flaky` здесь отвечает 503 — страница не попала в результат; в реальном обходе её нужно вернуть в очередь с повтором ([tenacity](../../libraries/tenacity/overview.ru.md)).
- Ограничение параллелизма даёт число воркеров (3).

Нормализуйте адреса перед `seen`: уберите якоря (`#...`), приведите регистр хоста, добавляйте/убирайте завершающий `/` единообразно, отбрасывайте параметры отслеживания.

## Ограничение частоты

```python
import asyncio


class RateLimiter:
    """Allow at most `rate` starts per second (a simple spacing limiter)."""

    def __init__(self, rate: float) -> None:
        self._interval = 1 / rate
        self._lock = asyncio.Lock()
        self._next = 0.0

    async def wait(self) -> None:
        async with self._lock:
            loop = asyncio.get_running_loop()
            now = loop.time()
            start = max(now, self._next)
            self._next = start + self._interval
        await asyncio.sleep(start - now)


async def main() -> None:
    limiter = RateLimiter(rate=50)                 # 50 requests per second -> 20 ms apart
    loop = asyncio.get_running_loop()
    started = []

    async def job() -> None:
        await limiter.wait()
        started.append(loop.time())

    begin = loop.time()
    await asyncio.gather(*(job() for _ in range(5)))
    elapsed = loop.time() - begin
    print("5 requests spread over at least 80 ms:", elapsed >= 0.08 - 0.005)


asyncio.run(main())
```

```text
5 requests spread over at least 80 ms: True
```

Параллелизм (`Semaphore`) — сколько запросов в пути; частота — сколько стартует в секунду. Быстрые ответы при небольшом параллелизме всё равно могут дать десятки запросов в секунду; для строгого темпа нужен лимитер (интервал между стартами или «ведро токенов»).

## Вежливость и право

```python
from urllib.robotparser import RobotFileParser

rules = """
User-agent: *
Disallow: /private/
Crawl-delay: 2
""".strip().splitlines()

parser = RobotFileParser()
parser.parse(rules)
print(parser.can_fetch("learn-scraper", "https://site.test/p1"))
print(parser.can_fetch("learn-scraper", "https://site.test/private/data"))
print(parser.crawl_delay("learn-scraper"))
```

```text
True
False
2
```

- Читайте `robots.txt` (`urllib.robotparser`) и уважайте `Disallow` и `Crawl-delay`.
- Укажите `User-Agent` с контактом, чтобы владелец мог с вами связаться.
- Читайте условия использования сайта; персональные данные и авторские права регулируются законом, а не возможностями библиотеки.
- Кэшируйте ответы и используйте условные запросы (`ETag`, `If-Modified-Since`), не скачивайте одно и то же.
- Если есть API или выгрузка данных — используйте их.

## Грани и подвохи

- **Блокирующий код в корутине** (`requests`, тяжёлый разбор HTML, `time.sleep`) замораживает все запросы: разбор больших страниц выносят в `asyncio.to_thread` или пул процессов.
- **Утечка задач.** Воркеры, которых не отменили, держат цикл событий; всегда отменяйте и дожидайтесь.
- **Память.** `gather` по миллиону адресов создаёт миллион корутин сразу; используйте очередь или пакеты.
- **Отмена и `finally`.** При отмене задачи вызывайте `task_done()` в `finally`, иначе `queue.join()` зависнет.
- **Кодировки и сломанный HTML.** Для разбора пользуйтесь `response.text` и явным парсером ([Beautiful Soup](../../libraries/beautifulsoup/expert.ru.md)).
- **Редиректы и относительные ссылки.** Базой для `urljoin` служит адрес *после* редиректа (`response.url`).
- **Защита сайтов.** Капчи, ограничения по IP и динамический контент не решаются «ещё одним повтором».

## Альтернативы

- **Scrapy**: фреймворк с очередью, конвейерами, расписанием, вежливостью «из коробки».
- **Playwright/Selenium**: браузер для страниц на JavaScript.
- **requests + потоки**: проще, но хуже масштабируется на тысячи соединений.
- **API сайта**: стабильнее и разрешённо.

## Вопросы с собеседований

<details><summary>1. Почему для скрейпинга берут asyncio, а не потоки?</summary>

Задача ограничена ожиданием сети, а не процессором: тысячи запросов «в полёте» на одном потоке дешевле, чем тысячи потоков; asyncio явно показывает точки ожидания.

→ [basics](basics.ru.md#задача)

</details>

<details><summary>2. Как ограничить число одновременных запросов?</summary>

`asyncio.Semaphore(N)` вокруг запроса (или ограничение `httpx.Limits`); без ограничения `gather` по тысяче адресов откроет тысячу соединений.

→ [advanced](advanced.ru.md#ограничение-параллелизма)

</details>

<details><summary>3. Какие ошибки стоит повторять?</summary>

Временные: сетевые и таймауты, `5xx`, `429` (с учётом `Retry-After`). Не повторяют `404`, `401`, `403` и ошибки разбора — повтор не поможет.

→ [advanced](advanced.ru.md#повторы)

</details>

<details><summary>4. Чем `asyncio.gather` отличается от `TaskGroup`?</summary>

`gather` по умолчанию возвращает первую ошибку, остальные задачи продолжают работу; `TaskGroup` отменяет остальные при ошибке и собирает исключения в `ExceptionGroup`. Для «одна страница не должна ронять остальные» ловят ошибки внутри задачи.

→ [advanced](advanced.ru.md#ошибки-и-taskgroup)

</details>

<details><summary>5. Зачем тайм-ауты?</summary>

Без них зависший сервер подвешивает задачу навсегда; задают общий и сетевые тайм-ауты (`httpx.Timeout`, `asyncio.timeout`).

→ [advanced](advanced.ru.md#тайм-ауты-и-заголовки)

</details>

<details><summary>6. Что такое вежливый скрейпер?</summary>

Представляется `User-Agent`, соблюдает `robots.txt` и `Crawl-delay`, ограничивает частоту, кэширует и не перегружает сайт; условия сайта и закон важнее технической возможности.

→ [expert](expert.ru.md#вежливость-и-право)

</details>

<details><summary>7. Как не обходить одну страницу дважды?</summary>

Множество увиденных адресов (frontier + `seen`), нормализация URL (без якорей, с одинаковым регистром и слэшем).

→ [expert](expert.ru.md#очередь-обхода)

</details>

<details><summary>8. Зачем очередь и воркеры?</summary>

Обход растёт по мере нахождения ссылок: очередь (`asyncio.Queue`) с фиксированным числом воркеров ограничивает параллелизм и память; `queue.join()` ждёт завершения.

→ [expert](expert.ru.md#очередь-обхода)

</details>

<details><summary>9. Чем лимит частоты отличается от лимита параллелизма?</summary>

Параллелизм — сколько запросов одновременно; частота — сколько стартует в секунду. Быстрые ответы при малом параллелизме всё равно могут превысить допустимый темп.

→ [expert](expert.ru.md#ограничение-частоты)

</details>

<details><summary>10. Когда asyncio-скрейпер не подходит?</summary>

Страница строится JavaScript'ом (нужен браузер), сайт защищён от ботов или есть API; для большого обхода — Scrapy.

→ [expert](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [15 · Конкурентность](../../modules/15-concurrency/overview.ru.md)
- [httpx](../../libraries/httpx/overview.ru.md) · [tenacity](../../libraries/tenacity/overview.ru.md)

## Источники

- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [urllib.robotparser](https://docs.python.org/3/library/urllib.robotparser.html)
- [RFC 9309: Robots Exclusion Protocol](https://www.rfc-editor.org/rfc/rfc9309)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
- [Scrapy](https://docs.scrapy.org/en/latest/)
