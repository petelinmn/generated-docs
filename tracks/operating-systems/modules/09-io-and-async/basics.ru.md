---
title: "Ввод-вывод и асинхронность: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Ввод-вывод и асинхронность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Потоки из [модуля 02](../02-processes-and-threads/basics.ru.md) легко блокируются на медленном вводе-выводе: поток ждёт сеть и ничего не делает. Модуль объясняет, как обслужить много медленных соединений малым числом потоков. К концу модуля читатель умеет:

- отличать блокирующий и неблокирующий ввод-вывод;
- оценить число одновременных операций по закону Литтла;
- написать цикл на селекторе, который обслуживает много сокетов одним потоком.

## Модель: официант и гости

**Блокирующий** вызов (`recv`) останавливает поток, пока не придут данные. Аналогия — официант, который стоит у одного стола и ждёт заказа. **Неблокирующий** вызов сразу сообщает «данных нет» (`BlockingIOError`). Постоянно опрашивать так нельзя — получится «официант бегает по кругу», поэтому есть **селектор** (selector; системные вызовы `epoll`, `kqueue`, `select`): программа регистрирует интересующие её дескрипторы и засыпает до готовности любого из них. Один официант обслуживает много столов, пока на каждый заказ нужно мало времени. **Закон Литтла** — число одновременных запросов равно скорости поступления, умноженной на время обработки: 1000 запросов в секунду по 2 с дают 2000 одновременных.

```mermaid
flowchart LR
  S1["socket 1"] --> SEL["selector: sleeps until something is ready"]
  S2["socket 2"] --> SEL
  S3["socket N"] --> SEL
  SEL -->|"ready list"| L["one thread handles ready sockets"]
```

## Подготовка

Нужен обычный Python 3.12 или новее; пример использует только loopback (`127.0.0.1`) и запускается командой `python app.py`.

## Зачем это нужно

Сервер, тратящий по потоку на каждое медленное соединение, быстро упирается в память и планировщик.

По закону Литтла одновременно обслуживаемых запросов столько, сколько приходит за секунду, умноженное на время ожидания:

| Запросов в секунду | Ожидание на запрос | Потоков нужно (по одному на запрос) |
|---|---|---|
| 1000 | 50 мс | 50 |
| 1000 | 2 с | 2000 |

## Неблокирующий режим

Вместо ожидания вызов сразу сообщает, что данных нет.

```python
import socket

a, b = socket.socketpair()
b.setblocking(False)
try:
    b.recv(10)
except BlockingIOError:
    print("would block")
a.send(b"x")
import select
select.select([b], [], [], 1)
print(b.recv(10))
a.close(); b.close()
```

```text
would block
b'x'
```

## Селектор

Регистрируем интерес и спим, пока что-нибудь не станет готово.

```python
import selectors, socket

selector = selectors.DefaultSelector()
a, b = socket.socketpair()
b.setblocking(False)
selector.register(b, selectors.EVENT_READ, data="peer")

print(selector.select(timeout=0))              # nothing to read yet
a.send(b"ping")
for key, events in selector.select(timeout=1):
    print(key.data, key.fileobj.recv(100))
selector.close(); a.close(); b.close()
```

```text
[]
peer b'ping'
```

## Ошибки новичка

- ❌ Крутиться в цикле, опрашивая неблокирующий сокет → ✅ ждать селектором.
- ❌ Считать один `recv` одним сообщением → ✅ нужны кадры.
- ❌ Не обрабатывать пустой результат `recv` → ✅ это закрытие соединения.

## Сценарий: один поток обслуживает 200 соединений

Эхо-сервер на селекторе принимает 200 клиентских соединений через loopback и отвечает каждому, используя один поток. Потоков в программе считаются в конце.

`app.py`:

```python
import selectors
import socket
import threading

CLIENTS = 200
selector = selectors.DefaultSelector()

server = socket.socket()
server.bind(("127.0.0.1", 0))              # port 0: the OS picks a free port
server.listen(CLIENTS)
server.setblocking(False)
selector.register(server, selectors.EVENT_READ, "accept")
port = server.getsockname()[1]

clients = [socket.create_connection(("127.0.0.1", port)) for _ in range(CLIENTS)]

accepted = echoed = 0
for client in clients:
    client.send(b"ping")

# one thread serves every connection: sleep in select() until some socket is ready
while echoed < CLIENTS:
    for key, _ in selector.select(timeout=1):
        if key.data == "accept":
            conn, _ = server.accept()
            conn.setblocking(False)
            selector.register(conn, selectors.EVENT_READ, "serve")
            accepted += 1
        else:
            data = key.fileobj.recv(100)
            if data:
                key.fileobj.send(data.upper())     # echo in upper case
                echoed += 1
            else:
                selector.unregister(key.fileobj)
                key.fileobj.close()

replies = {c.recv(10) for c in clients}
print("accepted:", accepted, "| echoed:", echoed, "| distinct replies:", replies)
print("threads in the program:", threading.active_count())
```

```text
accepted: 200 | echoed: 200 | distinct replies: {b'PING'}
threads in the program: 1
```

### Разбор

- Порт 0 просит ОС выбрать свободный порт: так примеры не мешают друг другу.
- Сервер один раз зарегистрировал сокеты в селекторе и засыпал в `select()` до готовности: когда пришло соединение, он принимал его, когда пришли данные — отвечал. Все 200 клиентов обслужены, ответ каждому — `b'PING'`.
- Поток в программе остался один (`threading.active_count()` равен 1): модель «поток на соединение» потребовала бы 200 потоков и стеков.
- Селектор уместен, пока обработка каждого события коротка; медленное вычисление в обработчике задержало бы всех остальных, поэтому тяжёлую работу выносят в отдельные потоки или процессы.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| тысячи долгих соединений, мало работы на событие | селектор или асинхронность | поток на соединение |
| несколько медленных запросов к внешним службам | потоки | селектор: избыточно |
| тяжёлые вычисления на запрос | процессы или пул | селектор с вычислением в обработчике |
| протокол с сообщениями | буфер и разбиение на сообщения | считать один `recv` одним сообщением |
| проверка закрытия | пустой `recv` | игнорировать пустой ответ |

Сравнение с аналогами: Селектор — основа асинхронных рантаймов: цикл событий `asyncio` в [Python](../../../python/overview.ru.md), реактор в Node ([JavaScript](../../../javascript/overview.ru.md)), планировщик горутин в [Go](../../../golang/overview.ru.md), `async/await` в [C#](../../../csharp/modules/10-async-await/overview.ru.md). Модель «поток на соединение» проще для кода, но ограничена памятью и переключениями ([планирование](../03-cpu-scheduling/basics.ru.md)). Сетевые протоколы и сокеты подробно — в треке [сетей](../../../networks/overview.ru.md).

## Попробуйте сами

1. Сколько потоков нужно по закону Литтла для 500 запросов в секунду, если каждый занимает 0,2 с?
2. Что означает пустой результат `recv` на сокете?
3. Почему тяжёлое вычисление внутри обработчика селектора вредит всем соединениям?

<details>
<summary>Ответы</summary>

1. 100 одновременных запросов: 500 × 0,2 (раздел «Почему это важно»).
2. Собеседник закрыл соединение (раздел «Ошибки новичка»).
3. Поток один: пока он считает, он не возвращается к `select()`, и остальные сокеты ждут (сценарий).

</details>

## Итоги

- Блокирующий вызов останавливает поток; неблокирующий сообщает об отсутствии данных сразу.
- Селектор усыпляет программу до готовности любого из зарегистрированных дескрипторов.
- Закон Литтла: одновременность = скорость × время.
- Один поток с селектором обслуживает сотни соединений, если события обрабатываются быстро.
- Один `recv` не равен одному сообщению: протокол требует границ.

**Дальше:** как ОС изолирует целые системы друг от друга — виртуализация и контейнеры — в [модуле 10](../10-virtualization/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Сети](../../../networks/overview.ru.md)

## Источники

- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: socket](https://docs.python.org/3/library/socket.html)
