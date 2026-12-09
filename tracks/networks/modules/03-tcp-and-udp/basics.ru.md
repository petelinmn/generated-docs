---
title: "TCP и UDP: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# TCP и UDP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

На одной машине работают браузер, почта и база данных; пакеты приходят на один IP-адрес. Транспортный уровень решает, какой программе отдать данные, и (в случае TCP) гарантирует, что данные дойдут целыми и по порядку.

## Порты

**Порт** — 16-битное число (0–65535). Серверная программа слушает известный порт (HTTP — 80, HTTPS — 443, DNS — 53), клиент получает от ядра случайный временный порт. Соединение однозначно определяется четвёркой: IP и порт источника, IP и порт назначения. Поэтому тысячи клиентов подключаются к одному порту 443: у каждого своя четвёрка.

## TCP: соединение и поток байтов

Сервер создаёт сокет, привязывает его к адресу (`bind`), начинает слушать (`listen`) и принимает соединения (`accept`). Клиент подключается (`connect`). Дальше обе стороны читают и пишут байты:

```python
import socket
import threading

srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))              # port 0: the OS picks a free port
srv.listen()
port = srv.getsockname()[1]

def serve():
    conn, addr = srv.accept()
    with conn:
        data = conn.recv(1024)
        conn.sendall(data.upper())

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
cli.sendall(b"hello tcp")
print(cli.recv(1024))
cli.close()
t.join()
srv.close()
```

```text
b'HELLO TCP'
```

Если на порту никто не слушает, `connect` сразу получает отказ (в ответ на SYN приходит RST):

```python
import socket

s = socket.socket()
s.bind(("127.0.0.1", 0))
port = s.getsockname()[1]
s.close()                                # now nobody listens on this port
try:
    socket.create_connection(("127.0.0.1", port), timeout=2)
except ConnectionRefusedError as e:
    print(type(e).__name__)
```

```text
ConnectionRefusedError
```

## TCP не знает границ сообщений

TCP — поток байтов. Два вызова `send` не обязаны превратиться в два вызова `recv`. Поэтому читают в цикле, пока не получат нужное число байт (или не встретят разделитель):

```python
import socket
import threading

srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]

def serve():
    conn, _ = srv.accept()
    with conn:
        conn.sendall(b"ab")
        conn.sendall(b"cd")              # two sends ...

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
buf = b""
while len(buf) < 4:                      # ... one byte stream: read until we have 4 bytes
    buf += cli.recv(4 - len(buf))
print(buf)
cli.close()
t.join()
srv.close()
```

```text
b'abcd'
```

## UDP: датаграммы без гарантий

UDP отправляет отдельные сообщения (датаграммы). Соединения нет: можно слать сразу. Если получателя нет, отправитель об этом не узнает:

```python
import socket

s = socket.socket()
s.bind(("127.0.0.1", 0))
port = s.getsockname()[1]
s.close()                                # nobody listens on this port

u = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
print(u.sendto(b"nobody home", ("127.0.0.1", port)))   # no error, no answer
```

```text
11
```

`sendto` вернул число отправленных байт — но это лишь «отдано ядру», а не «доставлено».

## Тройное рукопожатие

Перед обменом данными стороны согласуют начальные номера последовательности:

1. клиент → сервер: **SYN** (seq = x);
2. сервер → клиент: **SYN-ACK** (seq = y, ack = x + 1);
3. клиент → сервер: **ACK** (ack = y + 1).

Так заголовок TCP выглядит в байтах (контрольная сумма для краткости нулевая):

```python
import struct

def tcp_header(sport, dport, seq, ack, flags, window):
    offset = 5 << 4                                   # header length: 5 words of 4 bytes
    return struct.pack("!HHIIBBHHH", sport, dport, seq, ack, offset, flags, window, 0, 0)

FIN, SYN, RST, PSH, ACK = 0x01, 0x02, 0x04, 0x08, 0x10
syn = tcp_header(52000, 80, 1000, 0, SYN, 65535)
print(len(syn), syn.hex())

def parse(h):
    sport, dport, seq, ack, off, flags, win, csum, urg = struct.unpack("!HHIIBBHHH", h[:20])
    names = [n for n, b in (("FIN", FIN), ("SYN", SYN), ("RST", RST), ("PSH", PSH), ("ACK", ACK)) if flags & b]
    return sport, dport, seq, ack, (off >> 4) * 4, names, win

print(parse(syn))
synack = tcp_header(80, 52000, 5000, 1001, SYN | ACK, 65535)
print(parse(synack))
```

```text
20 cb200050000003e8000000005002ffff00000000
(52000, 80, 1000, 0, 20, ['SYN'], 65535)
(80, 52000, 5000, 1001, 20, ['SYN', 'ACK'], 65535)
```

Подтверждение `ack = x + 1` означает «жду байт с номером x + 1»: сам SYN занимает один номер.

## Надёжность в одной картинке

Отправитель нумерует байты, получатель подтверждает «получил всё до такого-то номера». Нет подтверждения — отправитель повторяет сегмент. Подробности — в [продвинутой теории](advanced.ru.md).

## Ошибки новичка

- ❌ Считать, что один `send` соответствует одному `recv` → ✅ читать в цикле, вводить свои границы сообщений (длина, разделитель).
- ❌ Использовать `send` и не проверять, сколько байт отправлено → ✅ `sendall` или проверять результат.
- ❌ Думать, что `sendto` по UDP доставил данные → ✅ UDP не подтверждает ничего.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md)

## Источники

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 768: User Datagram Protocol](https://www.rfc-editor.org/rfc/rfc768)
- [Python: модуль socket](https://docs.python.org/3/library/socket.html)
