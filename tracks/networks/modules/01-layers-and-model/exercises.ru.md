---
title: "Упражнения: уровни и модели"
lang: ru
track: networks
kind: module
doc: exercises
slug: 01-layers-and-model
part: 1
tags: [computer-science, networking, osi, tcp-ip, encapsulation, latency, bandwidth]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: уровни и модели

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Время загрузки

**Задача:** оцени время передачи файла 5 МБ по каналу 20 Мбит/с с RTT 80 мс, если до начала передачи нужно три обмена «туда-обратно» (рукопожатия и запрос). Используй функцию `transfer_time` из [базовой теории](basics.ru.md).

**Ожидаемый результат:**

```text
2.24
```

<details><summary>Подсказка</summary>

Три обмена по 0,08 с — это 0,24 с. Размер переведи в биты.

</details>

<details><summary>Решение</summary>

```python
def transfer_time(size_bytes, bandwidth_bps, rtt_s, round_trips=1):
    return round_trips * rtt_s + size_bytes * 8 / bandwidth_bps

print(f"{transfer_time(5_000_000, 20e6, 0.08, 3):.2f}")
```

```text
2.24
```

0,24 с на обмены плюс 5 000 000 × 8 / 20 000 000 = 2,0 с на передачу.

</details>

## 2. 🟡 Окно для заполнения канала

**Задача:** какой объём неподтверждённых данных нужен, чтобы полностью загрузить канал 10 Гбит/с при RTT 20 мс?

**Ожидаемый результат:**

```text
25000000
```

<details><summary>Подсказка</summary>

Это произведение пропускной способности на задержку; не забудь перевести биты в байты.

</details>

<details><summary>Решение</summary>

```python
def bdp_bytes(bandwidth_bps, rtt_s):
    return int(bandwidth_bps * rtt_s / 8)

print(bdp_bytes(10e9, 0.02))
```

```text
25000000
```

Получилось 25 МБ — намного больше стандартного окна 64 КБ, поэтому нужны масштабирование окна и большие буферы.

</details>

## 3. 🔴 Разбор кадра

**Задача:** напиши `parse_frame(frame)`, который разбирает кадр из [базовой теории](basics.ru.md) (Ethernet + IPv4 + упрощённый заголовок TCP из 12 байт) и возвращает MAC-адреса, EtherType, TTL, номер протокола, адреса с портами и данные.

**Ожидаемый результат:**

```text
dst_mac aa:bb:cc:dd:ee:ff
src_mac 11:22:33:44:55:66
ethertype 0x800
ttl 64
proto 6
src 10.0.0.1:52000
dst 10.0.0.2:80
payload b'GET / HTTP/1.1\r\n\r\n'
```

<details><summary>Подсказка</summary>

Длина IP-заголовка — младшие 4 бита первого байта, умноженные на 4. Поля читай через `struct.unpack("!…")`.

</details>

<details><summary>Решение</summary>

```python
import socket
import struct

payload = b"GET / HTTP/1.1\r\n\r\n"
segment = struct.pack("!HHII", 52000, 80, 1, 0) + payload
packet = (struct.pack("!BBH", 0x45, 0, 20 + len(segment)) + b"\x00" * 4
          + struct.pack("!BB", 64, 6) + b"\x00\x00"
          + bytes([10, 0, 0, 1]) + bytes([10, 0, 0, 2]) + segment)
frame = bytes.fromhex("aabbccddeeff") + bytes.fromhex("112233445566") + struct.pack("!H", 0x0800) + packet


def parse_frame(frame):
    dst, src = frame[0:6], frame[6:12]
    ethertype, = struct.unpack("!H", frame[12:14])
    ip = frame[14:]
    ihl = (ip[0] & 0x0F) * 4                       # header length in bytes
    total_len, = struct.unpack("!H", ip[2:4])
    ttl, proto = ip[8], ip[9]
    src_ip, dst_ip = socket.inet_ntoa(ip[12:16]), socket.inet_ntoa(ip[16:20])
    sport, dport = struct.unpack("!HH", ip[ihl:ihl + 4])
    return {"dst_mac": dst.hex(":"), "src_mac": src.hex(":"), "ethertype": hex(ethertype),
            "ttl": ttl, "proto": proto, "src": f"{src_ip}:{sport}", "dst": f"{dst_ip}:{dport}",
            "payload": ip[ihl + 12:total_len]}   # toy 12-byte transport header


for k, v in parse_frame(frame).items():
    print(k, v)
```

Идея: каждый уровень читается по смещению, которое задаёт заголовок предыдущего (IHL, длина).

</details>
