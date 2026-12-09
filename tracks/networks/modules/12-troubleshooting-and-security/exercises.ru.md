---
title: "Диагностика и сетевая безопасность: упражнения"
lang: ru
track: networks
kind: module
doc: exercises
slug: 12-troubleshooting-and-security
part: 4
tags: [networking, troubleshooting, icmp, ping, traceroute, tcpdump, firewall, vpn, syn-flood, mtu, rate-limiting]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Диагностика и сетевая безопасность: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Упражнение 1 (🟢). Разбор ICMP-сообщения

Напишите `parse_icmp(packet)`, которая возвращает тип, код, идентификатор, номер, данные и признак корректной контрольной суммы. Проверьте на правильном пакете и на пакете с испорченным последним байтом.

<details>
<summary>Подсказка</summary>

Заголовок — 8 байт в формате `!BBHHH` (тип, код, сумма, идентификатор, номер). Корректный пакет даёт сумму ноль. Функции `checksum` и `echo_request` — из [основ](basics.ru.md).
</details>

<details>
<summary>Решение</summary>

Вспомогательный код:

```python
import struct


def checksum(data: bytes) -> int:
    """Internet checksum (RFC 1071): ones' complement of the ones' complement sum of 16-bit words."""
    if len(data) % 2:
        data += b"\x00"                             # pad odd length with a zero byte
    total = sum(struct.unpack(f"!{len(data) // 2}H", data))
    while total >> 16:
        total = (total & 0xFFFF) + (total >> 16)    # fold the carry back in
    return ~total & 0xFFFF


def echo_request(ident, seq, payload=b"ping"):
    header = struct.pack("!BBHHH", 8, 0, 0, ident, seq)     # type 8 = echo request, checksum 0 for now
    csum = checksum(header + payload)
    return struct.pack("!BBHHH", 8, 0, csum, ident, seq) + payload
```

```python
import struct


def parse_icmp(packet):
    """Return the fields of an ICMP message and whether its checksum is valid."""
    kind, code, _, ident, seq = struct.unpack("!BBHHH", packet[:8])
    return {"type": kind, "code": code, "id": ident, "seq": seq,
            "payload": packet[8:], "valid": checksum(packet) == 0}


good = echo_request(7, 3, b"hello")
bad = good[:-1] + b"X"
print(parse_icmp(good))
print(parse_icmp(bad)["valid"])
```

```text
{'type': 8, 'code': 0, 'id': 7, 'seq': 3, 'payload': b'hello', 'valid': True}
False
```
</details>

## Упражнение 2 (🟡). Обнаружение MTU пути

Реализуйте поиск наибольшего размера пакета, проходящего через путь, двоичным поиском: функция `probe(size)` возвращает, прошёл ли пакет с битом DF. Верните найденное значение и число проб.

<details>
<summary>Подсказка</summary>

Держите границы `low` (проходит) и `high` (верхний предел). Берите середину, округлённую вверх, и сдвигайте нужную границу.
</details>

<details>
<summary>Решение</summary>

```python
PATH_MTU = 1400


def probe(size):
    """A packet with the DF bit set gets through only if it fits the path MTU."""
    return size <= PATH_MTU


def discover(low=68, high=1500):
    """Binary search for the largest packet size that passes; counts the probes it used."""
    probes = 0
    while low < high:
        mid = (low + high + 1) // 2           # round up so the loop always makes progress
        probes += 1
        if probe(mid):
            low = mid
        else:
            high = mid - 1
    return low, probes


print(discover())
```

```text
(1400, 11)
```

Путь с MTU 1400 найден за 11 проб вместо перебора всех размеров: двоичный поиск делает порядка `log2(1432)` шагов.
</details>

## Упражнение 3 (🔴). Тайм-аут в таблице соединений

Доработайте stateful-экран: запись о соединении должна истекать через `ttl` секунд без трафика, а каждый пропущенный пакет её продлевает. Проверьте три обращения в моменты 10, 35 и 100 после исходящего пакета в момент 0 при `ttl=30`.

<details>
<summary>Подсказка</summary>

Храните время последнего пакета для каждого потока. При проверке сравнивайте `now - last_seen` с `ttl`; успешная проверка обновляет время.
</details>

<details>
<summary>Решение</summary>

```python
class StatefulFirewall:
    """A connection-tracking table whose entries expire after `ttl` seconds without traffic."""

    def __init__(self, ttl):
        self.ttl, self.table = ttl, {}

    def outgoing(self, flow, now):
        self.table[flow] = now                # refresh the entry on every outgoing packet

    def incoming(self, flow, now):
        seen = self.table.get(flow)
        if seen is None or now - seen > self.ttl:
            self.table.pop(flow, None)        # expired entries are removed lazily
            return False
        self.table[flow] = now
        return True


fw = StatefulFirewall(ttl=30)
flow = ("203.0.113.10", 443, "10.0.0.5", 51000)
fw.outgoing(flow, now=0)
print(fw.incoming(flow, now=10), fw.incoming(flow, now=35), fw.incoming(flow, now=100))
```

```text
True True False
```

В момент 10 запись свежая и продлевается до 10; в 35 прошло 25 секунд — ещё жива; в 100 прошло 65 секунд — запись истекла. Слишком короткий `ttl` рвёт простаивающие соединения, слишком длинный раздувает таблицу.
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [квиз](quiz.ru.md)
