---
title: "Программирование сокетов: экспертная теория"
lang: ru
track: networks
kind: module
doc: expert
slug: 08-sockets
part: 3
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Программирование сокетов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Примеры в этом файле проверены в Linux; поведение ошибок (RST, `EADDRINUSE`, `SIGPIPE`) в других ОС может отличаться.

## Под капотом

Сокет — файловый дескриптор, за которым в ядре стоят структура соединения и два буфера: **отправки** (данные, которые приложение уже передало, но получатель ещё не подтвердил) и **приёма** (пришедшие данные, которые приложение не успело прочитать). `send` кладёт данные в буфер отправки и возвращается; сетевой стек отправляет их сам, согласуя скорость с окном получателя и [управлением перегрузкой](../../overview.ru.md). Если буфер заполнен, блокирующий `send` ждёт, а неблокирующий возвращает частичный результат или `BlockingIOError`. `recv` забирает данные из буфера приёма; когда он пуст, блокирующий вызов ждёт.

У прослушивающего сокета ядро держит две очереди: незавершённых рукопожатий (получен SYN) и **очередь принятых** соединений, уже установленных, но ещё не взятых вызовом `accept`. Аргумент `listen(backlog)` ограничивает вторую очередь (ядро дополнительно ограничивает его системным пределом, `net.core.somaxconn` в Linux). Если приложение не успевает вызывать `accept`, очередь переполняется, и новые клиенты видят задержки или отказы.

Мультиплексирование устроено так: приложение регистрирует дескрипторы в ядре (`epoll` в Linux, `kqueue` в BSD и macOS, `IOCP` в Windows) и ждёт событий. В отличие от `select`, который заново передаёт ядру весь набор дескрипторов при каждом вызове, `epoll` хранит набор в ядре, поэтому цена ожидания не растёт линейно с числом соединений.

## Справочник

### Основные вызовы Python

| Вызов | Назначение |
|---|---|
| `socket.socket(family, type)` | создать сокет (`AF_INET`, `AF_INET6`, `AF_UNIX`; `SOCK_STREAM`, `SOCK_DGRAM`) |
| `bind(addr)`, `listen(backlog)`, `accept()` | серверная сторона |
| `connect(addr)`, `socket.create_connection(addr, timeout)` | клиентская сторона; второй вызов сам разрешает имя и перебирает адреса |
| `send`, `sendall`, `sendto` | отправка (`send` — частично, `sendall` — целиком) |
| `recv(n)`, `recvfrom(n)`, `recv_into(buf)` | получение; `b""` — конец потока |
| `shutdown(how)` | половинное закрытие: `SHUT_RD`, `SHUT_WR`, `SHUT_RDWR` |
| `close()` | закрыть дескриптор |
| `settimeout(t)`, `setblocking(flag)` | режим ожидания |
| `getsockname()`, `getpeername()` | свой и чужой адрес |
| `socket.socketpair()` | пара связанных сокетов (удобно для тестов) |
| `socket.getaddrinfo(host, port)` | разрешение имён в адреса ([DNS](../04-dns/overview.ru.md)) |

### Частые опции

| Опция | Уровень | Назначение |
|---|---|---|
| `SO_REUSEADDR` | `SOL_SOCKET` | занять адрес, пока старые соединения в `TIME_WAIT` |
| `SO_KEEPALIVE` | `SOL_SOCKET` | периодическая проверка простаивающего соединения |
| `SO_RCVBUF`, `SO_SNDBUF` | `SOL_SOCKET` | размеры буферов |
| `SO_LINGER` | `SOL_SOCKET` | поведение `close` при непереданных данных |
| `TCP_NODELAY` | `IPPROTO_TCP` | отключить алгоритм Нейгла |
| `IPV6_V6ONLY` | `IPPROTO_IPV6` | сокет IPv6 принимает только IPv6 |

### Типичные ошибки

| Исключение (errno) | Когда |
|---|---|
| `ConnectionRefusedError` (ECONNREFUSED) | на адресе никто не слушает (получен RST на SYN) |
| `ConnectionResetError` (ECONNRESET) | собеседник сбросил соединение (RST) |
| `BrokenPipeError` (EPIPE) | запись в соединение, закрытое собеседником |
| `TimeoutError` / `socket.timeout` | истёк таймаут |
| `OSError` (EADDRINUSE) | адрес и порт заняты |
| `BlockingIOError` (EAGAIN) | неблокирующая операция пока невозможна |
| `socket.gaierror` | не удалось разрешить имя |

## Подвохи

### Закрытие с непрочитанными данными — RST

Если закрыть сокет, в буфере приёма которого остались непрочитанные данные, ядро отправляет не обычное закрытие (FIN), а сброс (RST). Собеседник получает ошибку вместо конца потока, а данные, которые он ещё не успел прочитать, могут быть потеряны:

```python
import socket
import threading
import time

listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()


def server():
    conn, _ = listener.accept()
    time.sleep(0.2)                            # the client's data is already in our receive buffer
    conn.close()                               # closing with unread data makes the kernel send RST, not FIN


t = threading.Thread(target=server)
t.start()
client = socket.create_connection(listener.getsockname())
client.sendall(b"unread data")
time.sleep(0.5)
try:
    print(client.recv(10))
except ConnectionResetError:
    print("connection reset by peer")
t.join()
client.close()
listener.close()
```

```text
connection reset by peer
```

Типичный случай — сервер отвечает ошибкой и закрывает соединение, не дочитав запрос: клиент видит «connection reset» вместо ответа. Нужно дочитать запрос или использовать `shutdown(SHUT_WR)`, а потом дождаться конца потока.

### Запись в закрытое соединение

```python
import socket

a, b = socket.socketpair()
b.close()                                     # the peer is gone
try:
    for _ in range(3):
        a.sendall(b"x" * 1000)                # the first send may succeed, a later one fails
except OSError as e:
    print(type(e).__name__, isinstance(e, BrokenPipeError))
```

```text
BrokenPipeError True
```

Первая запись может «проскочить» (данные ушли в буфер), а ошибка придёт при следующей. В C-программах без обработки сигнала SIGPIPE процесс может завершиться; Python по умолчанию игнорирует этот сигнал и выбрасывает исключение.

### Адрес занят

```python
import errno
import socket

first = socket.socket()
first.bind(("127.0.0.1", 0))
first.listen()
second = socket.socket()
try:
    second.bind(first.getsockname())           # the port is taken by an active listener
except OSError as e:
    print(errno.errorcode[e.errno])
first.close()
second.close()
```

```text
EADDRINUSE
```

Два активных слушателя не могут занять один порт. `SO_REUSEADDR` помогает с `TIME_WAIT` после перезапуска сервера, но не с работающим соседом.

### Таймаут относится к одному вызову

```python
import socket
import threading
import time

a, b = socket.socketpair()


def trickle():
    for byte in b"hello":
        a.sendall(bytes([byte]))
        time.sleep(0.1)                        # one byte per 100 ms: 0.5 s in total


t = threading.Thread(target=trickle)
t.start()
b.settimeout(0.25)                             # the limit applies to each recv, not to the whole read
start = time.monotonic()
data = b""
while len(data) < 5:
    data += b.recv(5 - len(data))
print(data, "took longer than the timeout:", time.monotonic() - start > 0.25)
t.join()
```

```text
b'hello' took longer than the timeout: True
```

`settimeout(0.25)` не помешал чтению длиной в полсекунды: каждый `recv` получал байт раньше, чем истекали 0,25 с. Общий лимит операции нужно считать самому (см. [упражнение 3](exercises.ru.md)).

### Прочее

- `send` на блокирующем сокете может записать часть данных при прерывании сигналом; `sendall` повторяет вызов сам, но при ошибке не сообщает, сколько байтов уже ушло.
- `recv(n)` с большим `n` не гарантирует, что вернутся все `n` байтов; нужен цикл.
- `accept` на неблокирующем сокете принимает по одному соединению за вызов; в цикле событий нужно принимать до `BlockingIOError`.
- Обрыв по сети (кабель, NAT) без RST и FIN блокирующий `recv` не заметит: без таймаута или keepalive он ждёт вечно.
- Мелкие записи подряд плюс [алгоритм Нейгла и отложенное подтверждение](../03-tcp-and-udp/basics.ru.md) дают задержки порядка десятков миллисекунд: для интерактивных протоколов включают `TCP_NODELAY` и склеивают записи.

## Компромиссы и альтернативы

- **Потоки против асинхронного ввода-вывода**: потоки проще, но дороже по памяти и переключениям; `asyncio` масштабируется на тысячи соединений, но требует асинхронных библиотек и не терпит блокирующих вызовов в цикле.
- **Свой протокол на сокетах против готового** (HTTP, gRPC): свой даёт контроль и минимальные накладные расходы, но вы сами отвечаете за кадрирование, версии, безопасность и диагностику.
- **TCP против UDP**: TCP даёт надёжность и порядок, UDP — задержку и контроль; QUIC ([HTTP/3](../07-http2-http3/overview.ru.md)) строит надёжность поверх UDP.
- **`epoll` против `io_uring`** (Linux): `io_uring` снижает число системных вызовов, но сложнее и подходит для особо нагруженных систем.

## Вопросы с собеседований

**1. Чем сокет прослушивания отличается от сокета соединения?**

<details><summary>Ответ</summary>

Сокет прослушивания принимает входящие соединения (`accept`) и сам данных не передаёт. `accept` возвращает новый сокет, привязанный к конкретному клиенту, по которому идёт обмен.

</details>

**2. Что вернёт `recv` в конце потока и что означает `send` в закрытый сокет?**

<details><summary>Ответ</summary>

`recv` вернёт пустые байты (`b""`) — собеседник закрыл свою сторону. Запись в закрытое собеседником соединение приводит к `BrokenPipeError` или `ConnectionResetError`.

</details>

**3. Почему один `send` не соответствует одному `recv`?**

<details><summary>Ответ</summary>

TCP — поток байтов без границ: данные могут быть разбиты и склеены по пути. Границы сообщений нужно задавать самому: префикс длины, разделитель, фиксированный размер.

</details>

**4. Что делает `listen(backlog)`?**

<details><summary>Ответ</summary>

Переводит сокет в режим прослушивания и ограничивает очередь уже установленных соединений, которые ждут `accept` (ядро дополнительно ограничивает значение системным пределом).

</details>

**5. Зачем нужен `SO_REUSEADDR`?**

<details><summary>Ответ</summary>

Позволяет занять адрес и порт, пока на них есть старые соединения в состоянии `TIME_WAIT`: без него перезапуск сервера может завершиться `EADDRINUSE`.

</details>

**6. Что такое половинное закрытие и зачем оно?**

<details><summary>Ответ</summary>

`shutdown(SHUT_WR)` сообщает собеседнику «данных больше не будет» (он получит конец потока), но оставляет чтение открытым. Так клиент завершает запрос и ещё получает ответ.

</details>

**7. Чем `select` и `epoll` различаются?**

<details><summary>Ответ</summary>

`select` при каждом вызове получает весь набор дескрипторов и просматривает его, цена растёт с числом соединений. `epoll` хранит набор в ядре и возвращает только готовые дескрипторы, поэтому масштабируется на тысячи соединений.

</details>

**8. (С подвохом) Сервер ответил клиенту ошибкой и сразу закрыл сокет, а клиент получил «connection reset» без ответа. Почему?**

<details><summary>Ответ</summary>

Сервер не дочитал запрос клиента: закрытие сокета с непрочитанными данными посылает RST вместо FIN, и ответ, ещё не прочитанный клиентом, пропадает. Нужно дочитать запрос или сделать `shutdown(SHUT_WR)` и дождаться конца потока.

</details>

**9. (С подвохом) Выставлен `settimeout(5)`, а чтение 100 байтов от медленного отправителя длится минуту. Почему таймаут не сработал?**

<details><summary>Ответ</summary>

Таймаут применяется к каждому вызову `recv` отдельно: пока байты приходят чаще чем раз в пять секунд, ни один вызов не истекает. Общий дедлайн нужно считать самому.

</details>

**10. Как сервер обслуживает 10 000 клиентов без 10 000 потоков?**

<details><summary>Ответ</summary>

Неблокирующие сокеты и мультиплексирование (`epoll`, `selectors`) или асинхронный ввод-вывод (`asyncio`): один поток ждёт событий и обрабатывает только готовые сокеты.

</details>

**11. Как узнать, что собеседник пропал без закрытия соединения?**

<details><summary>Ответ</summary>

Блокирующий `recv` сам этого не заметит. Нужны таймаут на чтение, пинги прикладного протокола или `SO_KEEPALIVE`.

</details>

**12. Что такое `TCP_NODELAY` и когда его включают?**

<details><summary>Ответ</summary>

Отключает алгоритм Нейгла (накопление мелких записей до подтверждения): записи уходят сразу. Включают для интерактивных протоколов с мелкими сообщениями, где важна задержка.

</details>

## Шпаргалка

- Сервер: `socket → bind → listen → accept`; клиент: `socket → connect`. Порт `0` — любой свободный.
- TCP — поток байтов: кадрируй сообщения; читай циклом ровно N байтов; `sendall`.
- `recv` → `b""` = конец потока; `shutdown(SHUT_WR)` = половинное закрытие.
- Закрытие с непрочитанными данными = RST. Запись в закрытое = `BrokenPipeError`.
- Таймаут — на вызов, не на операцию. Для многих клиентов: `selectors` или `asyncio`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [HTTP/2](../07-http2-http3/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Python: socket](https://docs.python.org/3/library/socket.html)
- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Linux man: listen(2)](https://man7.org/linux/man-pages/man2/listen.2.html)
- [Linux man: epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [Linux man: socket(7)](https://man7.org/linux/man-pages/man7/socket.7.html)
- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
