---
title: "Ввод-вывод и асинхронность"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 09-io-and-async
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ввод-вывод и асинхронность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Ввод-вывод медленный, поэтому главный вопрос — что делать, пока он идёт. Блокирующий вызов усыпляет поток. Неблокирующий вместе с мультиплексированием (select, epoll) позволяет одному потоку обслуживать тысячи соединений. io_uring и IOCP сообщают о завершении операций.

## Ключевые идеи

- Блокирующий вызов прост, но занимает поток.
- Мультиплексирование: ждать сразу много дескрипторов.
- Модель готовности: «можно читать». Модель завершения: «уже прочитано».
- Цикл событий строится поверх этих механизмов.
- Поток TCP не хранит границы сообщений.
- Одна блокирующая операция останавливает весь цикл.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Серверы с множеством соединений, прокси, чаты.
- ✅ Понимание, что происходит под `async/await`.
- ❌ Для десятка запросов хватит обычных потоков.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | блокирующий и неблокирующий ввод-вывод |
| [2. Продвинутая теория](advanced.ru.md) | мультиплексирование и цикл событий |
| [3. Экспертная теория](expert.ru.md) | epoll, io_uring, IOCP, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 09-io-and-async level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 09-io-and-async level 6` |

## Связанные материалы

- Пререквизиты: [02 · Процессы и потоки](../02-processes-and-threads/overview.ru.md)
- Дальше: [10 · Виртуализация и контейнеры](../10-virtualization/overview.ru.md)
- В языках: [asyncio](../../../python/modules/14-asyncio/overview.ru.md), [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [08 · Интерфейсы ОС (Rust systems)](../../../rust-systems/modules/08-os-interfaces/overview.ru.md)
