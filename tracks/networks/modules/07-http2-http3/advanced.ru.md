---
title: "HTTP/2, HTTP/3 и QUIC: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 07-http2-http3
part: 2
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP/2, HTTP/3 и QUIC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Целые числа в HPACK

HPACK записывает числа компактно: в «префиксе» первого байта помещаются малые значения, а большие продолжаются 7-битными группами (старший бит группы — «есть продолжение»). Пример из RFC 7541: число 10 в 5-битном префиксе занимает один байт, а 1337 — три.

```python
def encode_int(value, prefix_bits, first_byte_flags=0):
    """HPACK integer (RFC 7541, section 5.1): the prefix holds small values, larger ones continue in 7-bit groups."""
    limit = (1 << prefix_bits) - 1
    if value < limit:
        return bytes([first_byte_flags | value])
    out = [first_byte_flags | limit]
    value -= limit
    while value >= 128:
        out.append(value % 128 + 128)
        value //= 128
    out.append(value)
    return bytes(out)


def decode_int(data, prefix_bits, pos=0):
    limit = (1 << prefix_bits) - 1
    value = data[pos] & limit
    pos += 1
    if value < limit:
        return value, pos
    shift = 0
    while True:
        byte = data[pos]
        pos += 1
        value += (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return value, pos


print(encode_int(10, 5).hex(), encode_int(1337, 5).hex())      # the examples from the RFC
print(decode_int(bytes.fromhex("1f9a0a"), 5))
```

```text
0a 1f9a0a
(1337, 3)
```

Ту же схему используют для индексов в таблице и длин строк.

## Управление потоком

HTTP/2 имеет собственное управление потоком поверх TCP: каждый получатель сообщает, сколько байтов `DATA` он готов принять, кадрами `WINDOW_UPDATE` — отдельно для каждого потока и для всего соединения. Начальное окно — 65 535 байт. Это защищает получателя от перегрузки одним потоком, но малое окно на быстрой сети с большой задержкой ограничивает скорость так же, как окно TCP (см. [TCP и UDP](../03-tcp-and-udp/overview.ru.md)). Отправитель также ограничен числом одновременных потоков (`SETTINGS_MAX_CONCURRENT_STREAMS`).

## Блокировка очереди (head-of-line blocking)

HTTP/2 устранил блокировку очереди на уровне HTTP, но она осталась на уровне TCP: байты доставляются приложению строго по порядку, поэтому потеря одного сегмента держит все потоки до повторной передачи. Модель: шесть пакетов трёх потоков идут по одному в миллисекунду, пакет 3 теряется и приходит через 100 мс (RTT):

```python
RTT = 100          # ms; a lost packet is retransmitted one RTT later
LOST = {3}         # packet number 3 is lost once


def deliveries(per_stream_order):
    """Packets 1..6 arrive one per ms, round-robin over streams A, B, C (A: 1,4  B: 2,5  C: 3,6).

    A transport that delivers strictly in order (TCP) releases a packet only after all earlier ones;
    one with independent streams (QUIC) releases it as soon as the earlier packets *of its own stream* are there.
    """
    stream_of = {1: "A", 2: "B", 3: "C", 4: "A", 5: "B", 6: "C"}
    arrival = {n: (n + RTT if n in LOST else n) for n in stream_of}   # the lost packet is resent and arrives late
    result = {}
    for n in stream_of:
        if per_stream_order:
            blockers = [m for m in stream_of if m < n and stream_of[m] == stream_of[n]]
        else:
            blockers = [m for m in stream_of if m < n]
        result[n] = max([arrival[n]] + [arrival[m] for m in blockers])
    done = {}
    for n, t in result.items():
        done[stream_of[n]] = max(done.get(stream_of[n], 0), t)
    return done


print("TCP (one ordered byte stream):", deliveries(per_stream_order=False))
print("QUIC (independent streams):   ", deliveries(per_stream_order=True))
```

```text
TCP (one ordered byte stream): {'A': 103, 'B': 103, 'C': 103}
QUIC (independent streams):    {'A': 4, 'B': 5, 'C': 103}
```

Для TCP все три потока завершаются только после повторной передачи (103). В QUIC потоки A и B не зависят от потерянного пакета потока C и завершаются сразу. Чем выше потери (мобильные сети, Wi-Fi), тем заметнее разница; на стабильной проводной сети выигрыш мал.

## QUIC: пакеты и потоки

QUIC передаёт пакеты в датаграммах UDP; внутри пакета лежат **кадры** (STREAM, ACK, CRYPTO и другие). У пакета с длинным заголовком (на этапе рукопожатия) есть тип, версия и идентификаторы соединения. Числа в QUIC кодируются **целыми переменной длины**: два старших бита первого байта задают длину в 1, 2, 4 или 8 байт.

```python
def encode_varint(value):
    """QUIC variable-length integer (RFC 9000, section 16): the two top bits give the length 1, 2, 4 or 8."""
    for prefix, size in ((0b00, 1), (0b01, 2), (0b10, 4), (0b11, 8)):
        if value < (1 << (8 * size - 2)):
            return ((prefix << (8 * size - 2)) | value).to_bytes(size, "big")
    raise ValueError("value does not fit in 62 bits")


def decode_varint(data):
    size = 1 << (data[0] >> 6)
    return int.from_bytes(data[:size], "big") & ((1 << (8 * size - 2)) - 1), size


for number in (37, 15293, 494878333):                      # the examples from the RFC
    encoded = encode_varint(number)
    print(number, encoded.hex(), decode_varint(encoded))
```

```text
37 25 (37, 1)
15293 7bbd (15293, 2)
494878333 9d7f3e7d (494878333, 4)
```

Длинный заголовок пакета `Initial` (в примере — до защиты заголовка, которая в настоящей передаче скрывает младшие биты первого байта и номер пакета):

```python
import struct

PACKET_TYPES = {0: "Initial", 1: "0-RTT", 2: "Handshake", 3: "Retry"}


def build_long_header(packet_type, version, dcid, scid):
    first = 0b1100_0000 | (packet_type << 4)                # long header form + fixed bit + type
    return (bytes([first]) + struct.pack("!I", version)
            + bytes([len(dcid)]) + dcid + bytes([len(scid)]) + scid)


def parse_long_header(data):
    first, version = data[0], struct.unpack("!I", data[1:5])[0]
    dcid_len = data[5]
    dcid = data[6:6 + dcid_len]
    scid_len = data[6 + dcid_len]
    scid = data[7 + dcid_len:7 + dcid_len + scid_len]
    return {"long_header": bool(first & 0x80), "type": PACKET_TYPES[(first >> 4) & 0b11],
            "version": version, "dcid": dcid.hex(), "scid": scid.hex()}


packet = build_long_header(0, 1, bytes.fromhex("8394c8f03e515708"), bytes.fromhex("aabb"))
print(packet.hex())
print(parse_long_header(packet))
```

```text
c000000001088394c8f03e51570802aabb
{'long_header': True, 'type': 'Initial', 'version': 1, 'dcid': '8394c8f03e515708', 'scid': 'aabb'}
```

Идентификатор соединения (Connection ID) позволяет серверу и балансировщику опознать соединение независимо от адреса клиента.

## Миграция соединения

В TCP соединение определяется четвёркой «адреса и порты»: при смене сети (Wi-Fi → мобильная) оно рвётся. QUIC опознаёт соединение по Connection ID, поэтому после смены адреса клиент продолжает то же соединение (после проверки нового пути). Для пользователя это означает, что загрузка не обрывается при выходе из зоны Wi-Fi.

## Развёртывание HTTP/3

- Сервер объявляет HTTP/3 заголовком `Alt-Svc` в ответах по HTTP/2; клиент пробует QUIC на UDP 443 и при неудаче возвращается к TCP.
- Балансировщики и межсетевые экраны должны пропускать UDP 443 и учитывать Connection ID при распределении пакетов.
- Из-за шифрования всего транспорта классические средства диагностики видят меньше: расшифровка требует ключей клиента.

## Лучшие практики

- Включай HTTP/2 везде, где есть HTTPS; HTTP/3 добавляй как дополнение с запасным путём по TCP.
- Не склеивай ресурсы и не плоди домены «для параллелизма»: при HTTP/2 важнее кеширование и размер.
- Следи за настройками окон и числа потоков на прокси и в клиентах.
- Измеряй на реальных сетях (потери, мобильные клиенты): выигрыш HTTP/3 зависит от них.

## Частые ошибки

- ❌ Ждать, что HTTP/2 решит проблему потерь пакетов → ✅ потери бьют по всем потокам, пока транспорт — TCP.
- ❌ Закрыть UDP 443 и не заметить, что HTTP/3 не работает → ✅ мониторь долю запросов по версиям протокола.
- ❌ Оставить крошечное окно потока на быстром канале → ✅ настрой окна по произведению пропускной способности на задержку.
- ❌ Использовать server push как оптимизацию → ✅ он практически не применяется и убран из ряда клиентов.

## Сравнение с другими треками

- В [system design](../../../system-design/overview.ru.md) версия протокола — одна из настроек CDN и обратного прокси: сами сервисы чаще общаются по HTTP/2 (gRPC) внутри и по HTTP/3 снаружи.
- В [Linux](../../../linux/overview.ru.md) размеры UDP-буферов ядра влияют на скорость QUIC в пользовательском пространстве.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [TLS и сертификаты](../06-tls/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 7541: HPACK](https://www.rfc-editor.org/rfc/rfc7541)
- [RFC 9000: QUIC](https://www.rfc-editor.org/rfc/rfc9000)
- [RFC 9001: Using TLS to Secure QUIC](https://www.rfc-editor.org/rfc/rfc9001)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
