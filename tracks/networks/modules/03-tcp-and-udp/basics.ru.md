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
updated: 2026-12-24
---

# TCP и UDP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 02](../02-ip-and-routing/basics.ru.md) показал, как пакет находит путь к машине, но IP не гарантирует доставку и не знает, какой программе отдать данные. Транспортный уровень добавляет порты и, у TCP, надёжность. К концу модуля читатель умеет:

- объяснить роль порта и четвёрки адресов соединения;
- написать TCP-клиент и сервер и справиться с потоком байтов без границ сообщений;
- описать тройное рукопожатие и поля заголовка TCP;
- выбрать между TCP и UDP.

## Модель: телефонный звонок и открытка

**TCP** похож на телефонный звонок: сначала соединяются (**тройное рукопожатие** — SYN, SYN-ACK, ACK), затем говорят, слышат подтверждения и повторяют недослышанное, а в конце вешают трубку. Это надёжный упорядоченный **поток байтов**: что отправлено, придёт целиком и по порядку, но границ «сообщений» в нём нет. **UDP** — открытка: отправил, не зная, дойдёт ли, соединения нет, зато задержка минимальна, а границы датаграмм сохраняются. **Порт** — 16-битный номер программы на машине; соединение однозначно задаёт четвёрка (IP и порт источника, IP и порт назначения), поэтому тысячи клиентов подключаются к одному порту 443. Сокет — программный интерфейс к транспортному уровню.

```mermaid
sequenceDiagram
  participant C as Клиент
  participant S as Сервер
  C->>S: SYN (seq=x)
  S->>C: SYN-ACK (seq=y, ack=x+1)
  C->>S: ACK (ack=y+1)
  C->>S: данные
  S->>C: подтверждение (ACK)
  C->>S: FIN
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`socket`, `struct`, `threading`). Запуск: `python app.py`. Сервер и клиент работают в одном процессе на адресе `127.0.0.1`, порт выбирает ядро.

## Сценарий: протокол сообщений поверх TCP и сравнение с UDP

Клиент отправляет серверу три сообщения разной длины (3, 14 и 100 000 байт), сервер отвечает каждому тем же текстом в верхнем регистре. Так как TCP — поток байтов без границ сообщений, перед каждым сообщением идёт длина в четыре байта. Затем те же размеры проверяются на UDP, где граница сообщения сохраняется, но нет гарантий доставки.

`app.py`:

```python
import socket
import struct
import threading

def recv_exact(sock, n):
    """Read exactly n bytes; TCP may deliver them in any number of pieces."""
    buf = b""
    while len(buf) < n:
        chunk = sock.recv(n - len(buf))
        if not chunk:
            raise ConnectionError("peer closed before the message ended")
        buf += chunk
    return buf

def send_msg(sock, payload):
    sock.sendall(struct.pack("!I", len(payload)) + payload)   # 4-byte length prefix

def recv_msg(sock):
    (length,) = struct.unpack("!I", recv_exact(sock, 4))
    return recv_exact(sock, length)

# --- TCP: a framed echo server -------------------------------------------
srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
srv.bind(("127.0.0.1", 0))
srv.listen()
port = srv.getsockname()[1]
seen = []

def serve():
    conn, _ = srv.accept()
    with conn:
        try:
            while True:
                msg = recv_msg(conn)
                seen.append(msg)
                send_msg(conn, msg.upper())
        except ConnectionError:
            pass                                   # client closed: end of stream

t = threading.Thread(target=serve)
t.start()
cli = socket.create_connection(("127.0.0.1", port))
for text in (b"one", b"second message", b"x" * 100_000):
    send_msg(cli, text)
replies = [recv_msg(cli) for _ in range(3)]
cli.close()
t.join()
srv.close()
print("server saw", [len(m) for m in seen], "bytes per message")
print("replies:", replies[0], replies[1], len(replies[2]))

# --- UDP: boundaries are kept, size limits and losses are not hidden -----
rx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
rx.bind(("127.0.0.1", 0))
tx = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
for d in (b"hello", b"abc", b"seven!!"):
    tx.sendto(d, rx.getsockname())
print("three sends, three receives:", [len(rx.recvfrom(1024)[0]) for _ in range(3)])

tx.sendto(b"0123456789", rx.getsockname())
print("small buffer cuts a datagram:", rx.recvfrom(4)[0])

try:
    tx.sendto(b"x" * 70_000, rx.getsockname())
except OSError as e:
    print("datagram over 65507 bytes:", type(e).__name__)
```

```text
server saw [3, 14, 100000] bytes per message
replies: b'ONE' b'SECOND MESSAGE' 100000
three sends, three receives: [5, 3, 7]
small buffer cuts a datagram: b'0123'
datagram over 65507 bytes: OSError
```

### Разбор

- Сервер увидел три сообщения нужной длины (`[3, 14, 100000]`), хотя 100 000 байт не умещаются в один сегмент и TCP передаёт их порциями. Функция `recv_exact` читает в цикле, пока не наберёт заданное число байт: `recv` возвращает столько, сколько пришло, и может вернуть меньше запрошенного.
- Префикс длины превращает поток в последовательность сообщений: сначала читают 4 байта длины, затем столько байт тела. Другой способ — разделитель (как перевод строки в HTTP/1.1); выбор зависит от того, может ли разделитель встретиться в данных.
- Когда клиент закрывает соединение, `recv` возвращает пустую строку: `recv_exact` превращает это в `ConnectionError`, и сервер завершает цикл. Для TCP пустой результат означает конец потока.
- UDP сохраняет границы: три отправки — три приёма с длинами `[5, 3, 7]`. Но буфер приёма меньше датаграммы обрезает её без ошибки (`b'0123'`), а датаграмма больше 65 507 байт отвергается (`OSError`). Если получателя нет или пакет потерян, отправитель ничего не узнает: надёжность в UDP — задача приложения.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| веб, API, базы данных, почта | TCP: надёжность и порядок | UDP без своей надёжности |
| DNS-запрос, измерения, игры, видеозвонки | UDP: малая задержка, потеря терпима | TCP: ожидание повтора мешает |
| передача сообщений по TCP | префикс длины или разделитель | «один `send` = один `recv`» |
| надёжность поверх UDP, меньше задержек при установке | QUIC ([модуль 07](../07-http2-http3/overview.ru.md)) | свои повторы без опыта |
| широковещательная рассылка в сети | UDP (broadcast, multicast) | TCP: только точка-точка |
| ограничение скорости отправки | управление перегрузкой ([модуль 10](../10-congestion-control/overview.ru.md)) | отправка без оглядки на сеть |

Сравнение с аналогами: TCP даёт надёжность ценой установки соединения (один обмен) и ожидания повторов при потере: один потерянный сегмент задерживает все следующие (head-of-line blocking). UDP быстрее в начале и не задерживает, но повторы, порядок и защита от перегрузки остаются приложению. QUIC строит надёжный транспорт поверх UDP и обходит часть ограничений TCP. Подробнее об API сокетов — в [модуле 08](../08-sockets/overview.ru.md), о протоколах поверх TCP — в [HTTP](../05-http/overview.ru.md).

## Попробуйте сами

1. Вызовите `listen`, но не вызывайте `accept`, и подключите клиента. Удастся ли `connect`?
2. Отправьте по UDP пустую датаграмму `b""`. Что вернёт `recvfrom`?
3. Уберите префикс длины и читайте `recv(1024)` без цикла. Что может пойти не так?

<details>
<summary>Ответы</summary>

1. Да: рукопожатие выполняет ядро, и соединение ставится в очередь ожидания (backlog). Данные будут ждать, пока приложение не вызовет `accept`; из-за этого «соединился» не значит «сервер обрабатывает».
2. `b''` и адрес: пустая датаграмма допустима и сообщает о себе. В TCP пустой результат `recv` означает совсем другое — закрытие соединения.
3. Размер порции не соответствует размеру сообщения: два сообщения могут слиться в одну порцию, а большое — разделиться на несколько. Результат зависит от тайминга, поэтому программа может работать на тестах и ломаться под нагрузкой.

</details>

## Итоги

- Порт выбирает программу; соединение определяется четвёркой адресов и портов.
- TCP — надёжный упорядоченный поток байтов без границ сообщений: границы вводит приложение (длина, разделитель).
- Соединение начинается тройным рукопожатием (SYN, SYN-ACK, ACK); пустой `recv` означает конец потока.
- UDP хранит границы датаграмм, но не гарантирует доставку, порядок и размер приёма.
- Выбор между TCP и UDP — это выбор между надёжностью и задержкой.

**Дальше:** как человеческие имена превращаются в адреса — DNS в [модуле 04](../04-dns/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Уровни и модели](../01-layers-and-model/overview.ru.md), [IP и маршрутизация](../02-ip-and-routing/overview.ru.md)

## Источники

- [RFC 9293: Transmission Control Protocol](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 768: User Datagram Protocol](https://www.rfc-editor.org/rfc/rfc768)
- [Python: модуль socket](https://docs.python.org/3/library/socket.html)
