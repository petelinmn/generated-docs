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
updated: 2026-12-24
---

# Программирование сокетов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 03](../03-tcp-and-udp/basics.ru.md) объяснил TCP и UDP, а сокет — программный интерфейс к ним. Здесь разбирается, как устроена работа с сокетами в программе и как сервер обслуживает много клиентов. К концу модуля читатель умеет:

- описать жизненный цикл сокета: создание, привязка, ожидание, приём, обмен, закрытие;
- написать эхо-сервер и обработать конец потока;
- выбрать модель параллелизма: по одному, потоки, селектор;
- читать ошибки сокета.

## Модель: телефонная станция

**Сокет** (socket) — «розетка» для связи: объект, через который программа читает и пишет. Серверный сокет проходит шаги `bind` (привязать к адресу и порту), `listen` (начать принимать), `accept` (принять очередное соединение — получить новый сокет для конкретного клиента). Клиентский — `connect`. Дальше `send` и `recv`, в конце `close`. Операции по умолчанию **блокирующие**: `recv` ждёт данных, и пока он ждёт, поток ничего больше не делает. Для обслуживания многих клиентов есть три подхода: **по одному** (просто, но один молчащий клиент блокирует всех), **поток на соединение** (понятно, но дорого при тысячах клиентов), **мультиплексирование** (`select`/`epoll`): один поток спрашивает ядро, какие сокеты готовы, и работает только с ними. Аналогия — оператор станции: либо у каждого абонента свой оператор, либо один оператор следит за всеми лампочками сразу.

```mermaid
flowchart TB
  S["серверный сокет: bind, listen"] --> A["accept"]
  A --> C1["сокет клиента 1"]
  A --> C2["сокет клиента 2"]
  C1 --> R["recv / sendall"]
  C2 --> R
  R --> X["close"]
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`socket`, `selectors`, `threading`). Запуск: `python app.py`. Серверы слушают `127.0.0.1` на свободном порту; тайм-ауты в 0,1 с позволяют остановить серверы по флагу.

## Сценарий: сервер, которому мешает молчащий клиент

К эхо-серверу подключается клиент, который ничего не отправляет, а затем второй клиент с запросом `ping`. Три сервера по-разному организуют работу с соединениями: по одному клиенту за раз, поток на соединение и один поток с селектором (`selectors`), который спрашивает ядро, какие сокеты готовы. Проверяется, получит ли второй клиент ответ за 0,6 с. В конце — поведение сокета, у которого закрыта другая сторона.

`app.py`:

```python
import selectors
import socket
import threading

def listener():
    s = socket.socket()
    s.bind(("127.0.0.1", 0))
    s.listen()
    return s

def serial_server(srv, stop):
    """One client at a time: recv blocks while the first client is silent."""
    srv.settimeout(0.1)
    while not stop.is_set():
        try:
            conn, _ = srv.accept()
        except socket.timeout:
            continue
        with conn:
            while not stop.is_set():
                try:
                    conn.settimeout(0.1)
                    data = conn.recv(1024)
                except socket.timeout:
                    continue
                if not data:
                    break
                conn.sendall(data.upper())

def threaded_server(srv, stop):
    srv.settimeout(0.1)

    def handle(conn):
        with conn:
            conn.settimeout(0.1)
            while not stop.is_set():
                try:
                    data = conn.recv(1024)
                except socket.timeout:
                    continue
                if not data:
                    return
                conn.sendall(data.upper())

    while not stop.is_set():
        try:
            conn, _ = srv.accept()
        except socket.timeout:
            continue
        threading.Thread(target=handle, args=(conn,), daemon=True).start()

def selector_server(srv, stop):
    """One thread, many sockets: ask the OS which ones are ready."""
    sel = selectors.DefaultSelector()
    srv.setblocking(False)
    sel.register(srv, selectors.EVENT_READ)
    while not stop.is_set():
        for key, _ in sel.select(timeout=0.1):
            if key.fileobj is srv:
                conn, _ = srv.accept()
                conn.setblocking(False)
                sel.register(conn, selectors.EVENT_READ)
            else:
                conn = key.fileobj
                data = conn.recv(1024)
                if data:
                    conn.sendall(data.upper())
                else:
                    sel.unregister(conn)
                    conn.close()
    sel.close()

def second_client_served(server):
    srv = listener()
    stop = threading.Event()
    t = threading.Thread(target=server, args=(srv, stop))
    t.start()
    port = srv.getsockname()[1]
    silent = socket.create_connection(("127.0.0.1", port))   # connects, says nothing
    second = socket.create_connection(("127.0.0.1", port), timeout=0.6)
    second.sendall(b"ping")
    try:
        answer = second.recv(1024)
    except socket.timeout:
        answer = None
    for s in (silent, second):
        s.close()
    stop.set()
    t.join()
    srv.close()
    return answer

for name, server in (("one client at a time", serial_server),
                     ("thread per connection", threaded_server),
                     ("selector, one thread", selector_server)):
    print(f"{name:22} second client gets:", second_client_served(server))

# a socket that nobody reads from: the sender notices only through errors
a, b = socket.socketpair()
b.close()
try:
    a.sendall(b"data")
    a.sendall(b"more")
except OSError as e:
    print("write to a closed peer:", type(e).__name__)
print("read from a closed peer:", a.recv(10))
a.close()
```

```text
one client at a time   second client gets: None
thread per connection  second client gets: b'PING'
selector, one thread   second client gets: b'PING'
write to a closed peer: BrokenPipeError
read from a closed peer: b''
```

### Разбор

- Сервер «по одному» не ответил второму клиенту (`None`): он занят первым соединением и ждёт его данных, а `accept` следующего не вызывает. Второй клиент подключился (ядро приняло соединение в очередь), но обслужен не будет, пока первый не закроется или не отправит данные.
- Поток на соединение (`b'PING'`) решает проблему: каждый клиент обрабатывается своим потоком, блокировка одного не мешает другому. Цена — память и переключения: тысячи потоков тяжелы.
- Селектор (`b'PING'`) делает то же одним потоком: `select` ждёт готовности сразу многих сокетов и возвращает только готовые, поэтому ни один не блокирует остальные. Так устроены `asyncio` и большинство высоконагруженных серверов.
- Закрытие сокета собеседником видно двумя способами: запись вызывает `BrokenPipeError`, а чтение возвращает пустую строку (`b''`). Обе реакции нужно обрабатывать: пустое чтение — штатный конец потока.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| учебный пример, простая утилита | блокирующие сокеты, один клиент | сложный фреймворк |
| десятки клиентов с долгими вызовами | поток на соединение | селектор: усложняет код |
| тысячи соединений, много ожидания | селектор или `asyncio` | поток на соединение |
| нагрузка на процессор в обработчике | пул процессов или потоков вместе с селектором | вычисления в потоке селектора |
| готовый протокол | библиотека HTTP/gRPC/WebSocket | свой протокол на сокетах |
| надёжность без своих повторов | TCP ([модуль 03](../03-tcp-and-udp/basics.ru.md)) | UDP без нужды |

Сравнение с аналогами: Блокирующая модель проста, но масштабируется числом потоков. Событийная модель (селектор, `asyncio`, Node.js, Go-горутины с планировщиком поверх неё) выдерживает десятки тысяч соединений на одном потоке, но требует неблокирующего кода: один долгий вызов задерживает всех. Реальные серверы ([HTTP](../05-http/overview.ru.md), [WebSocket и RPC](../09-realtime-and-rpc/overview.ru.md)) строят протокол поверх этих сокетов; управление буферами и отправкой связано с [управлением перегрузкой](../10-congestion-control/overview.ru.md). Асинхронный код на Python разбирает [asyncio](../../../python/overview.ru.md).

## Попробуйте сами

1. Закройте молчащего клиента после подключения второго. Получит ли второй клиент ответ у сервера «по одному»?
2. Что произойдёт на сервере с селектором, если `recv` в обработчике заменить на блокирующий вызов, который долго ждёт?
3. Что возвращает `recv` после закрытия собеседника и чем это отличается от ошибки?

<details>
<summary>Ответы</summary>

1. Да: сервер обнаружит закрытие (пустой `recv`), выйдет из цикла и примет следующее соединение; второй клиент получит `b'PING'`. Порядок обслуживания определяется тем, кто занял сервер.
2. Все клиенты остановятся: в одном потоке долгий блокирующий вызов задерживает обработку остальных. Поэтому в событийных серверах долгие операции выносят в потоки или делают неблокирующими.
3. Пустую строку `b''`: это штатный конец потока (собеседник закрыл отправку), а не ошибка. Ошибками являются `ConnectionResetError`, `BrokenPipeError` и тайм-ауты.

</details>

## Итоги

- Сокет — интерфейс программы к TCP или UDP: `bind`, `listen`, `accept`, `connect`, `send`, `recv`, `close`.
- Операции блокирующие: молчащий клиент может остановить простой сервер.
- Для многих клиентов применяют потоки или селектор (мультиплексирование).
- Пустой `recv` — конец потока; запись в закрытое соединение вызывает ошибку.
- Для реальных протоколов берут готовые библиотеки поверх сокетов.

**Дальше:** как строятся двусторонние и удалённые вызовы — WebSocket, SSE и RPC в [модуле 09](../09-realtime-and-rpc/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)

## Источники

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: Socket Programming HOWTO](https://docs.python.org/3/howto/sockets.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
