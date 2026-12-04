---
title: "httpx: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# httpx: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, httpx 0.29, httpx2 2.18.

## Справочник

| Параметр `Client` | По умолчанию | Назначение |
|---|---|---|
| `base_url` | — | префикс относительных путей |
| `headers`, `params`, `cookies` | — | общие для всех запросов |
| `auth` | — | `(user, pass)` или `httpx.Auth` |
| `timeout` | `Timeout(5.0)` | тайм-ауты фаз |
| `limits` | `max_connections=100`, `max_keepalive_connections=20` | пул |
| `follow_redirects` | `False` | переходы по 3xx |
| `http2` | `False` | нужен extra `httpx[http2]` |
| `verify`, `cert` | проверка TLS включена | сертификаты |
| `transport` | сетевой | `MockTransport`, `ASGITransport`, `WSGITransport`, `HTTPTransport(retries=…)` |
| `event_hooks` | — | `request`/`response` |

```python
import httpx

limits = httpx.Limits(max_connections=50, max_keepalive_connections=10)
print(limits)
print(httpx.Client().follow_redirects)
```

```text
Limits(max_connections=50, max_keepalive_connections=10, keepalive_expiry=5.0)
False
```

## Внутреннее устройство

- Сетевой слой — библиотека httpcore: пул соединений, keep-alive, HTTP/1.1 и HTTP/2; асинхронный код работает через anyio (asyncio или trio).
- **Транспорт** — единственное место, где происходит ввод-вывод; всё остальное (заголовки, cookies, auth, редиректы) — над ним. Поэтому подмена транспорта даёт полноценные тесты.
- `HTTPTransport(retries=n)` повторяет только неудачные **подключения**, а не ответы 5xx.

## httpx2

```python
import httpx
import httpx2

print(httpx2.Client is httpx.Client, issubclass(httpx2.HTTPStatusError, httpx.HTTPError))
with httpx2.Client(transport=httpx2.MockTransport(lambda r: httpx2.Response(200, json={"ok": 1}))) as c:
    print(c.get("https://x").json())
```

```text
False False
{'ok': 1}
```

В 2026 году Pydantic взял на себя поддержку форка httpx 0.28.1 под именем **httpx2**: публичный API тот же, импорт — `import httpx2` (или `import httpx2 as httpx`). Отличия: Python 3.11+, проверка TLS по хранилищу сертификатов ОС (`truststore`), встроенные SSE и WebSocket. Пакеты могут стоять рядом, но их классы **разные**: `except httpx.HTTPError` не поймает ошибку httpx2. Starlette 1.10 советует httpx2 для `TestClient` ([19 · FastAPI](../../modules/19-web-fastapi/basics.ru.md)).

## Подвохи

- **Редиректы**: `r.status_code == 301` и пустое тело — включите `follow_redirects=True`.
- **Клиент на запрос** в веб-сервисе — новые TLS-рукопожатия на каждый вызов; держите один клиент.
- **`timeout=None`** — запрос может висеть бесконечно.
- **Смешивание httpx и httpx2** — разные классы исключений и клиентов.
- **Чтение тела после `stream`** без `read()` — `ResponseNotRead`.

## Компромиссы и альтернативы

- **requests**: стабилен и вездесущ, но только синхронный.
- **aiohttp**: быстрее под большой асинхронной нагрузкой, свой API, есть сервер.
- **httpx2**: продолжение httpx от Pydantic; для новых проектов разумный выбор при Python 3.11+.
- **urllib.request**: без зависимостей, но неудобен.

## Вопросы с собеседований

<details><summary>1. Чем httpx отличается от requests?</summary>

Тот же стиль API, плюс асинхронный клиент `AsyncClient`, HTTP/2 (extra `http2`), строгие тайм-ауты по умолчанию, транспорты для тестов (`MockTransport`, `ASGITransport`). Перенаправления по умолчанию не выполняются.

→ [basics](basics.ru.md#первые-запросы)

</details>

<details><summary>2. Зачем `Client`, а не `httpx.get`?</summary>

Клиент переиспользует соединения (пул, keep-alive), хранит общие `base_url`, заголовки, авторизацию, тайм-ауты. Функции верхнего уровня создают соединение на каждый вызов.

→ [basics](basics.ru.md#первые-запросы)

</details>

<details><summary>3. Какой тайм-аут по умолчанию?</summary>

5 секунд на каждую фазу (connect, read, write, pool). `timeout=None` отключает — почти никогда не нужно.

→ [basics](basics.ru.md#тайм-ауты)

</details>

<details><summary>4. Поднимает ли httpx исключение на 404?</summary>

Нет: ответ возвращается; ошибкой его делает `raise_for_status()` → `HTTPStatusError`. Сетевые сбои — `RequestError` (`ConnectError`, `TimeoutException`).

→ [basics](basics.ru.md#ошибки)

</details>

<details><summary>5. Как ограничить число параллельных запросов?</summary>

`asyncio.Semaphore` вокруг запроса и/или `httpx.Limits(max_connections=...)` у клиента.

→ [advanced](advanced.ru.md#асинхронный-клиент)

</details>

<details><summary>6. Как скачать большой файл без загрузки в память?</summary>

`client.stream(...)` и `iter_bytes()` — тело читается частями.

→ [advanced](advanced.ru.md#потоковая-загрузка)

</details>

<details><summary>7. Как тестировать код с httpx без сети?</summary>

`httpx.MockTransport(handler)` подменяет сеть функцией; для ASGI-приложений — `ASGITransport`. Есть также библиотеки respx и pytest-httpx.

→ [advanced](advanced.ru.md#тесты-без-сети)

</details>

<details><summary>8. Что такое httpx2?</summary>

Форк httpx 0.28.1 под управлением Pydantic с тем же публичным API, импортом `httpx2` и Python 3.11+; классы двух пакетов разные, поэтому `except httpx.HTTPError` не ловит ошибки httpx2.

→ [expert](expert.ru.md#httpx2)

</details>

<details><summary>9. Следует ли httpx перенаправлениям?</summary>

По умолчанию нет (`follow_redirects=False`), в отличие от requests; включается параметром клиента или запроса.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>10. Как сделать свою схему аутентификации?</summary>

Подкласс `httpx.Auth` с генератором `auth_flow`, который меняет запрос и может повторить его после ответа (например, обновить токен на 401).

→ [advanced](advanced.ru.md#аутентификация)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Рецепт: асинхронный парсер

## Источники

- [HTTPX: Resource Limits](https://www.python-httpx.org/advanced/resource-limits/)
- [HTTPX: Transports](https://www.python-httpx.org/advanced/transports/)
- [HTTPX: Requests compatibility](https://www.python-httpx.org/compatibility/)
- [HTTPX2: Migration](https://pydantic.dev/docs/httpx2/get-started/migration/)
