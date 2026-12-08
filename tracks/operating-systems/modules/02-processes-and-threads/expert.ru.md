---
title: "Процессы и потоки: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессы и потоки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Цена переключения** складывается из сохранения регистров и косвенных потерь: холодные кеши и TLB. Между потоками одного процесса адресное пространство не меняется, поэтому дешевле.

**Linux** не различает процессы и потоки на уровне планировщика: оба — задачи, создаваемые `clone` с разной степенью разделения ресурсов.

**Модели:** 1:1 (поток языка = поток ОС), N:1 (всё в одном потоке), M:N (много задач на несколько потоков).

## Справочник

| | Процесс | Поток | Корутина |
|---|---|---|---|
| память | своя | общая | общая |
| переключает | ядро | ядро | цикл событий |
| вытеснение | да | да | нет |
| стоимость создания | высокая | средняя | малая |
| сбой | изолирован | роняет процесс | исключение в задаче |

| IPC | Особенность |
|---|---|
| каналы (pipes) | поток байтов |
| сокеты | работают и между машинами |
| разделяемая память | быстрее всего, нужна синхронизация |
| очереди сообщений | границы сообщений сохраняются |
| сигналы | уведомления без данных |

## Подвохи

### Исключение в потоке не всплывает

```python
import threading

def worker():
    raise ValueError("boom")

caught = []
threading.excepthook = lambda args: caught.append(args.exc_type.__name__)
t = threading.Thread(target=worker)
t.start()
t.join()                              # join does not re-raise
print("main continues,", caught)
```

```text
main continues, ['ValueError']
```

### Демон-поток обрывается

```python
import subprocess, sys

code = """
import threading, time
def work():
    time.sleep(0.5)
    print("saved")
threading.Thread(target=work, daemon={daemon}).start()
"""
for daemon in (False, True):
    out = subprocess.run([sys.executable, "-c", code.format(daemon=daemon)], capture_output=True, text=True).stdout
    print(daemon, repr(out.strip()))
```

```text
False 'saved'
True ''
```

### Зомби накапливаются

Родитель обязан вызвать `wait`; иначе записи о завершённых процессах остаются в таблице. В контейнере это задача процесса с PID 1.

### multiprocessing без защиты `__main__`

При запуске методом spawn дочерний процесс импортирует главный модуль заново; код вне `if __name__ == "__main__":` выполнится повторно.

## Компромиссы и альтернативы

- **Процессы или потоки:** изоляция против дешёвого обмена.
- **Потоки или async:** потоки проще для блокирующих библиотек, async масштабируется на тысячи соединений.
- **Размер пула:** для вычислений — около числа ядер, для ожидания — больше.

## Вопросы с собеседований

**1. Процесс и поток — разница?**

<details><summary>Ответ</summary>

Процесс — ресурсы и адресное пространство, поток — исполнение внутри него.

</details>

**2. Что общее у потоков?**

<details><summary>Ответ</summary>

Куча, глобальные данные, открытые файлы; не стек и регистры.

</details>

**3. Что такое переключение контекста?**

<details><summary>Ответ</summary>

Сохранение состояния одной задачи и восстановление другой.

</details>

**4. Что возвращает `fork`?**

<details><summary>Ответ</summary>

0 в дочернем, PID дочернего в родителе, -1 при ошибке.

</details>

**5. Что такое зомби и сирота?**

<details><summary>Ответ</summary>

Зомби завершён, но не собран; сирота потерял родителя и усыновляется.

</details>

**6. Зачем корутины?**

<details><summary>Ответ</summary>

Тысячи ожидающих задач без тысяч потоков.

</details>

**7. Что такое вытесняющая многозадачность?**

<details><summary>Ответ</summary>

Планировщик сам отбирает процессор.

</details>

**8. Почему GIL важен?**

<details><summary>Ответ</summary>

В обычной сборке CPython байт-код выполняет один поток за раз.

</details>

**9. Как процессы обмениваются данными?**

<details><summary>Ответ</summary>

Каналы, сокеты, разделяемая память, очереди.

</details>

**10. Что будет, если поток разыменует неверный указатель в C?**

<details><summary>Ответ</summary>

Падает весь процесс.

</details>

## Шпаргалка

| Нагрузка | Выбор |
|---|---|
| много ожидания | asyncio или потоки |
| вычисления в CPython с GIL | процессы |
| изоляция сбоев | процессы |
| блокирующая библиотека | пул потоков |

## Связанные материалы

- [Модели памяти](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: clone(2)](https://man7.org/linux/man-pages/man2/clone.2.html)
- [Python: multiprocessing — Contexts and start methods](https://docs.python.org/3/library/multiprocessing.html#contexts-and-start-methods)
- [Microsoft: Processes and Threads](https://learn.microsoft.com/en-us/windows/win32/procthread/processes-and-threads)
