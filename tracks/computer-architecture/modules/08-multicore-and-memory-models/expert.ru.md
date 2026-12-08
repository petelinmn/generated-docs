---
title: "Многоядерность и модели памяти: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Многоядерность и модели памяти: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Буфер записи.** Ядро кладёт запись в очередь и продолжает; другие ядра увидят её позже. Отсюда переупорядочивание store→load даже на x86.

**Барьеры и порядок acquire/release.** Release-запись публикует всё сделанное до неё; acquire-чтение, увидевшее её, видит и эти данные. Это отношение «произошло раньше» (happens-before).

**Свободная от GIL сборка CPython** официально поддерживается начиная с 3.14; потоки в ней действительно выполняются параллельно.

```python
import sys

print(callable(getattr(sys, "_is_gil_enabled", None)))
```

```text
True
```

## Справочник

| Порядок памяти (C++) | Гарантия |
|---|---|
| relaxed | только атомарность |
| acquire | последующие операции не поднимаются выше |
| release | предыдущие не опускаются ниже |
| acq_rel | оба для чтения-модификации-записи |
| seq_cst | единый общий порядок (по умолчанию) |

| Архитектура | Модель | Что можно переставить |
|---|---|---|
| x86-64 | TSO | чтение раньше предыдущей записи в другой адрес |
| ARM64 | слабая | большинство пар без зависимостей |
| RISC-V | RVWMO, слабая | аналогично |

## Подвохи

### Проблема ABA

```python
stack = ["B", "A"]                     # top is "A"
old_top, old_next = stack[-1], stack[-2]

# another thread: pops A, pops B, pushes A back
stack.pop(); stack.pop(); stack.append("A")

if stack[-1] == old_top:              # CAS on the top value succeeds
    stack[-1] = old_next              # and installs a node that was already removed
print(stack)
```

```text
['B']
```

CAS видит то же значение и не замечает промежуточных изменений. Помогают счётчики версий или сборщик мусора.

### Спинлок гоняет линию

```python
def bus_traffic(waiters, spins, test_first):
    writes = 0
    for _ in range(spins):
        for _ in range(waiters):
            if not test_first:
                writes += 1            # every attempt is a write: invalidates other copies
    return writes

print(bus_traffic(3, 100, False), bus_traffic(3, 100, True))
```

```text
300 0
```

Сначала читать, и лишь увидев свободный замок, пытаться захватить (test-and-test-and-set).

### Масштабирование убивает общий счётчик

```python
import threading

results = [0] * 4

def work(i):
    total = 0                      # private to the thread
    for x in range(100_000):
        total += 1
    results[i] = total             # a single shared write

threads = [threading.Thread(target=work, args=(i,)) for i in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(sum(results))
```

```text
400000
```

### x86 прощает, ARM нет

Код без барьеров, годами работавший на x86, может ломаться на ARM из-за перестановки записей.

## Компромиссы и альтернативы

- **Блокировки или lock-free:** первые проще и надёжнее, вторые дают прогресс без ожидания владельца, но трудны.
- **Крупные или мелкие блокировки:** мелкие повышают параллелизм и риск взаимоблокировок.
- **Общая память или сообщения:** сообщения проще рассуждать, но копируют данные.

## Вопросы с собеседований

**1. Что такое гонка за данные?**

<details><summary>Ответ</summary>

Одновременный доступ к ячейке, хотя бы один — запись, без синхронизации.

</details>

**2. Когерентность и согласованность — в чём разница?**

<details><summary>Ответ</summary>

Первая про одну ячейку, вторая про порядок операций с разными.

</details>

**3. Что значит M в MESI?**

<details><summary>Ответ</summary>

Линия изменена и есть только в этом кеше.

</details>

**4. Что делает барьер памяти?**

<details><summary>Ответ</summary>

Запрещает определённые перестановки.

</details>

**5. Что такое CAS?**

<details><summary>Ответ</summary>

Атомарное «заменить, если равно ожидаемому».

</details>

**6. Что такое deadlock?**

<details><summary>Ответ</summary>

Потоки ждут друг друга по кругу.

</details>

**7. Lock-free и wait-free?**

<details><summary>Ответ</summary>

Первый гарантирует прогресс системы, второй — каждого потока.

</details>

**8. Атомарен ли `x += 1` в Python?**

<details><summary>Ответ</summary>

Не гарантировано; нужна блокировка.

</details>

**9. Что такое happens-before?**

<details><summary>Ответ</summary>

Отношение, гарантирующее видимость эффектов.

</details>

**10. Как масштабировать счётчик метрик?**

<details><summary>Ответ</summary>

Счётчики на поток или ядро и суммирование при чтении.

</details>

## Шпаргалка

| Задача | Инструмент |
|---|---|
| защитить инвариант | блокировка |
| один счётчик | атомик |
| передать результат | очередь, future |
| дождаться готовности | событие |
| частое чтение | неизменяемые снимки |

## Связанные материалы

- [Асинхронность в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [cppreference: std::memory_order](https://en.cppreference.com/w/cpp/atomic/memory_order)
- [Python: Free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)
- [.NET: Volatile](https://learn.microsoft.com/en-us/dotnet/api/system.threading.volatile)
