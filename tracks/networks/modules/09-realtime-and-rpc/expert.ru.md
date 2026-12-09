---
title: "Обмен в реальном времени и RPC: экспертная теория"
lang: ru
track: networks
kind: module
doc: expert
slug: 09-realtime-and-rpc
part: 3
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Обмен в реальном времени и RPC: экспертная теория

🌐 **Русский** · [English](expert.ru.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры подвохов используют кадры WebSocket из [основ](basics.ru.md) и функцию `varint`:

```python
import base64
import hashlib
import struct

TEXT, BINARY, CLOSE, PING, PONG = 0x1, 0x2, 0x8, 0x9, 0xA

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


def encode_frame(opcode, payload, mask_key=None, fin=True):
    head = bytearray([(0x80 if fin else 0) | opcode])
    mask_bit = 0x80 if mask_key else 0
    n = len(payload)
    if n < 126:
        head.append(mask_bit | n)
    elif n < 65536:
        head.append(mask_bit | 126)
        head += struct.pack("!H", n)
    else:
        head.append(mask_bit | 127)
        head += struct.pack("!Q", n)
    if mask_key:
        head += mask_key
        payload = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
    return bytes(head) + payload


def decode_frame(data):
    """Return (fin, opcode, payload, rest)."""
    fin, opcode = bool(data[0] & 0x80), data[0] & 0x0F
    masked, n, pos = bool(data[1] & 0x80), data[1] & 0x7F, 2
    if n == 126:
        (n,) = struct.unpack("!H", data[2:4])
        pos = 4
    elif n == 127:
        (n,) = struct.unpack("!Q", data[2:10])
        pos = 10
    key = None
    if masked:
        key, pos = data[pos:pos + 4], pos + 4
    payload = data[pos:pos + n]
    if key:
        payload = bytes(b ^ key[i % 4] for i, b in enumerate(payload))
    return fin, opcode, payload, data[pos + n:]


```

```python
import struct


def varint(n):
    out = bytearray()
    while True:
        byte = n & 0x7F
        n >>= 7
        out.append(byte | (0x80 if n else 0))
        if not n:
            return bytes(out)
```

## Под капотом

- **Зачем маска.** Маскирование клиентских кадров защищает не от подслушивания, а от атак на прозрачные прокси и кэши: оно не даёт скрипту в браузере сформировать байты, которые прокси мог бы принять за HTTP-запрос. Ключ маски случайный и передаётся в самом кадре, поэтому шифрованием это не является; для конфиденциальности нужен [TLS](../06-tls/overview.ru.md) (`wss://`).
- **Один TCP — один WebSocket (в HTTP/1.1).** После апгрейда соединение занято. Поверх [HTTP/2](../07-http2-http3/overview.ru.md) WebSocket работает через расширенный `CONNECT` (RFC 8441): один поток HTTP/2 становится каналом WebSocket.
- **Сжатие.** Расширение `permessage-deflate` (RFC 7692) сжимает сообщения, договаривается в рукопожатии заголовком `Sec-WebSocket-Extensions`; цена — память на соединение и риск атак на сжатие, если смешивать секреты и данные злоумышленника.
- **Кросс-сайтовый захват** (CSWSH): браузер при WebSocket-запросе отправляет cookie, а политика одного источника к нему не применяется; поэтому сервер должен проверять заголовок `Origin` и не полагаться только на cookie.
- **SSE в браузере.** Интерфейс `EventSource` сам переподключается и подставляет `Last-Event-ID`, но умеет только `GET` и не позволяет задать заголовки; по HTTP/1.1 число одновременных соединений к одному хосту ограничено браузером (несколько вкладок могут упереться в лимит), а на HTTP/2 потоки мультиплексируются.
- **Protocol Buffers: типы передачи.** `0` — varint, `1` — 64 бита, `2` — длина + байты (строки, вложенные сообщения, `bytes`, упакованные списки), `5` — 32 бита. Неизвестные поля декодер пропускает по типу, поэтому схема эволюционирует без поломки старых клиентов.

## Справочник

### Коды операций WebSocket

| Код | Значение | Замечания |
|---|---|---|
| `0x0` | продолжение | фрагмент ранее начатого сообщения |
| `0x1` | текст | данные обязаны быть валидным UTF-8 |
| `0x2` | бинарные данные | любые байты |
| `0x8` | закрытие | первые 2 байта — код, затем текст причины |
| `0x9` / `0xA` | ping / pong | данные до 125 байт; pong повторяет данные ping |

### Коды закрытия

| Код | Смысл |
|---|---|
| 1000 | нормальное закрытие |
| 1001 | сторона уходит (закрыта страница, перезапуск сервера) |
| 1002 | нарушение протокола |
| 1003 | неподдерживаемый тип данных |
| 1006 | соединение оборвано без кадра close (локальный признак, по сети не передаётся) |
| 1007 | данные не соответствуют типу сообщения (невалидный UTF-8) |
| 1008 | нарушена политика |
| 1009 | сообщение слишком большое |
| 1011 | внутренняя ошибка сервера |

### Поля SSE

| Поле | Назначение |
|---|---|
| `data` | данные; несколько строк склеиваются через `\n` |
| `event` | имя типа события (по умолчанию `message`) |
| `id` | идентификатор; клиент вернёт его в `Last-Event-ID` |
| `retry` | пауза перед переподключением в миллисекундах |
| `:` комментарий | игнорируется; применяют как keep-alive |

### Коды статуса gRPC

| Код | Имя | Типичный смысл |
|---|---|---|
| 0 | `OK` | успех |
| 1 | `CANCELLED` | вызов отменён клиентом |
| 2 | `UNKNOWN` | неизвестная ошибка |
| 3 | `INVALID_ARGUMENT` | неверные аргументы |
| 4 | `DEADLINE_EXCEEDED` | истёк дедлайн |
| 5 | `NOT_FOUND` | ресурс не найден |
| 6 | `ALREADY_EXISTS` | уже существует |
| 7 | `PERMISSION_DENIED` | нет прав |
| 8 | `RESOURCE_EXHAUSTED` | исчерпана квота или ресурс |
| 9 | `FAILED_PRECONDITION` | система не в том состоянии |
| 10 | `ABORTED` | конфликт (например, транзакций) |
| 11 | `OUT_OF_RANGE` | выход за допустимый диапазон |
| 12 | `UNIMPLEMENTED` | метод не реализован |
| 13 | `INTERNAL` | внутренняя ошибка |
| 14 | `UNAVAILABLE` | сервис временно недоступен (можно повторить) |
| 15 | `DATA_LOSS` | потеря или порча данных |
| 16 | `UNAUTHENTICATED` | нет аутентификации |

## Подвохи

### Немаскированный клиентский кадр

```python
# the same 5-byte text sent without a mask: servers must reject it (RFC 6455, section 5.1)
frame = encode_frame(TEXT, b"hello")
print("masked bit set:", bool(frame[1] & 0x80))

# masking is XOR with a 4-byte key, so applying it twice returns the original
key = b"\xde\xad\xbe\xef"
data = b"secret payload"
once = bytes(b ^ key[i % 4] for i, b in enumerate(data))
twice = bytes(b ^ key[i % 4] for i, b in enumerate(once))
print(once != data, twice == data)
```

```text
masked bit set: False
True True
```

Сервер, получивший немаскированный кадр от клиента, обязан закрыть соединение. Маска — XOR с ключом, поэтому повторное применение возвращает исходные данные: один и тот же код маскирует и снимает маску.

### Текстовый кадр с невалидным UTF-8

```python
# a WebSocket text frame must carry valid UTF-8; binary frames may carry anything
payload = b"caf\xe9"                # Latin-1 bytes, not UTF-8
try:
    payload.decode("utf-8")
except UnicodeDecodeError as exc:
    print("invalid text frame ->", exc.reason, "-> close with code 1007")
print(payload.decode("latin-1"))
```

```text
invalid text frame -> unexpected end of data -> close with code 1007
café
```

В текстовом кадре допустим только UTF-8; иначе получатель закрывает соединение с кодом `1007`. Для произвольных байтов используйте бинарный кадр.

### Отрицательные числа в varint

```python
# a negative int32/int64 is sent as a 64-bit two's complement number: always 10 bytes
print(len(varint(-1 & 0xFFFFFFFFFFFFFFFF)), len(varint(1)))


def zigzag(n):                      # what sint32/sint64 fields do: small magnitudes stay small
    return (n << 1) ^ (n >> 63)


print(len(varint(zigzag(-1))), zigzag(-1), zigzag(1))
```

```text
10 1
1 1 2
```

Отрицательное `int32` или `int64` занимает 10 байт (дополнительный код на 64 бита), а `sint32`/`sint64` с zigzag-кодированием держат малые по модулю числа короткими. Тип поля нужно выбирать, зная, будут ли значения отрицательными.

### Прочее

- Событие SSE без завершающей пустой строки не доставляется: обрыв посреди события теряет его целиком.
- Ответ `101` не означает, что дальше всё хорошо: прокси может оборвать «молчащее» соединение, а без heartbeat вы узнаете об этом только при отправке.
- `ping` и `close` — управляющие кадры: их данные ограничены 125 байтами и они не фрагментируются.
- Поле `id` в SSE сохраняется для следующих событий: если сервер его не присылает заново, клиент считает прежним последний полученный.
- Код `1006` никогда не передаётся по сети: это локальная пометка «оборвалось без close».
- Дедлайн в gRPC передаётся серверу и вложенным вызовам; сервер, который его игнорирует, продолжает работать впустую после ухода клиента.

## Компромиссы и альтернативы

- **WebSocket против SSE.** SSE проще, работает через обычные прокси и переподключается сам, но только от сервера к клиенту и только текст. WebSocket двунаправленный и бинарный, но переподключение, heartbeat и состояние вы пишете сами.
- **WebSocket против gRPC streaming.** gRPC даёт контракт и генерацию кода, но из браузера требует gRPC-Web и прокси; WebSocket работает в браузере напрямую.
- **REST против gRPC.** REST понятнее, проще отлаживать, лучше кэшируется; gRPC компактнее и строже по контракту.
- **Опрос против push.** Если события редкие или клиентов очень много, опрос с кэшированием на CDN иногда дешевле, чем миллион долгоживущих соединений.

## Вопросы с собеседований

**1. Чем WebSocket отличается от HTTP?**

<details><summary>Ответ</summary>

HTTP — «запрос — ответ» по инициативе клиента. WebSocket после HTTP-рукопожатия (`101 Switching Protocols`) превращает соединение в двунаправленный канал кадров, где любая сторона отправляет данные в любой момент.

</details>

**2. Как работает рукопожатие WebSocket и зачем `Sec-WebSocket-Accept`?**

<details><summary>Ответ</summary>

Клиент шлёт `Upgrade: websocket` и случайный `Sec-WebSocket-Key`. Сервер возвращает base64 от SHA-1 ключа, склеенного с константой из стандарта. Так клиент убеждается, что ответил сервер, понимающий WebSocket, а не кэш или случайный HTTP-сервер.

</details>

**3. Зачем клиент маскирует кадры?**

<details><summary>Ответ</summary>

Чтобы вредоносный скрипт не мог подобрать байты, которые прозрачный прокси примет за HTTP-запрос (отравление кэша). Это не шифрование: ключ передаётся в кадре.

</details>

**4. Чем SSE отличается от WebSocket и когда его выбрать?**

<details><summary>Ответ</summary>

SSE — односторонний текстовый поток от сервера по обычному HTTP с автоматическим переподключением и `Last-Event-ID`. Выбирают, когда клиенту нужно только слушать (уведомления, прогресс, ленты).

</details>

**5. Как SSE помогает продолжить поток после обрыва?**

<details><summary>Ответ</summary>

Сервер помечает события полем `id`, а клиент при переподключении отправляет заголовок `Last-Event-ID`; сервер продолжает с нужного места.

</details>

**6. Как проверить, что соединение WebSocket живо?**

<details><summary>Ответ</summary>

Периодически отправлять ping и ждать pong с таймаутом; для SSE — слать комментарии `: keep-alive`. TCP сам не замечает пропавшего собеседника.

</details>

**7. Что такое varint?**

<details><summary>Ответ</summary>

Кодирование целых переменной длины: 7 бит данных в байте, старший бит — признак продолжения. Малые числа занимают 1 байт, например `150` кодируется как `96 01`.

</details>

**8. (С подвохом) Почему в Protocol Buffers `int32` со значением `-1` занимает 10 байт?**

<details><summary>Ответ</summary>

Отрицательные числа расширяются до 64 бит в дополнительном коде, и все старшие биты единицы дают 10 байт varint. Для часто отрицательных значений используют `sint32`/`sint64` с zigzag-кодированием.

</details>

**9. (С подвохом) Клиент послал по WebSocket немаскированный текстовый кадр, и сервер закрыл соединение. Баг сервера?**

<details><summary>Ответ</summary>

Нет: клиент обязан маскировать все кадры, а сервер — закрывать соединение при получении немаскированного.

</details>

**10. Для чего в RPC нужен идентификатор запроса и что даёт мультиплексирование?**

<details><summary>Ответ</summary>

Идентификатор связывает ответ с запросом, поэтому ответы могут приходить в любом порядке, а одно соединение несёт много одновременных вызовов; медленный вызов не блокирует быстрый.

</details>

**11. Почему нельзя автоматически повторять любой RPC-вызов после таймаута?**

<details><summary>Ответ</summary>

Таймаут не означает, что сервер не выполнил операцию: ответ мог потеряться. Повтор неидемпотентной операции (платёж, создание заказа) выполнит её дважды. Нужны идемпотентные вызовы или ключ идемпотентности.

</details>

**12. Как масштабировать чат на WebSocket на несколько серверов?**

<details><summary>Ответ</summary>

Соединение живёт на одном сервере, поэтому рассылку делают через общую шину (Redis pub/sub, брокер сообщений): каждый сервер подписан на неё и пересылает сообщения своим клиентам. Балансировщик должен поддерживать долгоживущие соединения.

</details>

## Шпаргалка

- Сервер пишет первым: опрос → длинный опрос → SSE (только от сервера) → WebSocket (в обе стороны).
- WebSocket: `GET` + `Upgrade` → `101` + `Sec-WebSocket-Accept`; кадры: FIN, код, маска, длина (7 бит / 2 / 8 байт); клиент маскирует.
- Ping → pong с теми же данными; close с кодом, второй close в ответ; `1000` — норма.
- SSE: `data`, `event`, `id`, `retry`; событие кончается пустой строкой; `Last-Event-ID`.
- RPC: `id` запроса, дедлайны, повторы только идемпотентного; gRPC = HTTP/2 + Protocol Buffers (varint, префикс длины 1+4 байта).

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [HTTP](../05-http/overview.ru.md), [TLS](../06-tls/overview.ru.md), [HTTP/2 и HTTP/3](../07-http2-http3/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md)

## Источники

- [RFC 6455: The WebSocket Protocol](https://www.rfc-editor.org/rfc/rfc6455)
- [RFC 8441: Bootstrapping WebSockets with HTTP/2](https://www.rfc-editor.org/rfc/rfc8441)
- [RFC 7692: Compression Extensions for WebSocket](https://www.rfc-editor.org/rfc/rfc7692)
- [WHATWG HTML: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [Protocol Buffers: Encoding](https://protobuf.dev/programming-guides/encoding/)
- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
