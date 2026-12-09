---
title: "HTTP/2, HTTP/3 и QUIC: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 07-http2-http3
part: 1
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP/2, HTTP/3 и QUIC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP](../05-http/overview.ru.md), [TLS и сертификаты](../06-tls/overview.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Современная страница состоит из десятков ресурсов. [HTTP/1.1](../05-http/basics.ru.md) отвечает на запросы в порядке очереди: медленный ответ задерживает следующие, а чтобы обойти это, браузеры открывают несколько соединений на хост, и каждое тратит время на [рукопожатие](../03-tcp-and-udp/overview.ru.md) и [TLS](../06-tls/overview.ru.md). HTTP/2 и HTTP/3 убирают это ограничение и экономят время на установлении соединения.

## Мультиплексирование

В HTTP/2 каждый запрос и ответ — это **поток** (stream) со своим номером; данные потока режутся на **кадры**, а кадры разных потоков идут по одному соединению вперемешку. Модель с тремя ресурсами: один большой, один средний и один маленький. Время измеряется числом отправленных кадров:

```python
def http1_order(responses):
    """One response after another on a connection: a long first response blocks the rest."""
    return [(name, i) for name, size in responses for i in range(size)]


def http2_order(responses):
    """Frames of different streams interleave round-robin on one connection."""
    remaining = {name: size for name, size in responses}
    order, i = [], 0
    while any(remaining.values()):
        for name, _ in responses:
            if remaining[name]:
                order.append((name, i))
                remaining[name] -= 1
        i += 1
    return order


def finish_times(order):
    done = {}
    for position, (name, _) in enumerate(order, start=1):
        done[name] = position                               # time = number of frames sent so far
    return done


responses = [("big.js", 6), ("small.css", 2), ("icon.png", 1)]
print(finish_times(http1_order(responses)))
print(finish_times(http2_order(responses)))
```

```text
{'big.js': 6, 'small.css': 8, 'icon.png': 9}
{'big.js': 9, 'small.css': 5, 'icon.png': 3}
```

В HTTP/1.1 маленькая иконка дожидается завершения двух других и приходит последней (9), в HTTP/2 — третьей (3). Общее время передачи не меняется, зато небольшие ответы больше не ждут больших.

## Кадры HTTP/2

HTTP/2 — бинарный протокол. Клиент начинает соединение с фиксированной строки-преамбулы, затем стороны обмениваются кадрами. У каждого кадра заголовок в 9 байт: длина полезных данных (3 байта), тип (1), флаги (1) и номер потока (4 байта, старший бит зарезервирован). Поток с номером 0 — само соединение.

```python
import struct

PREFACE = b"PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"           # the client sends this first on every HTTP/2 connection
FRAME_TYPES = {0: "DATA", 1: "HEADERS", 3: "RST_STREAM", 4: "SETTINGS", 6: "PING", 7: "GOAWAY", 8: "WINDOW_UPDATE"}


def pack_frame(ftype, flags, stream_id, payload=b""):
    # 24-bit length, 8-bit type, 8-bit flags, 1 reserved bit + 31-bit stream id
    return len(payload).to_bytes(3, "big") + struct.pack("!BBI", ftype, flags, stream_id) + payload


def parse_frames(data):
    pos, frames = 0, []
    while pos < len(data):
        length = int.from_bytes(data[pos:pos + 3], "big")
        ftype, flags, stream_id = struct.unpack("!BBI", data[pos + 3:pos + 9])
        frames.append((FRAME_TYPES.get(ftype, ftype), flags, stream_id & 0x7FFFFFFF, data[pos + 9:pos + 9 + length]))
        pos += 9 + length
    return frames


settings = struct.pack("!HI", 0x3, 100)                 # SETTINGS_MAX_CONCURRENT_STREAMS = 100
wire = (pack_frame(4, 0, 0, settings)                    # SETTINGS (stream 0 = the connection itself)
        + pack_frame(1, 0x4, 1, b"\x82\x84\x87")         # HEADERS on stream 1, END_HEADERS flag
        + pack_frame(0, 0x1, 1, b"hello"))               # DATA on stream 1, END_STREAM flag
print(len(PREFACE), wire[:9].hex())
for frame in parse_frames(wire):
    print(frame)
```

```text
24 000006040000000000
('SETTINGS', 0, 0, b'\x00\x03\x00\x00\x00d')
('HEADERS', 4, 1, b'\x82\x84\x87')
('DATA', 1, 1, b'hello')
```

В примере: кадр `SETTINGS` на потоке 0 задаёт `MAX_CONCURRENT_STREAMS=100`; `HEADERS` на потоке 1 несёт сжатые заголовки (флаг `0x4` — «заголовки закончились»); `DATA` с флагом `0x1` завершает поток. Запросы клиента используют нечётные номера потоков.

## Сжатие заголовков (HPACK)

Заголовки запросов почти не меняются от запроса к запросу (`User-Agent`, `Cookie`). HPACK хранит на обеих сторонах таблицу уже виденных заголовков: повторный заголовок записывается номером из таблицы. Частые стандартные заголовки уже лежат в статической таблице. Упрощённый кодировщик без кодирования Хаффмана:

```python
STATIC = {2: (":method", "GET"), 4: (":path", "/"), 7: (":scheme", "https")}   # a few static table entries


class Encoder:
    """Minimal HPACK encoder without Huffman coding: static-table hits, literals, a dynamic table."""

    def __init__(self):
        self.dynamic = []                                   # newest entry has index 62

    def _index_of(self, header):
        for i, h in STATIC.items():
            if h == header:
                return i
        if header in self.dynamic:
            return 62 + self.dynamic[::-1].index(header)
        return None

    def encode(self, headers):
        out = b""
        for name, value in headers:
            idx = self._index_of((name, value))
            if idx:
                out += bytes([0x80 | idx])                  # indexed header field: a single byte
            else:                                           # literal with incremental indexing, new name
                out += b"\x40" + bytes([len(name)]) + name.encode() + bytes([len(value)]) + value.encode()
                self.dynamic.append((name, value))
        return out


enc = Encoder()
request = [(":method", "GET"), (":path", "/"), (":scheme", "https"), ("custom-key", "custom-header")]
first, second = enc.encode(request), enc.encode(request)
print(first.hex())
rfc_literal = bytes.fromhex("400a637573746f6d2d6b65790d637573746f6d2d686561646572")   # RFC 7541, appendix C.2.1
print(first[3:] == rfc_literal, len(first), len(second), second.hex())
```

```text
828487400a637573746f6d2d6b65790d637573746f6d2d686561646572
True 29 4 828487be
```

Первый запрос занял 29 байт: три заголовка из статической таблицы — по одному байту (`82 84 87`), а новый `custom-key` — литералом, который добавляется в динамическую таблицу (эти байты совпадают с примером из RFC 7541). Второй запрос — 4 байта: четвёртый заголовок теперь тоже ссылка (`be`).

## Идея HTTP/3 и QUIC

Мультиплексирование HTTP/2 упирается в TCP: это один упорядоченный поток байтов, и потерянный сегмент задерживает всё, что идёт после него, даже данные других потоков ([расширенно](advanced.ru.md)). HTTP/3 работает поверх **QUIC** — протокола на базе UDP, в котором потоки независимы, шифрование TLS 1.3 встроено, а соединение опознаётся идентификатором, а не парой адрес-порт.

Сколько круговых задержек (RTT) проходит до отправки первого байта запроса:

```python
def setup_rtts(stack):
    """Round trips before the first byte of an HTTP request can be sent (the TCP handshake counts as one)."""
    return {"TCP + TLS 1.2": 1 + 2, "TCP + TLS 1.3": 1 + 1, "QUIC": 1, "QUIC 0-RTT (resumption)": 0}[stack]


rtt_ms = 80
for stack in ("TCP + TLS 1.2", "TCP + TLS 1.3", "QUIC", "QUIC 0-RTT (resumption)"):
    print(f"{stack:26} {setup_rtts(stack)} RTT = {setup_rtts(stack) * rtt_ms} ms")
```

```text
TCP + TLS 1.2              3 RTT = 240 ms
TCP + TLS 1.3              2 RTT = 160 ms
QUIC                       1 RTT = 80 ms
QUIC 0-RTT (resumption)    0 RTT = 0 ms
```

TCP с TLS 1.3 тратит две задержки, QUIC — одну (транспорт и шифрование договариваются вместе), а при возобновлении сессии данные можно отправить сразу (0-RTT, с оговорками про повторное воспроизведение, см. [TLS](../06-tls/advanced.ru.md)).

## Как клиент выбирает версию

Версия HTTP согласуется через [ALPN](../06-tls/advanced.ru.md) (`h2`, `http/1.1`) в TLS-рукопожатии. Для HTTP/3 сервер сообщает о доступности заголовком `Alt-Svc: h3=":443"`, и клиент в следующий раз пробует QUIC; если UDP недоступен, остаётся на HTTP/2 или HTTP/1.1.

## Ошибки новичков

- ❌ Думать, что HTTP/2 ускоряет любую страницу → ✅ выигрыш там, где много параллельных запросов; один большой файл быстрее не станет.
- ❌ Сохранять обходы HTTP/1.1 (склейка файлов, много доменов) без проверки → ✅ при мультиплексировании они часто вредят.
- ❌ Считать, что QUIC «просто быстрый UDP» → ✅ в нём есть собственная надёжность, управление потоком и перегрузкой.
- ❌ Открыть только UDP 443 для HTTP/3 и закрыть TCP 443 → ✅ нужен запасной путь по TCP.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../05-http/overview.ru.md), [TLS и сертификаты](../06-tls/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
- [RFC 9000: QUIC](https://www.rfc-editor.org/rfc/rfc9000)
- [RFC 7838: Alt-Svc](https://www.rfc-editor.org/rfc/rfc7838)
