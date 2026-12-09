---
title: "HTTP: экспертная теория"
lang: ru
track: networks
kind: module
doc: expert
slug: 05-http
part: 3
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

HTTP разделён на два слоя. **Семантика** (методы, статусы, заголовки) описана в RFC 9110 и общая для всех версий. **Формат передачи** зависит от версии: в HTTP/1.1 (RFC 9112) это текст, в HTTP/2 — бинарные кадры в одном соединении, в HTTP/3 — кадры поверх QUIC. Приложение, написанное против семантики, версию не замечает.

Разбор сообщения HTTP/1.1 устроен так: читается строка запроса, затем заголовки до пустой строки, затем тело, длина которого определяется по строгим правилам: сначала `Transfer-Encoding: chunked`, иначе `Content-Length`, иначе у запроса тела нет, а у ответа тело длится до закрытия соединения.

```mermaid
sequenceDiagram
    participant C as Клиент
    participant P as Кеш или прокси
    participant S as Сервер
    C->>P: GET /app.js
    P->>S: GET /app.js
    S-->>P: 200, ETag "v1", max-age=60
    P-->>C: 200 (в кеше на 60 с)
    C->>P: GET /app.js (спустя 90 с, If-None-Match "v1")
    P->>S: GET /app.js, If-None-Match "v1"
    S-->>P: 304 Not Modified
    P-->>C: 200 из кеша (обновлён)
```

## Справочник

### Версии протокола

| Версия | Транспорт | Формат | Особенности |
|---|---|---|---|
| HTTP/1.0 | TCP | текст | соединение на запрос по умолчанию |
| HTTP/1.1 | TCP | текст | keep-alive, chunked, обязательный `Host`, конвейеризация (на практике почти не используется) |
| HTTP/2 | TCP + TLS | бинарные кадры | мультиплексирование потоков, сжатие заголовков (HPACK) |
| HTTP/3 | QUIC (UDP) | бинарные кадры | нет блокировки очереди на уровне транспорта, быстрое установление соединения |

Подробно HTTP/2 и HTTP/3 разбираются в отдельном модуле трека.

### Методы и свойства

| Метод | Безопасный | Идемпотентный | Тело запроса | Кешируется |
|---|---|---|---|---|
| GET | да | да | не принято | да |
| HEAD | да | да | нет | да |
| POST | нет | нет | да | редко |
| PUT | нет | да | да | нет |
| DELETE | нет | да | допустимо, но нестандартно | нет |
| PATCH | нет | нет | да | нет |
| OPTIONS | да | да | редко | нет |
| TRACE | да | да | нет | нет |
| CONNECT | нет | нет | нет | нет |

`CONNECT` открывает туннель через прокси (для HTTPS через прокси); `TRACE` обычно отключают.

### Дополнительные коды статуса

| Код | Название | Смысл |
|---|---|---|
| 100 | Continue | можно слать тело (при `Expect: 100-continue`) |
| 101 | Switching Protocols | переход на другой протокол, например WebSocket |
| 202 | Accepted | принято, обработка позже |
| 206 | Partial Content | часть ресурса по `Range` |
| 307 / 308 | Temporary / Permanent Redirect | перенаправление с сохранением метода |
| 405 | Method Not Allowed | метод не поддерживается ресурсом (`Allow` перечисляет разрешённые) |
| 409 | Conflict | конфликт состояния ресурса |
| 410 | Gone | ресурс удалён навсегда |
| 412 | Precondition Failed | не выполнено условие (`If-Match`) |
| 413 | Content Too Large | тело слишком велико |
| 415 | Unsupported Media Type | неподдерживаемый `Content-Type` |
| 422 | Unprocessable Content | синтаксис верен, содержимое не принято |
| 502 | Bad Gateway | шлюз получил плохой ответ от вышестоящего сервера |
| 504 | Gateway Timeout | вышестоящий сервер не ответил вовремя |

### Группы заголовков

| Группа | Заголовки |
|---|---|
| Тело | `Content-Type`, `Content-Length`, `Content-Encoding`, `Content-Language` |
| Согласование | `Accept`, `Accept-Encoding`, `Accept-Language` |
| Кеширование | `Cache-Control`, `ETag`, `Last-Modified`, `Expires`, `Age`, `Vary` |
| Условия | `If-None-Match`, `If-Match`, `If-Modified-Since`, `If-Range` |
| Безопасность | `Authorization`, `Strict-Transport-Security`, `Content-Security-Policy` |
| Прокси | `Via`, `X-Forwarded-For`, `Forwarded` |
| Состояние | `Cookie`, `Set-Cookie` |

### Ограничения

HTTP не задаёт максимальную длину URL или заголовков: пределы устанавливают реализации (серверы часто ограничивают строку запроса и все заголовки порядка нескольких килобайт). RFC 9110 рекомендует поддерживать строки запроса не короче 8000 октетов.

## Подвохи

### Повторяющиеся заголовки склеиваются, но `Set-Cookie` нельзя

Несколько заголовков с одним именем эквивалентны одному со значениями через запятую. Исключение — `Set-Cookie`: значение может содержать запятую (в дате `Expires`), поэтому читать его надо по одному:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        self.send_response(200)
        self.send_header("Set-Cookie", "a=1")
        self.send_header("Set-Cookie", "b=2")
        self.send_header("Content-Length", "0")
        self.end_headers()

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/")
r = c.getresponse()
print(r.getheader("set-cookie"))          # repeated headers are folded with ", "
print(r.headers.get_all("Set-Cookie"))    # but cookies must be read one by one
server.shutdown()
```

```text
a=1, b=2
['a=1', 'b=2']
```

### `Content-Length` считает байты, а не символы

```python
from urllib.parse import quote, quote_plus, urlencode

text = "привет"
print(len(text), len(text.encode("utf-8")))           # Content-Length counts bytes, not characters
print(quote("a b/c"), quote_plus("a b/c"))             # space: %20 in a path, + in a form
print(urlencode({"q": "dns ttl", "lang": "ru"}))
print(quote("привет"))
```

```text
6 12
a%20b/c a+b%2Fc
q=dns+ttl&lang=ru
%D0%BF%D1%80%D0%B8%D0%B2%D0%B5%D1%82
```

Шесть символов кириллицы — двенадцать байт в UTF-8. Если указать длину в символах, тело будет обрезано или соединение зависнет. Пробел в пути кодируется как `%20`, а в теле формы — как `+`; символ `/` кодируется только в `quote_plus`.

### Лишние байты после тела остаются на соединении

Сервер читает тело ровно по заявленной длине; остаток он воспримет как начало следующего запроса:

```python
import socket
import threading

received = []


def server(listener):
    conn, _ = listener.accept()
    conn.settimeout(1)
    data = b""
    try:
        while chunk := conn.recv(4096):
            data += chunk
    except socket.timeout:
        pass
    received.append(data)
    conn.close()


listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
t = threading.Thread(target=server, args=(listener,))
t.start()
c = socket.create_connection(listener.getsockname())
# Content-Length says 3 bytes, but we send 5: the server reads the body by the declared length
c.sendall(b"POST / HTTP/1.1\r\nHost: x\r\nContent-Length: 3\r\n\r\nabcde")
c.close()
t.join()
head, _, rest = received[0].partition(b"\r\n\r\n")
declared = int(head.split(b"Content-Length: ")[1].split(b"\r\n")[0])
print("body per Content-Length:", rest[:declared], "leftover on the connection:", rest[declared:])
```

```text
body per Content-Length: b'abc' leftover on the connection: b'de'
```

На расхождении в трактовке длины между фронтовым прокси и сервером основана атака **request smuggling**: когда `Content-Length` и `Transfer-Encoding` указаны одновременно, звенья цепочки разбирают границы запросов по-разному. Современные серверы отклоняют такие сообщения, а прокси нормализуют их.

### Прочее

- `301` кешируется браузером надолго: ошибочное постоянное перенаправление трудно «откатить».
- Ответ `200` с телом `{"error": ...}` ломает кеши, мониторинг и клиентов, ориентирующихся на статус.
- `Vary: Origin` обязателен, когда `Access-Control-Allow-Origin` зависит от источника, иначе общий кеш отдаст чужой заголовок.
- Прокси и балансировщики обрывают простаивающие соединения раньше, чем клиент считает их живыми: запрос по такому соединению завершится ошибкой, и его нужно повторить на новом (поэтому важна идемпотентность).

## Компромиссы и альтернативы

- **REST поверх HTTP против RPC** (gRPC и др.): HTTP универсален, кешируется и отлаживается просто; RPC даёт строгие контракты и бинарную эффективность.
- **Опрос против Server-Sent Events и WebSocket**: опрос прост, но тратит запросы; SSE и WebSocket держат соединение для событий (отдельный модуль).
- **Длинный `max-age` против быстрого обновления**: версионирование имён файлов даёт и то и другое.
- **Куки против токенов в заголовке**: куки отправляются браузером автоматически (нужна защита от CSRF), токены в `Authorization` подставляет код.

## Вопросы с собеседований

**1. Чем отличается безопасный метод от идемпотентного?**

<details><summary>Ответ</summary>

Безопасный не меняет состояние сервера (`GET`, `HEAD`, `OPTIONS`). Идемпотентный при повторе даёт то же состояние, что после первого вызова (`PUT`, `DELETE` и все безопасные). `POST` — ни то ни другое.

</details>

**2. Чем `PUT` отличается от `POST`?**

<details><summary>Ответ</summary>

`PUT` заменяет ресурс по известному адресу и идемпотентен. `POST` создаёт новый ресурс или запускает действие; повтор может дать дубликат.

</details>

**3. Чем `401` отличается от `403`?**

<details><summary>Ответ</summary>

`401` — клиент не аутентифицирован (нет или неверные учётные данные). `403` — сервер знает, кто это, но доступ запрещён.

</details>

**4. Как работает условный запрос и что экономит `304`?**

<details><summary>Ответ</summary>

Клиент отправляет `If-None-Match` с сохранённым `ETag`. Если версия не изменилась, сервер возвращает `304` без тела: клиент использует свою копию, а трафик сокращается до заголовков.

</details>

**5. Чем `no-cache` отличается от `no-store`?**

<details><summary>Ответ</summary>

`no-cache` разрешает хранить ответ, но требует проверки на сервере перед использованием. `no-store` запрещает сохранять ответ вообще.

</details>

**6. Что такое keep-alive и зачем он нужен?**

<details><summary>Ответ</summary>

Повторное использование одного TCP-соединения для многих запросов: не тратится время на рукопожатие (и TLS), меньше нагрузка на сервер. В HTTP/1.1 включён по умолчанию.

</details>

**7. Как клиент узнаёт конец тела ответа?**

<details><summary>Ответ</summary>

По `Transfer-Encoding: chunked` (нулевой кусок), иначе по `Content-Length`, иначе — по закрытию соединения.

</details>

**8. (С подвохом) Почему `POST` после `302` превращается в `GET` и как этого избежать?**

<details><summary>Ответ</summary>

Исторически клиенты так делали для `301` и `302`, и это закреплено на практике. Чтобы сохранить метод и тело, сервер отвечает `307` (временно) или `308` (постоянно).

</details>

**9. Что такое preflight в CORS и когда он нужен?**

<details><summary>Ответ</summary>

Предварительный запрос `OPTIONS`, которым браузер выясняет, разрешены ли метод и заголовки. Нужен для «непростых» запросов: методов кроме `GET`, `HEAD`, `POST`, нестандартных заголовков, некоторых типов содержимого.

</details>

**10. (С подвохом) Защищает ли CORS сервер от чужих запросов?**

<details><summary>Ответ</summary>

Нет. CORS — правило браузера, защищающее пользователя: оно ограничивает чтение ответа страницей с чужого источника. Любой не-браузерный клиент (`curl`, скрипт) шлёт запросы независимо от CORS.

</details>

**11. Зачем нужны `HttpOnly`, `Secure` и `SameSite` у cookie?**

<details><summary>Ответ</summary>

`HttpOnly` скрывает cookie от JavaScript (защита от кражи через XSS), `Secure` разрешает отправку только по HTTPS, `SameSite` ограничивает отправку с чужих сайтов (защита от CSRF).

</details>

**12. Как безопасно повторить `POST` после таймаута?**

<details><summary>Ответ</summary>

Клиент добавляет уникальный ключ идемпотентности (например, заголовок `Idempotency-Key`), а сервер запоминает результат по этому ключу и при повторе возвращает его, не создавая дубликат.

</details>

**13. Что такое `Vary` и когда он нужен?**

<details><summary>Ответ</summary>

Перечисляет заголовки запроса, от которых зависит ответ (`Accept-Encoding`, `Origin`). Кеш хранит отдельные версии для разных значений и не отдаёт их друг другу.

</details>

## Шпаргалка

- Безопасные: GET, HEAD, OPTIONS. Идемпотентные: они же плюс PUT и DELETE.
- 2xx успех, 3xx редирект, 4xx вина клиента, 5xx вина сервера.
- 301/302 могут сменить метод на GET; 307/308 сохраняют.
- `no-cache` = проверяй, `no-store` = не храни.
- Конец тела: chunked, `Content-Length` или закрытие соединения.
- `Set-Cookie` читают по одному значению.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)
- [Криптография](../../../cryptography/overview.ru.md): основа TLS и подписей токенов

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
