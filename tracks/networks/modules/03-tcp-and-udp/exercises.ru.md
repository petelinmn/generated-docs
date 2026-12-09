---
title: "Упражнения: TCP и UDP"
lang: ru
track: networks
kind: module
doc: exercises
slug: 03-tcp-and-udp
part: 1
tags: [networking, tcp, udp, socket, handshake, flow-control, retransmission, ports]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: TCP и UDP

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Разобрать заголовок TCP

**Задача:** напиши `parse_tcp(h)`, который по первым 20 байтам заголовка выводит порты, номера, флаги, окно и длину заголовка. Проверь на двух сегментах рукопожатия: `cb200050000003e8000000005002ffff00000000` и `0050cb2000001388000003e95012ffff00000000`.

**Ожидаемый результат:**

```text
52000 -> 80 seq=1000 ack=0 flags=SYN window=65535 header=20
80 -> 52000 seq=5000 ack=1001 flags=SYN|ACK window=65535 header=20
```

<details><summary>Подсказка</summary>

Формат `"!HHIIBBHHH"`; длина заголовка — старшие 4 бита байта со смещением, умноженные на 4. Флаги: FIN=1, SYN=2, RST=4, PSH=8, ACK=16.

</details>

<details><summary>Решение</summary>

```python
import struct


def parse_tcp(h):
    sport, dport, seq, ack, off, flags, win, _, _ = struct.unpack("!HHIIBBHHH", h[:20])
    names = [n for n, b in (("FIN", 1), ("SYN", 2), ("RST", 4), ("PSH", 8), ("ACK", 16)) if flags & b]
    return f"{sport} -> {dport} seq={seq} ack={ack} flags={'|'.join(names)} window={win} header={(off >> 4) * 4}"


print(parse_tcp(bytes.fromhex("cb200050000003e8000000005002ffff00000000")))
print(parse_tcp(bytes.fromhex("0050cb2000001388000003e95012ffff00000000")))
```

```text
52000 -> 80 seq=1000 ack=0 flags=SYN window=65535 header=20
80 -> 52000 seq=5000 ack=1001 flags=SYN|ACK window=65535 header=20
```

В ответе сервера `ack = 1001` — это seq клиента плюс один (SYN занимает номер).

</details>

## 2. 🟡 Границы сообщений поверх TCP

**Задача:** реализуй `send_msg` и `recv_msg`: перед каждым сообщением идут 4 байта длины (big-endian). Проверь на трёх сообщениях, включая пустое. Чтение должно быть устойчиво к тому, что данные приходят кусками.

**Ожидаемый результат:**

```text
[b'first', b'', b'third message']
```

<details><summary>Подсказка</summary>

Напиши вспомогательную `recv_exact(sock, n)`, которая читает в цикле, пока не получит n байт, и выбрасывает ошибку, если соединение закрылось раньше.

</details>

<details><summary>Решение</summary>

```python
import socket
import struct
import threading


def send_msg(sock, payload: bytes):
    sock.sendall(struct.pack("!I", len(payload)) + payload)      # 4-byte length prefix


def recv_exact(sock, n):
    buf = b""
    while len(buf) < n:
        chunk = sock.recv(n - len(buf))
        if not chunk:
            raise ConnectionError("connection closed")
        buf += chunk
    return buf


def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)


srv = socket.socket()
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]
received = []


def serve():
    conn, _ = srv.accept()
    with conn:
        for _ in range(3):
            received.append(recv_msg(conn))


t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
for m in (b"first", b"", b"third message"):
    send_msg(cli, m)
cli.close()
t.join()
srv.close()
print(received)
```

```text
[b'first', b'', b'third message']
```

Длина в начале превращает поток байтов в поток сообщений; `recv_exact` прячет «куски» от остального кода.

</details>

## 3. 🔴 Надёжная передача поверх UDP

**Задача:** реализуй схему stop-and-wait поверх UDP на loopback: отправитель нумерует сообщения, ждёт подтверждения с тайм-аутом 50 мс и повторяет при его отсутствии; получатель подтверждает каждую датаграмму и игнорирует дубликаты. Для проверки первая попытка каждого сообщения «теряется» (не отправляется). Выведи полученные сообщения и число попыток.

**Ожидаемый результат:**

```text
[b'a', b'b', b'c'] 6
```

<details><summary>Подсказка</summary>

Номер сообщения — первый байт датаграммы. Получатель шлёт обратно этот же байт. Дубликат определяется по тому, равен ли номер числу уже принятых сообщений.

</details>

<details><summary>Решение</summary>

```python
import socket
import threading


def reliable_send(messages, addr, drop_first_attempt=True, timeout=0.05):
    """Stop-and-wait over UDP. For the demo, the first attempt of every message is deliberately 'lost'."""
    tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    tx.settimeout(timeout)
    attempts = 0
    for seq, msg in enumerate(messages):
        tries = 0
        while True:
            tries += 1
            attempts += 1
            if not (drop_first_attempt and tries == 1):          # simulated loss
                tx.sendto(bytes([seq]) + msg, addr)
            try:
                ack, _ = tx.recvfrom(10)
                if ack == bytes([seq]):
                    break
            except socket.timeout:
                continue                                          # retransmit
    tx.close()
    return attempts


rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
rx.settimeout(2)
got = []


def receiver(n):
    while len(got) < n:
        data, src = rx.recvfrom(100)
        seq = data[0]
        rx.sendto(bytes([seq]), src)                              # ACK
        if len(got) == seq:                                       # ignore duplicates
            got.append(data[1:])


t = threading.Thread(target=receiver, args=(3,))
t.start()
attempts = reliable_send([b"a", b"b", b"c"], rx.getsockname())
t.join()
print(got, attempts)
```

```text
[b'a', b'b', b'c'] 6
```

Шесть попыток на три сообщения: каждое потребовало одной повторной отправки. Схема корректна, но медленна — одно сообщение за RTT; реальные протоколы отправляют окно сообщений сразу.

</details>
