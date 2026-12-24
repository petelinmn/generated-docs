---
title: "httpx: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-24
---

# httpx: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md), [09 · Аннотации типов](../../modules/09-type-hints/basics.ru.md) · **Время:** ~1,5 ч

## О чём эта библиотека

Сервис заказов из [модуля о FastAPI](../../modules/19-web-fastapi/basics.ru.md) принимает запросы. Но сам он тоже обращается к чужим сервисам: платёжному шлюзу, службе доставки, внешнему каталогу. Для таких обращений нужен HTTP-клиент: библиотека, которая формирует запрос, отправляет его по сети и разбирает ответ. Стандартный `urllib` для этого неудобен, популярный `requests` не умеет `async`. `httpx` решает обе проблемы: тот же понятный интерфейс, синхронный и асинхронный режимы, тайм-ауты по умолчанию.

К концу материала читатель умеет:

- отправлять `GET`/`POST` с параметрами, JSON и заголовками;
- различать ошибки сети, тайм-ауты и ответы с кодом 4xx/5xx;
- настраивать общий клиент: адрес сервера, авторизацию, тайм-ауты;
- проверять код без сети с помощью `MockTransport`.

## Как работает HTTP-клиент

Аналогия: курьер. Вы даёте ему адрес и содержимое посылки (метод, путь, тело), он едет, ждёт у двери и возвращает ответ с пометкой о результате (код состояния). Курьер может не доехать (сеть недоступна), ждать слишком долго (тайм-аут) или привезти отказ (404, 503). Клиент должен по-разному реагировать на эти случаи.

```mermaid
flowchart LR
    A["client.get(...)"] --> B{"Соединение установлено?"}
    B -->|нет| C["TransportError / ConnectError"]
    B -->|да| D{"Ответ вовремя?"}
    D -->|нет| E["TimeoutException"]
    D -->|да| F["Response: код + тело"]
    F -->|"raise_for_status()"| G{"Код 4xx/5xx?"}
    G -->|да| H["HTTPStatusError"]
    G -->|нет| I["r.json()"]
```

Новые термины:

- **HTTP-клиент** — программа или библиотека, которая отправляет запросы серверу и получает ответы.
- **Код состояния** — число в ответе: 2xx успех, 3xx перенаправление, 4xx ошибка клиента, 5xx ошибка сервера.
- **Тайм-аут** — предельное время ожидания одной стадии запроса.
- **Транспорт** — слой, который реально передаёт запрос; `MockTransport` подменяет сеть функцией для тестов.
- **Повтор (retry)** — повторная отправка запроса после временной ошибки.

Установка: `pip install httpx`. Чтобы примеры работали без сети, «сервер» заменён функцией через `MockTransport`. Примеры запускались на Python 3.15.2, httpx 0.29:

`fake.py`:

```python
import json

import httpx


def fake_api(request: httpx.Request) -> httpx.Response:
    """A stand-in for a real server: the examples run without the network."""
    if request.url.path == "/users/1":
        return httpx.Response(200, json={"id": 1, "name": "Ann"})
    if request.url.path == "/search":
        return httpx.Response(200, json={"q": request.url.params.get("q"), "page": request.url.params.get("page")})
    if request.url.path == "/echo":
        return httpx.Response(201, json={"got": json.loads(request.content), "auth": request.headers.get("authorization")})
    return httpx.Response(404, json={"error": "not found"})


transport = httpx.MockTransport(fake_api)
```

## Первые запросы

```python
import httpx

from fake import transport

with httpx.Client(base_url="https://api.example.com", transport=transport) as client:
    r = client.get("/users/1")
    print(r.status_code, r.headers["content-type"], r.json())
    r = client.get("/search", params={"q": "python", "page": 2})
    print(r.url, r.json())
    r = client.post("/echo", json={"title": "hi"}, headers={"Authorization": "Bearer t0ken"})
    print(r.status_code, r.json())
```

```text
200 application/json {'id': 1, 'name': 'Ann'}
https://api.example.com/search?q=python&page=2 {'q': 'python', 'page': '2'}
201 {'got': {'title': 'hi'}, 'auth': 'Bearer t0ken'}
```

- `params=` — строка запроса, `json=` — тело JSON с нужным заголовком, `data=` — форма, `files=` — загрузка файлов, `headers=` — заголовки.
- `r.status_code`, `r.headers`, `r.text`, `r.content` (байты), `r.json()`, `r.url`.
- `httpx.get(...)` тоже есть, но в программах используют `Client`: он переиспользует соединения и хранит общие настройки (`base_url`, заголовки, авторизация).

## Ошибки

```python
import httpx

from fake import transport

with httpx.Client(base_url="https://api.example.com", transport=transport) as client:
    r = client.get("/missing")
    print(r.status_code, r.is_success, r.is_client_error)
    try:
        r.raise_for_status()
    except httpx.HTTPStatusError as e:
        print(type(e).__name__, e.response.status_code, e.request.url)


def offline(request: httpx.Request) -> httpx.Response:
    raise httpx.ConnectError("connection refused", request=request)


with httpx.Client(transport=httpx.MockTransport(offline)) as client:
    try:
        client.get("https://down.example.com")
    except httpx.RequestError as e:
        print(type(e).__name__, e.request.url)
print(issubclass(httpx.HTTPStatusError, httpx.HTTPError), issubclass(httpx.ConnectError, httpx.TransportError))
```

```text
404 False True
HTTPStatusError 404 https://api.example.com/missing
ConnectError https://down.example.com
True True
```

| Исключение | Когда |
|---|---|
| `HTTPStatusError` | `raise_for_status()` при 4xx/5xx |
| `ConnectError`, `ReadError` | сетевой сбой (`TransportError`) |
| `TimeoutException` (`ConnectTimeout`, `ReadTimeout`…) | превышен тайм-аут |
| `RequestError` | база для ошибок при отправке |
| `HTTPError` | общий предок всех выше |

## Тайм-ауты

```python
import httpx

print(httpx.Client().timeout)                         # 5 seconds by default
t = httpx.Timeout(10.0, connect=3.0)
print(t)
```

```text
Timeout(timeout=5.0)
Timeout(connect=3.0, read=10.0, write=10.0, pool=10.0)
```

У каждой фазы (подключение, чтение, запись, ожидание соединения из пула) по умолчанию 5 секунд. Без тайм-аута «зависший» сервер остановит программу навсегда.

## Сценарий: клиент службы заказов

Внешний сервис заказов иногда отвечает `503` (перегружен). Клиент должен: передавать токен, ограничивать ожидание, считать `404` обычным исходом («заказа нет»), повторять запрос при `5xx` и сдаваться после заданного числа попыток. Для демонстрации «сервер» — функция, первые два вызова которой отдают `503`.

```python
import httpx

calls = {"n": 0}


def fake_api(request: httpx.Request) -> httpx.Response:
    calls["n"] += 1
    if request.url.path == "/orders/1":
        if calls["n"] < 3:                       # first two calls fail, like a flaky server
            return httpx.Response(503, json={"error": "busy"})
        return httpx.Response(200, json={"id": 1, "status": "paid"})
    if request.url.path == "/orders/2":
        return httpx.Response(404, json={"error": "not found"})
    return httpx.Response(500)


class ShopClient:
    def __init__(self, transport: httpx.BaseTransport, token: str) -> None:
        self._client = httpx.Client(
            base_url="https://shop.example.com",
            headers={"Authorization": f"Bearer {token}"},
            timeout=httpx.Timeout(10.0, connect=3.0),
            transport=transport,
        )

    def get_order(self, order_id: int, attempts: int = 3) -> dict | None:
        for attempt in range(1, attempts + 1):
            try:
                r = self._client.get(f"/orders/{order_id}")
                r.raise_for_status()
                return r.json()
            except httpx.HTTPStatusError as e:
                code = e.response.status_code
                if code == 404:
                    return None                  # a normal "no such order" outcome
                if code < 500 or attempt == attempts:
                    raise
                print(f"attempt {attempt}: server said {code}, retrying")
            except httpx.TransportError:
                if attempt == attempts:
                    raise
        return None

    def close(self) -> None:
        self._client.close()


shop = ShopClient(httpx.MockTransport(fake_api), token="t0ken")
print(shop.get_order(1))
print(shop.get_order(2))
calls["n"] = 0
try:
    shop.get_order(1, attempts=2)
except httpx.HTTPStatusError as e:
    print("gave up:", e.response.status_code)
shop.close()
```

```text
attempt 1: server said 503, retrying
attempt 2: server said 503, retrying
{'id': 1, 'status': 'paid'}
None
attempt 1: server said 503, retrying
gave up: 503
```

### Разбор

- Первая попытка получила `503`, вторая тоже, третья — `200`: клиент вывел два сообщения о повторе и вернул словарь заказа. Вызывающий код о сбоях не узнал.
- Заказ `2` — это `404`: исключение `HTTPStatusError` перехвачено, метод вернул `None`. «Нет такого заказа» — штатный результат, а не авария.
- Во втором вызове с `attempts=2` сервер снова отвечает `503` дважды: после последней попытки исключение пробрасывается (`raise`), и снаружи видно `gave up: 503`. Повторы без предела заменили бы сбой бесконечным ожиданием.
- Ошибки `4xx` кроме `404` не повторяются (`code < 500`): запрос, отвергнутый как неверный, при повторе даст тот же результат.
- Общие настройки (адрес, токен, тайм-аут) заданы один раз в конструкторе `Client`: вызывающему коду достаточно `get_order(1)`.
- В реальном коде между попытками добавляют паузу с нарастанием; готовое решение — библиотека [tenacity](../tenacity/overview.ru.md).

## Почему `Client`, а не `httpx.get`

Функция `httpx.get(url)` создаёт соединение, делает один запрос и закрывает его. Для разового скрипта этого достаточно. Но для сервиса, который делает сотни запросов, каждое новое соединение стоит времени: рукопожатие TCP и TLS занимает больше, чем сам запрос. `Client` держит пул соединений и переиспользует их, а также хранит общие настройки: базовый адрес, заголовки, авторизацию, тайм-ауты и куки. Поэтому правило простое: один `Client` на всё время жизни программы или обработки, закрытие через `with` или `close()`.

Второй вопрос — что считать ошибкой. По умолчанию `httpx` **не** бросает исключение на ответ `404` или `503`: это корректный HTTP-ответ, и решать, что с ним делать, должен код. Метод `raise_for_status()` превращает 4xx/5xx в `HTTPStatusError`, когда нужно. Сетевые сбои и тайм-ауты приходят исключениями сразу, потому что ответа нет вовсе. Две ветки (`HTTPStatusError` и `TransportError`) в сценарии отражают эту разницу.

Третий вопрос — перенаправления. Клиент не следует за ними автоматически (в отличие от `requests`): ответ `301` приходит как есть, пока не указан `follow_redirects=True`. Это защищает от неожиданных переходов на другие адреса, но требует включить флаг, когда он нужен.

## Тайм-ауты, повторы и идемпотентность

Тайм-аут нужен всегда: без него зависший сервер остановит вызывающий поток навсегда. В `httpx` по умолчанию на каждую стадию (соединение, чтение, запись, ожидание свободного соединения из пула) отводится по 5 секунд; значения меняют через `httpx.Timeout`, как в сценарии. Для быстрых внутренних сервисов тайм-аут уменьшают, для тяжёлых отчётов увеличивают, но никогда не отключают.

Повторять можно не любой запрос. `GET`, `PUT` и `DELETE` по определению идемпотентны: повтор даёт то же состояние, и клиент может безопасно отправить их заново. `POST` создаёт новый ресурс, и повтор после тайм-аута рискует создать дубликат: сервер мог обработать первый запрос, а ответ потерялся. Поэтому для `POST` с повторами используют ключ идемпотентности (заголовок, по которому сервер распознаёт повтор) или повторяют только ошибки соединения, когда запрос заведомо не дошёл.

Наконец, ответ внешнего сервиса — недоверенные данные. Проверяйте структуру ответа теми же моделями Pydantic ([библиотека pydantic](../pydantic/overview.ru.md)), а не обращайтесь к ключам словаря вслепую: тогда изменение формата на стороне сервиса приводит к понятной ошибке проверки, а не к `KeyError` в глубине программы.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| сервис вызывает другие сервисы | `httpx.Client` | пул соединений, тайм-ауты, общие настройки |
| много параллельных запросов | `httpx.AsyncClient` ([модуль 14](../../modules/14-asyncio/basics.ru.md)) | ожидание сети не блокирует остальное |
| разовый запрос в скрипте | `httpx.get` | проще, без настройки |
| код уже написан на `requests`, async не нужен | `requests` | менять нечего |
| скачивание страниц и разбор HTML | httpx + [BeautifulSoup](../beautifulsoup/overview.ru.md) | клиент получает, парсер разбирает |
| нестабильный сервер | httpx + повторы ([tenacity](../tenacity/overview.ru.md)) | временные ошибки не ломают работу |
| тесты без сети | `MockTransport` | быстрые и детерминированные |

Сравнение: в .NET аналог — `HttpClient` с `IHttpClientFactory` ([ASP.NET Core](../../../aspnet-core/overview.ru.md)); и там, и здесь клиент создаётся один раз и переиспользуется, а повторы выносятся в отдельный слой.

## Попробуйте сами

1. Запросите через клиент с `MockTransport`, который отвечает `301` с заголовком `location: /new`, адрес `/old`. Какой код придёт? Что изменится при `follow_redirects=True`?
2. Закройте клиент и сделайте запрос. Что произойдёт?
3. Вызовите `r.json()` у ответа с обычным текстом. Какое исключение?
4. Почему `404` в сценарии возвращает `None`, а `503` пробрасывается?

<details>
<summary>Ответы</summary>

1. Придёт `301` и заголовок `location: /new`. С `follow_redirects=True` клиент перейдёт на `/new`, вернёт `200` с телом `new page`, а в `r.history` будет один элемент.
2. `RuntimeError: Cannot send a request, as the client has been closed.`
3. `JSONDecodeError`: тело не является JSON; ответ нужно проверять до разбора.
4. `404` означает «ресурса нет» — это ответ на вопрос клиента и штатный результат. `503` — сбой, который вызывающий код должен увидеть, когда повторы закончились: скрыть его значило бы выдать ошибку за пустой результат.

</details>

## Частые ошибки

- `httpx.get` в цикле вместо одного `Client`.
- Не вызывать `raise_for_status()` и разбирать JSON ошибки как успех.
- Ожидать автоматического перехода по редиректу (нужен `follow_redirects=True`).
- `Client` без `with` и без `close()` — утечка соединений.

## Итоги

- `httpx` — HTTP-клиент с синхронным и асинхронным интерфейсами; `params=`, `json=`, `headers=` формируют запрос.
- Один `Client` на программу: пул соединений и общие настройки (адрес, токен, тайм-ауты).
- Коды 4xx/5xx не исключения, пока не вызван `raise_for_status()`; сетевые сбои и тайм-ауты — исключения сразу.
- Перенаправления нужно включать явно, тайм-аут по умолчанию — 5 секунд.
- `MockTransport` позволяет тестировать код без сети.

**Дальше:** [продвинутый уровень](advanced.ru.md) показывает `AsyncClient`, потоковую загрузку и хуки, а библиотека [tenacity](../tenacity/overview.ru.md) выносит повторы из кода клиента.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): async, потоки, хуки, тесты

## Источники

- [HTTPX: Quickstart](https://www.python-httpx.org/quickstart/)
- [HTTPX: Clients](https://www.python-httpx.org/advanced/clients/)
- [HTTPX: Exceptions](https://www.python-httpx.org/exceptions/)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
