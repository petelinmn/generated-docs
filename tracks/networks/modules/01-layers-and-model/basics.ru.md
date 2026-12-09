---
title: "Уровни и модели: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Уровни и модели: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** базовое программирование · **Время:** ~1 ч

## Зачем это нужно

Когда страница не открывается, причина может быть в Wi-Fi, в адресе, в DNS, в TCP или в самом сервере. Модель уровней даёт порядок проверки: от нижнего к верхнему.

## Четыре уровня TCP/IP

| Уровень | Что решает | Единица данных | Примеры |
|---|---|---|---|
| Прикладной (application) | смысл обмена | сообщение | HTTP, DNS, TLS |
| Транспортный (transport) | доставка нужной программе | сегмент (TCP), датаграмма (UDP) | TCP, UDP |
| Сетевой (network, internet) | доставка нужной машине через много сетей | пакет | IP, ICMP |
| Канальный (link) | доставка соседу в одной сети | кадр (frame) | Ethernet, Wi-Fi |

Семиуровневая модель **OSI** делит те же задачи подробнее: физический, канальный, сетевой, транспортный, сеансовый, представления, прикладной. В разговоре «L3» — это сетевой уровень (IP), «L4» — транспортный, «L7» — прикладной.

## Инкапсуляция

Отправитель оборачивает данные в заголовки, как письмо в конверты. Ниже — упрощённая сборка: заголовки без контрольных сумм, только чтобы увидеть, как растёт размер.

```python
import struct

payload = b"GET / HTTP/1.1\r\n\r\n"
segment = struct.pack("!HHII", 52000, 80, 1, 0) + payload   # ports, seq, ack + data
packet = (struct.pack("!BBH", 0x45, 0, 20 + len(segment)) + b"\x00" * 4
          + struct.pack("!BB", 64, 6) + b"\x00\x00"
          + bytes([10, 0, 0, 1]) + bytes([10, 0, 0, 2]) + segment)
frame = bytes.fromhex("aabbccddeeff") + bytes.fromhex("112233445566") + struct.pack("!H", 0x0800) + packet
print(len(payload), len(segment), len(packet), len(frame))
```

```text
18 30 50 64
```

Данные в 18 байт превратились в сегмент 30 байт (+12 заголовка), пакет 50 байт (+20) и кадр 64 байта (+14). Получатель снимает заголовки в обратном порядке: кадр → пакет → сегмент → данные.

## Что делает каждый уровень

- **Канальный**: адреса интерфейсов (MAC), доставка в пределах одной сети.
- **Сетевой**: IP-адреса, выбор маршрута через промежуточные узлы (маршрутизаторы).
- **Транспортный**: **порты** отличают программы на одной машине; TCP добавляет надёжность, UDP — нет.
- **Прикладной**: формат и смысл сообщений.

Программа общается с транспортным уровнем через **сокет** (socket); заголовки ниже добавляет ядро:

```python
import socket

srv = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
srv.bind(("127.0.0.1", 0))
cli = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
cli.sendto(b"ping", ("127.0.0.1", srv.getsockname()[1]))
data, addr = srv.recvfrom(1024)
print(data, addr[0], addr[1] == cli.getsockname()[1])
```

```text
b'ping' 127.0.0.1 True
```

## Задержка и пропускная способность

- **Задержка** (latency) — сколько времени идёт один бит или один пакет. Измеряется в миллисекундах.
- **Пропускная способность** (bandwidth) — сколько бит в секунду может пройти.
- **RTT** (round-trip time) — время туда и обратно.

Грубая оценка: `время = число_обменов × RTT + размер × 8 / пропускная_способность`.

```python
def transfer_time(size_bytes, bandwidth_bps, rtt_s, round_trips=1):
    return round_trips * rtt_s + size_bytes * 8 / bandwidth_bps

print(f"{transfer_time(1_000_000, 100e6, 0.05):.3f}")   # 1 MB, 100 Mbit/s, RTT 50 ms
print(f"{transfer_time(1_000, 100e6, 0.05):.4f}")       # 1 KB
print(f"{transfer_time(1_000_000, 1000e6, 0.05):.3f}")  # 1 MB, 1 Gbit/s
```

```text
0.130
0.0501
0.058
```

Для 1 КБ почти всё время — задержка (0,05 из 0,0501 с), поэтому более быстрый канал ему не поможет. Для 1 МБ рост пропускной способности в 10 раз сократил время с 0,130 до 0,058 с, но не в 10 раз: RTT остался.

## Ошибки новичка

- ❌ «Гигабитный канал даст гигабайт в секунду» → ✅ 1 Гбит/с — это 125 МБ/с до учёта заголовков.
- ❌ Лечить медленный ответ ростом пропускной способности, когда виновата задержка → ✅ сначала понять, что именно ограничивает.
- ❌ Считать, что порядок байтов в заголовках такой же, как в процессоре → ✅ в сети используется big-endian (`!` в `struct`).

## Связанные материалы

- [Обзор модуля](overview.ru.md), дальше — [продвинутая теория](advanced.ru.md)
- Следующие модули: [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 1122: Requirements for Internet Hosts — Communication Layers](https://www.rfc-editor.org/rfc/rfc1122)
- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [Python: модуль socket](https://docs.python.org/3/library/socket.html)
- [Python: модуль struct](https://docs.python.org/3/library/struct.html)
