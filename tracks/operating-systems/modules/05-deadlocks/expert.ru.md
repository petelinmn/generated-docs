---
title: "Взаимные блокировки: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Взаимные блокировки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Стратегии систем.** Предотвращение (разрушить условие), избегание (банкир), обнаружение с восстановлением (СУБД) и игнорирование — так поступают ОС общего назначения для замков приложений.

**Выбор жертвы:** обычно отменяют ту работу, откат которой дешевле всего.

**lockdep** в ядре Linux записывает порядок захвата классов замков и сообщает о возможной блокировке раньше, чем она случится.

## Справочник

| Условие | Как разрушить | Цена |
|---|---|---|
| взаимное исключение | неизменяемые данные, lock-free | сложнее дизайн |
| удержание и ожидание | брать всё сразу или отпускать | меньше параллелизма |
| нет отъёма | тайм-ауты, откат | нужна отмена действий |
| циклическое ожидание | порядок захвата | дисциплина |

| Явление | Признак |
|---|---|
| deadlock | все ждут, CPU простаивает |
| livelock | все активны, прогресса нет |
| голодание | прогресс есть, но не у всех |

## Подвохи

### Пул потоков ждёт сам себя

```python
from concurrent.futures import ThreadPoolExecutor, TimeoutError

pool = ThreadPoolExecutor(max_workers=1)

def outer():
    inner = pool.submit(lambda: "inner result")
    try:
        return inner.result(timeout=0.2)          # the only worker is waiting for itself
    except TimeoutError:
        return "pool deadlock"

print(pool.submit(outer).result())
pool.shutdown()
```

```text
pool deadlock
```

### Блокировка в asyncio

```python
import asyncio

async def main():
    a, b = asyncio.Lock(), asyncio.Lock()

    async def take(first, second):
        async with first:
            await asyncio.sleep(0.01)
            async with second:
                return "done"

    try:
        async with asyncio.timeout(0.2):
            await asyncio.gather(take(a, b), take(b, a))
    except TimeoutError:
        return "deadlock detected by timeout"

print(asyncio.run(main()))
```

```text
deadlock detected by timeout
```

### Ждать самого себя

```python
import threading

def work():
    try:
        threading.current_thread().join()
    except RuntimeError as e:
        print(e)

t = threading.Thread(target=work)
t.start()
t.join()
```

```text
cannot join current thread
```

### Sync-over-async

Блокирующее ожидание асинхронной задачи (`.Result` в C#) в потоке с контекстом синхронизации может зависнуть: продолжению нужен именно этот поток.

## Компромиссы и альтернативы

- **Крупный замок:** не даёт циклов, но убивает параллелизм.
- **Обнаружение:** позволяет свободу ценой откатов.
- **Банкир:** требует знать максимальные запросы заранее — редкая роскошь.

## Вопросы с собеседований

**1. Что такое deadlock?**

<details><summary>Ответ</summary>

Циклическое ожидание, из которого никто не выйдет сам.

</details>

**2. Назовите условия Коффмана.**

<details><summary>Ответ</summary>

Взаимное исключение, удержание и ожидание, нет отъёма, циклическое ожидание.

</details>

**3. Самый практичный способ предотвращения?**

<details><summary>Ответ</summary>

Глобальный порядок захвата.

</details>

**4. Чем livelock отличается?**

<details><summary>Ответ</summary>

Участники меняют состояние, но не продвигаются.

</details>

**5. Что такое безопасное состояние?**

<details><summary>Ответ</summary>

Существует порядок завершения всех процессов.

</details>

**6. Небезопасное значит блокировка?**

<details><summary>Ответ</summary>

Нет, только что она возможна.

</details>

**7. Как БД решают взаимные блокировки?**

<details><summary>Ответ</summary>

Обнаруживают и отменяют одну транзакцию.

</details>

**8. Как диагностировать зависшее приложение на Python?**

<details><summary>Ответ</summary>

Снять стеки потоков, например `faulthandler` или внешним профилировщиком.

</details>

**9. Может ли быть блокировка с одним потоком?**

<details><summary>Ответ</summary>

Да: повторный захват нереентерабельного замка.

</details>

**10. Почему не вызывать колбэки под замком?**

<details><summary>Ответ</summary>

Они могут взять другие замки и нарушить порядок.

</details>

## Шпаргалка

| Симптом | Действие |
|---|---|
| зависло, CPU 0% | дамп стеков |
| ошибка deadlock в БД | повторить, выровнять порядок |
| зависает пул | не ждать задачи того же пула |

## Связанные материалы

- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
- [Топологическая сортировка](../../../algorithms/modules/08-graphs/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: Runtime locking correctness validator](https://docs.kernel.org/locking/lockdep-design.html)
- [Python: faulthandler](https://docs.python.org/3/library/faulthandler.html)
- [PostgreSQL: Deadlocks](https://www.postgresql.org/docs/current/explicit-locking.html#LOCKING-DEADLOCKS)
