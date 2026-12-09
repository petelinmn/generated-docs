---
title: "Упражнения: HTTP/2, HTTP/3 и QUIC"
lang: ru
track: networks
kind: module
doc: exercises
slug: 07-http2-http3
part: 4
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: HTTP/2, HTTP/3 и QUIC

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Кадр PING

**Задача:** собери кадр HTTP/2 `PING` (тип 6) с восемью байтами `12345678` на потоке 0, а затем кадр-ответ: тот же тип, флаг `ACK` (`0x1`) и те же восемь байт.

**Ожидаемый результат:**

```text
0000080600000000003132333435363738
0000080601000000003132333435363738
True True 1
```

<details><summary>Подсказка</summary>

Заголовок: длина в трёх байтах, затем тип, флаги и номер потока в формате `!BBI`.

</details>

<details><summary>Решение</summary>

```python
import struct


def pack_frame(ftype, flags, stream_id, payload=b""):
    return len(payload).to_bytes(3, "big") + struct.pack("!BBI", ftype, flags, stream_id) + payload


PING, ACK = 6, 0x1
ping = pack_frame(PING, 0, 0, b"12345678")                 # PING carries exactly 8 opaque bytes on stream 0
reply = pack_frame(PING, ACK, 0, ping[9:])                 # the answer echoes the payload with the ACK flag
print(ping.hex())
print(reply.hex())
print(reply[9:] == b"12345678", reply[3] == PING, reply[4] & ACK)
```

```text
0000080600000000003132333435363738
0000080601000000003132333435363738
True True 1
```

Отличается один байт — флаги: `00` против `01`.

</details>

## 2. 🟡 Целые числа HPACK

**Задача:** реализуй `encode_int(value, prefix_bits)` и `decode_int(data, prefix_bits)` по схеме HPACK и проверь, что кодирование и обратное разворачивание возвращают исходное число для набора значений. Выведи длины закодированных чисел при 5-битном префиксе.

**Ожидаемый результат:**

```text
True
[1, 1, 2, 2, 2, 3, 4]
```

<details><summary>Подсказка</summary>

Значения меньше `2**prefix - 1` помещаются в префикс. Для остальных запиши в префикс максимум, а остаток раздели на группы по 7 бит: у каждой, кроме последней, установи старший бит.

</details>

<details><summary>Решение</summary>

```python
def encode_int(value, prefix_bits, flags=0):
    limit = (1 << prefix_bits) - 1
    if value < limit:
        return bytes([flags | value])
    out, value = [flags | limit], value - limit
    while value >= 128:
        out.append(value % 128 + 128)
        value //= 128
    out.append(value)
    return bytes(out)


def decode_int(data, prefix_bits):
    limit = (1 << prefix_bits) - 1
    value, shift = data[0] & limit, 0
    if value < limit:
        return value
    for byte in data[1:]:
        value += (byte & 0x7F) << shift
        shift += 7
        if not byte & 0x80:
            return value
    raise ValueError("truncated integer")


values = [0, 30, 31, 127, 128, 1337, 100000]
print(all(decode_int(encode_int(v, 5), 5) == v for v in values))
print([len(encode_int(v, 5)) for v in values])
```

```text
True
[1, 1, 2, 2, 2, 3, 4]
```

Значения 0 и 30 помещаются в префикс, 31 и 127 требуют ещё одного байта, 1337 — двух, 100 000 — трёх.

</details>

## 3. 🔴 Блокировка очереди на модели

**Задача:** шесть пакетов трёх потоков (A: 1 и 4, B: 2 и 5, C: 3 и 6) приходят по одному в миллисекунду; потерянные пакеты приходят на RTT позже (100 мс). Напиши `completion(lost, in_order)`, которая возвращает время завершения каждого потока: при `in_order=True` пакет отдаётся приложению только после всех предыдущих (TCP), иначе — после предыдущих пакетов своего потока (QUIC). Проверь на потерях `{2}` и `{2, 5}`.

**Ожидаемый результат:**

```text
[2] TCP: {'A': 102, 'B': 102, 'C': 102} QUIC: {'A': 4, 'B': 102, 'C': 6}
[2, 5] TCP: {'A': 102, 'B': 105, 'C': 105} QUIC: {'A': 4, 'B': 105, 'C': 6}
```

<details><summary>Подсказка</summary>

Время отдачи пакета — максимум из его прихода и приходов «блокирующих» пакетов. Блокирующие для TCP — все с меньшим номером, для QUIC — только с меньшим номером в том же потоке. Время потока — максимум по его пакетам.

</details>

<details><summary>Решение</summary>

```python
def completion(lost, in_order, rtt=100):
    """Six packets arrive one per ms (streams A, B, C round-robin); lost packets arrive rtt later."""
    stream_of = {1: "A", 2: "B", 3: "C", 4: "A", 5: "B", 6: "C"}
    arrival = {n: n + rtt if n in lost else n for n in stream_of}
    done = {}
    for n, stream in stream_of.items():
        earlier = [m for m in stream_of if m < n and (in_order or stream_of[m] == stream)]
        done[stream] = max(done.get(stream, 0), arrival[n], *(arrival[m] for m in earlier))
    return done


for lost in ({2}, {2, 5}):
    print(sorted(lost), "TCP:", completion(lost, True), "QUIC:", completion(lost, False))
```

```text
[2] TCP: {'A': 102, 'B': 102, 'C': 102} QUIC: {'A': 4, 'B': 102, 'C': 6}
[2, 5] TCP: {'A': 102, 'B': 105, 'C': 105} QUIC: {'A': 4, 'B': 105, 'C': 6}
```

В TCP потеря пакета 2 задерживает все три потока, в QUIC — только поток B, которому он принадлежит.

</details>
