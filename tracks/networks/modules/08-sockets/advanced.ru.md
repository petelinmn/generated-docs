---
title: "Программирование сокетов: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 08-sockets
part: 2
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Программирование сокетов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Границы сообщений

TCP — поток байтов: он не помнит, как данные были разбиты на `send`. Два отправленных подряд сообщения могут слиться в одно чтение, а одно большое — прийти несколькими. Поэтому у протокола должен быть способ отделять сообщения: **префикс длины** (сначала число байтов, потом данные), **разделитель** (например, перевод строки в HTTP/1.1 и в текстовых протоколах) или фиксированный размер. Ниже — префикс длины и функция, читающая ровно N байтов циклом (`recv` может вернуть меньше). Для демонстрации используется `socketpair` — две связанные розетки в одном процессе:

```python
import socket
import struct


def send_msg(sock, payload):
    sock.sendall(struct.pack("!I", len(payload)) + payload)     # 4-byte length prefix


def recv_exact(sock, n):
    chunks = []
    while n:
        chunk = sock.recv(n)                  # may return fewer bytes than asked
        if not chunk:
            raise ConnectionError("peer closed in the middle of a message")
        chunks.append(chunk)
        n -= len(chunk)
    return b"".join(chunks)


def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)


a, b = socket.socketpair()
send_msg(a, b"first")
send_msg(a, b"second message")
print(recv_msg(b), recv_msg(b))

a.sendall(b"one")
a.sendall(b"two")
print(b.recv(100))                            # without framing the boundary is lost
```

```text
b'first' b'second message'
b'onetwo'
```

Без кадрирования `recv` вернул `b'onetwo'`: граница между двумя `sendall` потерялась. Тот же приём применяется в [HTTP/2](../07-http2-http3/basics.ru.md) (кадры с длиной в заголовке) и в большинстве двоичных протоколов.

## Таймауты и ошибки

По умолчанию сокет блокирующий: `recv`, `accept` и `connect` ждут сколько угодно. Для реальных программ нужны ограничения:

- `settimeout(секунды)` — после этого блокирующий вызов выбросит `socket.timeout` (в современном Python это `TimeoutError`);
- `create_connection(адрес, timeout=…)` — ограничивает установление соединения;
- `setblocking(False)` — вызов не ждёт и выбрасывает `BlockingIOError`, если данных пока нет.

```python
import errno
import socket

a, b = socket.socketpair()
b.settimeout(0.2)
try:
    b.recv(10)                                # nothing was sent: waits 0.2 s
except socket.timeout:
    print("recv timed out")

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
port = listener.getsockname()[1]
listener.close()                              # now nothing listens on this port
try:
    socket.create_connection(("127.0.0.1", port), timeout=1)
except ConnectionRefusedError as e:
    print("refused:", errno.errorcode[e.errno])

a.setblocking(False)
try:
    a.recv(10)
except BlockingIOError:
    print("non-blocking socket: would block")
```

```text
recv timed out
refused: ECONNREFUSED
non-blocking socket: would block
```

Отказ в соединении (`ConnectionRefusedError`, ECONNREFUSED) означает, что по адресу никто не слушает, — это быстрый ответ, а не таймаут. Если же пакеты пропадают молча (межсетевой экран, недоступный маршрут), `connect` будет ждать до таймаута. Помни: таймаут `settimeout` относится к одному вызову, а не к операции целиком (см. подвох в [экспертной теории](expert.ru.md) и [упражнения](exercises.ru.md)).

## Много клиентов: три подхода

1. **Поток на клиента.** Просто, но потоков много и они стоят памяти; общие данные нужно защищать блокировками.
2. **Мультиплексирование** (`select`, `poll`, `epoll`, модуль `selectors`): один поток спрашивает у ядра, какие сокеты готовы, и обрабатывает только их.
3. **Асинхронный ввод-вывод** (`asyncio`): тот же принцип, но код пишется как последовательный с `await`.

Три клиента, один поток, `selectors`:

```python
import selectors
import socket

sel = selectors.DefaultSelector()
listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
listener.setblocking(False)
sel.register(listener, selectors.EVENT_READ, "accept")
clients = [socket.create_connection(listener.getsockname()) for _ in range(3)]   # three clients, one thread


def handle_events(replies):
    for key, _ in sel.select(timeout=0.5):
        if key.data == "accept":
            conn, _ = listener.accept()
            conn.setblocking(False)
            sel.register(conn, selectors.EVENT_READ, "client")
        else:
            data = key.fileobj.recv(100)
            if data:
                key.fileobj.sendall(data.upper())
                replies.append(data)
            else:
                sel.unregister(key.fileobj)
                key.fileobj.close()


replies = []
while len(sel.get_map()) < 4:                 # the listener plus three accepted connections
    handle_events(replies)
for i, c in enumerate(clients):
    c.sendall(f"client {i}".encode())
while len(replies) < 3:
    handle_events(replies)
print(sorted(replies))
print([c.recv(100) for c in clients])
for c in clients:
    c.close()
```

```text
[b'client 0', b'client 1', b'client 2']
[b'CLIENT 0', b'CLIENT 1', b'CLIENT 2']
```

Сокеты неблокирующие, а цикл реагирует на события: «на прослушивающем сокете есть новое соединение», «на клиентском сокете пришли данные».

Тот же сервер на `asyncio`:

```python
import asyncio


async def handle(reader, writer):
    while data := await reader.read(100):
        writer.write(data.upper())
        await writer.drain()
    writer.close()


async def main():
    server = await asyncio.start_server(handle, "127.0.0.1", 0)
    port = server.sockets[0].getsockname()[1]

    async def client(name):
        reader, writer = await asyncio.open_connection("127.0.0.1", port)
        writer.write(name.encode())
        await writer.drain()
        reply = await reader.read(100)
        writer.close()
        return reply

    print(await asyncio.gather(*(client(f"task {i}") for i in range(3))))   # 3 connections, 1 thread
    server.close()
    await server.wait_closed()


asyncio.run(main())
```

```text
[b'TASK 0', b'TASK 1', b'TASK 2']
```

Здесь три соединения обслуживает один поток; `await reader.read(...)` отдаёт управление, пока данных нет. Для массовых соединений (тысячи и больше) выбирают подход 2 или 3.

## Опции сокета

`setsockopt` и `getsockopt` настраивают поведение на уровне ядра:

```python
import socket

s = socket.socket()
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY))           # Nagle's algorithm is on by default
s.setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
print(s.getsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY) != 0)
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
print(s.getsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR) != 0)
print(s.getsockopt(socket.SOL_SOCKET, socket.SO_TYPE) == socket.SOCK_STREAM, s.family.name)
s.close()
```

```text
0
True
True
True AF_INET
```

- `TCP_NODELAY` отключает [алгоритм Нейгла](../03-tcp-and-udp/basics.ru.md): мелкие записи уходят сразу, что важно для интерактивных протоколов (по умолчанию он включён, то есть `TCP_NODELAY` равен 0).
- `SO_REUSEADDR` разрешает перезапустить сервер, пока старые соединения в состоянии `TIME_WAIT`.
- `SO_RCVBUF` и `SO_SNDBUF` задают размеры буферов (влияют на окно TCP).
- `SO_KEEPALIVE` включает проверку живости простаивающего соединения.

## Лучшие практики

- Всегда ставь таймауты на соединение и чтение, а для операции целиком — общий дедлайн.
- Используй `sendall` и читай ровно нужное число байтов; не полагайся на размеры чтений.
- Закрывай сокеты в `with` или `finally`.
- Проверяй `b""` в `recv`.
- Для многих клиентов бери `selectors` или `asyncio`, а не поток на клиента.
- Для готовых протоколов используй готовые библиотеки; сокеты — для своего протокола и понимания.

## Частые ошибки

- ❌ Один `recv(1024)` на одно сообщение → ✅ кадрирование и цикл чтения.
- ❌ Блокирующий сокет в цикле событий → ✅ `setblocking(False)` или асинхронный API.
- ❌ Отсутствие таймаутов → ✅ зависание при исчезновении собеседника без закрытия соединения.
- ❌ Ловить только `ConnectionResetError` → ✅ ловить `OSError`/`ConnectionError`: ошибки бывают разными.

## Сравнение с другими треками

- В [Python](../../../python/overview.ru.md) `asyncio` строится на тех же системных механизмах мультиплексирования; сокеты и протоколы там скрыты в `StreamReader` и `StreamWriter`.
- В [Linux](../../../linux/overview.ru.md) состояние сокетов видно командами `ss` и `netstat`, а лимиты (открытые файлы, `net.core.somaxconn`) настраиваются через `ulimit` и `sysctl`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP/2](../07-http2-http3/overview.ru.md)

## Источники

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: asyncio streams](https://docs.python.org/3/library/asyncio-stream.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)
