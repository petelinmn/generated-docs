---
title: "Ввод-вывод и асинхронность: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ввод-вывод и асинхронность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сервер в одном потоке

```python
import selectors, socket

selector = selectors.DefaultSelector()
server = socket.create_server(("127.0.0.1", 0))
server.setblocking(False)

def accept(sock):
    conn, _ = sock.accept()
    conn.setblocking(False)
    selector.register(conn, selectors.EVENT_READ, echo)

def echo(conn):
    data = conn.recv(100)
    if data:
        conn.send(data.upper())
    else:
        selector.unregister(conn)
        conn.close()

selector.register(server, selectors.EVENT_READ, accept)
clients = [socket.create_connection(server.getsockname()) for _ in range(3)]
for i, c in enumerate(clients):
    c.send(f"client{i}".encode())

answered = 0
while answered < 3:                                # one thread serves every connection
    for key, _ in selector.select(timeout=1):
        before = key.data
        before(key.fileobj)
        answered += before is echo
print([c.recv(100) for c in clients])
for c in clients: c.close()
server.close(); selector.close()
```

```text
[b'CLIENT0', b'CLIENT1', b'CLIENT2']
```

## asyncio

Корутины скрывают колбэки: `await` — это «зарегистрируй интерес и переключись».

```python
import asyncio, time

async def handle(reader, writer):
    data = await reader.readline()
    await asyncio.sleep(0.1)                      # simulated slow work
    writer.write(data.upper())
    await writer.drain()
    writer.close()

async def client(port, text):
    reader, writer = await asyncio.open_connection("127.0.0.1", port)
    writer.write(text + b"\n")
    reply = await reader.readline()
    writer.close()
    return reply.strip()

async def main():
    server = await asyncio.start_server(handle, "127.0.0.1", 0)
    port = server.sockets[0].getsockname()[1]
    start = time.perf_counter()
    async with server:
        replies = await asyncio.gather(*(client(port, b"hi") for _ in range(50)))
    return len(replies), replies[0], time.perf_counter() - start < 2

print(asyncio.run(main()))
```

```text
(50, b'HI', True)
```

## Кадрирование

Поверх потока байтов нужны длины или разделители.

```python
def frames(buffer):
    out = []
    while len(buffer) >= 2:
        size = int.from_bytes(buffer[:2], "big")
        if len(buffer) < 2 + size:
            break                                  # wait for the rest
        out.append(buffer[2:2 + size])
        buffer = buffer[2 + size:]
    return out, buffer

print(frames(b"\x00\x02hi\x00\x05wor"))
```

```text
([b'hi'], b'\x00\x05wor')
```

## Файлы на диске

Обычные файлы для `select` и `epoll` всегда «готовы», поэтому асинхронные библиотеки выполняют файловые операции в пуле потоков или через io_uring.

## Лучшие практики

- Ставить тайм-ауты на все сетевые операции.
- Ограничивать число одновременных операций.
- Учитывать обратное давление (`drain`).

## Частые ошибки

- ❌ Блокирующий клиент БД в async-коде → ✅ async-драйвер или `to_thread`.
- ❌ Писать в сокет без ограничения → ✅ медленный получатель раздует буфер.

## Сравнение с другими треками

Node.js, nginx и Redis построены вокруг цикла событий; классические серверы — поток или процесс на соединение.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [JavaScript: цикл событий](../../../javascript/overview.ru.md)

## Источники

- [Python: asyncio — Streams](https://docs.python.org/3/library/asyncio-stream.html)
- [Python: asyncio — Developing with asyncio](https://docs.python.org/3/library/asyncio-dev.html)
