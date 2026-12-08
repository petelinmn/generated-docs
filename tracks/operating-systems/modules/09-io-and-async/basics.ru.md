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
updated: 2026-12-08
---

# Ввод-вывод и асинхронность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Сервер, тратящий по потоку на каждое медленное соединение, быстро упирается в память и планировщик.

```python
def threads_needed(requests_per_second, wait_seconds):
    return requests_per_second * wait_seconds        # Little's law: concurrency = rate x time

print(threads_needed(1000, 0.05), threads_needed(1000, 2.0))
```

```text
50.0 2000.0
```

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Сети](../../../networks/overview.ru.md)

## Источники

- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: socket](https://docs.python.org/3/library/socket.html)
