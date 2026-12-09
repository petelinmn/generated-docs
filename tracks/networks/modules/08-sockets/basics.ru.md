---
title: "Программирование сокетов: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 08-sockets
part: 1
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Программирование сокетов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Любая библиотека для HTTP или базы данных в итоге вызывает те же системные функции. Если понимать сокеты, проще разбирать зависания, обрывы и «странные» ошибки соединения, а свои протоколы пишутся без догадок.

## Жизненный цикл

У **сервера** четыре шага: `socket` создаёт сокет, `bind` закрепляет за ним адрес и порт, `listen` переводит в режим прослушивания (ядро принимает рукопожатия [TCP](../03-tcp-and-udp/overview.ru.md) в очередь), `accept` забирает очередное установленное соединение и возвращает новый сокет для разговора с этим клиентом. У **клиента**: `socket`, `connect`, затем обмен данными. Сокет прослушивания и сокет соединения — разные объекты.

## Эхо-сервер

Сервер принимает одного клиента и отвечает его же данными в верхнем регистре. Порт `0` означает «любой свободный», его узнают через `getsockname`:

```python
import socket
import threading

server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(("127.0.0.1", 0))                 # port 0: the OS picks a free port
server.listen()
port = server.getsockname()[1]


def serve_one():
    conn, addr = server.accept()              # blocks until a client connects
    with conn:
        while data := conn.recv(1024):        # b"" means the peer closed its side
            conn.sendall(data.upper())


t = threading.Thread(target=serve_one)
t.start()

with socket.create_connection(("127.0.0.1", port)) as client:
    client.sendall(b"hello")
    print(client.recv(1024))
    client.sendall(b"sockets")
    print(client.recv(1024))
t.join()
server.close()
```

```text
b'HELLO'
b'SOCKETS'
```

Клиентская функция `socket.create_connection` сама разрешает имя ([DNS](../04-dns/overview.ru.md)) и подключается. Цикл `while data := conn.recv(1024)` работает, пока клиент не закроет соединение.

## Конец потока

Когда собеседник закрыл свою сторону, `recv` возвращает пустой `bytes` (`b""`). Это нормальное завершение, а не исключение. Закрытие бывает **половинным**: `shutdown(SHUT_WR)` говорит «я больше не пишу», но чтение остаётся открытым. Так клиент сообщает серверу, что запрос закончен, и всё ещё получает ответ:

```python
import socket
import threading

server = socket.socket()
server.bind(("127.0.0.1", 0))
server.listen()
received = []


def serve_one():
    conn, _ = server.accept()
    with conn:
        while chunk := conn.recv(1024):       # reads until the client signals "no more data"
            received.append(chunk)
        conn.sendall(b"got %d bytes" % sum(map(len, received)))   # the reply still goes through


t = threading.Thread(target=serve_one)
t.start()
with socket.create_connection(server.getsockname()) as client:
    client.sendall(b"abc")
    client.sendall(b"defg")
    client.shutdown(socket.SHUT_WR)           # half-close: I will not send more, but I can still read
    print(client.recv(1024))
    print(client.recv(1024))                  # the server closed too: end of stream
t.join()
server.close()
```

```text
b'got 7 bytes'
b''
```

Сервер читал, пока клиент не объявил конец данных, и только тогда ответил `got 7 bytes` (3 + 4 байта). Второй `recv` у клиента вернул `b""`: сервер закрыл соединение.

## TCP и UDP в API

`SOCK_STREAM` — TCP (поток, надёжно, с соединением), `SOCK_DGRAM` — UDP (датаграммы без гарантий; `sendto` и `recvfrom` без `connect` и `accept`). Примеры UDP — в [модуле про TCP и UDP](../03-tcp-and-udp/basics.ru.md).

## Ошибки новичков

- ❌ Считать, что один `send` соответствует одному `recv` → ✅ TCP не сохраняет границы сообщений ([продвинутая теория](advanced.ru.md)).
- ❌ Не проверять пустой результат `recv` → ✅ `b""` — конец потока; иначе цикл будет крутиться вечно.
- ❌ Использовать `send` и не проверять число отправленных байт → ✅ `sendall` отправит всё или выбросит исключение.
- ❌ Жёстко задавать порт сервера в тестах → ✅ порт `0` и `getsockname`.
- ❌ Забывать закрывать сокеты → ✅ контекстный менеджер `with`.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)

## Источники

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
