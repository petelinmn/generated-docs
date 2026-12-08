---
title: "Ввод-вывод и асинхронность: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ввод-вывод и асинхронность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**`select` и `poll`** передают ядру весь список дескрипторов при каждом вызове; **`epoll`** хранит набор в ядре и возвращает только готовые.

**io_uring:** два кольцевых буфера, общих с ядром — очередь заявок и очередь результатов; пачку операций можно отдать одним вызовом.

```python
from collections import deque

submission, completion = deque(), deque()

def submit(*requests):
    submission.extend(requests)

def kernel_process():                       # one entry into the kernel handles a whole batch
    while submission:
        op, value = submission.popleft()
        completion.append((op, value * 2))

submit(("read", 1), ("read", 2), ("write", 3))
kernel_process()
print(list(completion))
```

```text
[('read', 2), ('read', 4), ('write', 6)]
```

**IOCP** в Windows — модель завершения: программа запускает операцию и получает уведомление из порта завершения. Её использует и цикл событий asyncio по умолчанию в Windows (Proactor).

## Справочник

| Механизм | ОС | Модель | Стоимость ожидания |
|---|---|---|---|
| `select` | везде | готовность | `O(n)`, лимит дескрипторов |
| `poll` | POSIX | готовность | `O(n)` |
| `epoll` | Linux | готовность | по числу готовых |
| `kqueue` | BSD, macOS | готовность | по числу событий |
| IOCP | Windows | завершение | по числу событий |
| io_uring | Linux | завершение | батчи через кольца |

| Модель сервера | Плюс | Минус |
|---|---|---|
| процесс на соединение | изоляция | дорого |
| поток на соединение | простой код | память, переключения |
| пул потоков | ограниченность | очередь при долгом ожидании |
| цикл событий | масштаб | нельзя блокировать |
| цикл на ядро | масштаб и параллелизм | сложнее общее состояние |

## Подвохи

### Блокировка цикла

```python
import asyncio, time

async def ticker(log):
    for _ in range(3):
        log.append(time.perf_counter())
        await asyncio.sleep(0.01)

async def main(blocking):
    log = []
    async def work():
        await asyncio.sleep(0.005)
        if blocking:
            time.sleep(0.2)                        # freezes the whole loop
        else:
            await asyncio.to_thread(time.sleep, 0.2)
    await asyncio.gather(ticker(log), work())
    return max(b - a for a, b in zip(log, log[1:])) > 0.1

print(asyncio.run(main(True)), asyncio.run(main(False)))
```

```text
True False
```

### Поток без границ

```python
import socket

a, b = socket.socketpair()
a.sendall(b"HELLO")
a.sendall(b"WORLD")
first = b.recv(7)                      # a stream has no message boundaries
print(first, b.recv(100))
a.close(); b.close()
```

```text
b'HELLOWO' b'RLD'
```

### Edge-triggered требует дочитывать

```python
def notifications(arrivals, reads_per_event, mode):
    buffered, events = 0, 0
    for amount in arrivals:
        buffered += amount
        if mode == "edge":
            events += 1                                   # only when new data arrives
            buffered -= min(buffered, reads_per_event)
        else:
            while buffered:                               # as long as data remains
                events += 1
                buffered -= min(buffered, reads_per_event)
    return events, buffered

print(notifications([10], 4, "level"), notifications([10], 4, "edge"))
```

```text
(3, 0) (1, 6)
```

В режиме фронта остаток в буфере не вызовет нового уведомления: читать нужно до `EAGAIN`.

### Забытая задача

`asyncio.create_task` без сохранённой ссылки может быть собрана сборщиком мусора до завершения; храните задачи или используйте `TaskGroup`.

## Компромиссы и альтернативы

- **Готовность или завершение:** первая проще и привычна на Unix, вторая экономит вызовы, но требует держать буферы живыми.
- **async или потоки:** масштаб против «заразности» async-сигнатур.
- **Level или edge:** первый прощает, второй уменьшает число уведомлений.

## Вопросы с собеседований

**1. Блокирующий и неблокирующий вызов?**

<details><summary>Ответ</summary>

Первый ждёт, второй сразу возвращает «пока нечего».

</details>

**2. Синхронный и асинхронный?**

<details><summary>Ответ</summary>

В асинхронном вызывающий не ждёт завершения и узнаёт о нём позже.

</details>

**3. Чем `epoll` лучше `select`?**

<details><summary>Ответ</summary>

Не передаёт и не просматривает весь набор каждый раз.

</details>

**4. Что такое C10k?**

<details><summary>Ответ</summary>

Задача обслужить десять тысяч одновременных соединений.

</details>

**5. Как работает цикл событий?**

<details><summary>Ответ</summary>

Ждёт события селектором и запускает связанные колбэки или корутины.

</details>

**6. Что такое backpressure?**

<details><summary>Ответ</summary>

Замедление отправителя при перегрузке получателя.

</details>

**7. Зачем нужен io_uring?**

<details><summary>Ответ</summary>

Меньше системных вызовов и настоящая асинхронность, в том числе для файлов.

</details>

**8. Ускорит ли async вычисления?**

<details><summary>Ответ</summary>

Нет, только ожидание.

</details>

**9. Что означает пустой `recv`?**

<details><summary>Ответ</summary>

Другая сторона закрыла соединение.

</details>

**10. Что такое zero-copy?**

<details><summary>Ответ</summary>

Передача данных без копирования через буферы процесса, например `sendfile`.

</details>

## Шпаргалка

| Задача | Инструмент |
|---|---|
| много сокетов вручную | `selectors` |
| приложения | `asyncio` |
| блокирующий вызов в async | `to_thread` |
| предел параллелизма | `asyncio.Semaphore` |
| тайм-аут | `asyncio.timeout` |

## Связанные материалы

- [Прерывания и DMA](../../../computer-architecture/modules/07-virtual-memory/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [Linux man-pages: io_uring(7)](https://man7.org/linux/man-pages/man7/io_uring.7.html)
- [Microsoft: I/O Completion Ports](https://learn.microsoft.com/en-us/windows/win32/fileio/i-o-completion-ports)
- [Python: asyncio — Platform Support](https://docs.python.org/3/library/asyncio-platforms.html)
