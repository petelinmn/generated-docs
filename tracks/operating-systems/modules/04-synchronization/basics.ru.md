---
title: "Синхронизация: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Синхронизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Потоки из [модуля 02](../02-processes-and-threads/basics.ru.md) делят память, а планировщик из [модуля 03](../03-cpu-scheduling/basics.ru.md) может переключить поток в любой момент. К концу модуля читатель умеет:

- объяснить гонку данных и критическую секцию;
- защитить общие данные мьютексом, ограничить число пользователей семафором;
- передавать задачи между потоками через очередь.

## Модель: одна кабинка на двоих

**Гонка данных** (data race, race condition) возникает, когда два потока меняют общие данные, и результат зависит от порядка их переключений. «Прочитать, изменить, записать» — три действия, между которыми планировщик может переключить поток. Аналогия — кабинка с замком: пока один внутри, второй ждёт снаружи. **Мьютекс** (mutex, lock) — такой замок: код между `acquire` и `release` называется **критической секцией** (critical section), в ней одновременно находится один поток. **Семафор** (semaphore) — счётчик разрешений: пропускает до N потоков. **Очередь** (`queue.Queue`) уже содержит синхронизацию и подходит для передачи заданий.

```mermaid
sequenceDiagram
  participant A as thread A
  participant L as lock
  participant B as thread B
  A->>L: acquire
  B->>L: acquire (waits)
  A->>A: read, change, write
  A->>L: release
  L->>B: acquired
```

## Подготовка

Нужен обычный Python 3.12 или новее; пример можно запустить командой `python app.py`.

## Зачем это нужно

Проверка баланса и списание — два действия. Между ними другой поток может успеть списать те же деньги.

## Мьютекс

```python
import threading

class Account:
    def __init__(self):
        self.balance = 100
        self.lock = threading.Lock()

    def withdraw(self, amount):
        with self.lock:                      # check and update are one critical section
            if self.balance >= amount:
                self.balance -= amount
                return True
            return False

account = Account()
results = []
threads = [threading.Thread(target=lambda: results.append(account.withdraw(30))) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(results.count(True), account.balance)
```

```text
3 10
```

## Семафор

Ограничивает число одновременных пользователей ресурса, например соединений.

```python
import threading, time

slots = threading.Semaphore(3)
active = peak = 0
guard = threading.Lock()

def use_resource():
    global active, peak
    with slots:                          # at most 3 threads inside
        with guard:
            active += 1
            peak = max(peak, active)
        time.sleep(0.02)
        with guard:
            active -= 1

threads = [threading.Thread(target=use_resource) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(peak)
```

```text
3
```

## Очередь

`queue.Queue` уже синхронизирована и подходит для передачи заданий.

```python
import queue, threading

q = queue.Queue(maxsize=2)
total = []

def consumer():
    while (item := q.get()) is not None:
        total.append(item)
        q.task_done()
    q.task_done()

t = threading.Thread(target=consumer)
t.start()
for i in range(5):
    q.put(i)                  # blocks when the queue is full
q.put(None)
q.join()
t.join()
print(sum(total))
```

```text
10
```

## Ошибки новичка

- ❌ Блокировать только запись → ✅ чтение с решением тоже в секции.
- ❌ `acquire` без гарантированного `release` → ✅ `with`.
- ❌ Долгий ввод-вывод под замком → ✅ выносить наружу.

## Сценарий: потерянное обновление и критическая секция

Четыре потока по 500 раз увеличивают общий счётчик. Между чтением и записью поток вызывает `time.sleep(0)` — отдаёт процессор, как сделал бы планировщик в любой момент. Результат сравнивается с блокировкой.

`app.py`:

```python
import threading
import time

THREADS, STEPS = 4, 500

def run(step):
    threads = [threading.Thread(target=lambda: [step() for _ in range(STEPS)]) for _ in range(THREADS)]
    for t in threads: t.start()
    for t in threads: t.join()

counter = 0

def unsafe_increment():
    global counter
    value = counter          # read
    time.sleep(0)            # give up the processor: another thread may run here
    counter = value + 1      # write back a stale value

run(unsafe_increment)
print("without lock:", "lost updates" if counter < THREADS * STEPS else "lucky run", "| expected", THREADS * STEPS)

counter = 0
lock = threading.Lock()

def safe_increment():
    global counter
    with lock:               # read, switch and write are one critical section
        value = counter
        time.sleep(0)
        counter = value + 1

run(safe_increment)
print("with lock:   ", counter)

# a Lock is not re-entrant: the same thread cannot take it twice
lock.acquire()
print("second acquire by the same thread:", lock.acquire(timeout=0.1))
lock.release()

rlock = threading.RLock()
with rlock:
    with rlock:
        print("RLock allows nesting")
```

```text
without lock: lost updates | expected 2000
with lock:    2000
second acquire by the same thread: False
RLock allows nesting
```

### Разбор

- Без блокировки итог оказался меньше ожидаемых 2000 (`lost updates`): поток прочитал значение, уступил процессор, другой поток увеличил счётчик, а первый записал устаревшее значение поверх. Это **гонка данных** (race condition): результат зависит от порядка переключений.
- С блокировкой `with lock` чтение и запись образуют **критическую секцию**: в ней одновременно находится один поток, поэтому все 2000 увеличений сохранены.
- Обычная блокировка `Lock` не вложенная: второй `acquire` из того же потока ждёт сам себя и по таймауту возвращает `False` (так выглядит самоблокировка). `RLock` разрешает вложенный захват тем же потоком.
- Гонка не всегда проявляется: на другом запуске или без `sleep(0)` счётчик может случайно оказаться верным, поэтому отсутствие ошибки в тестах не доказывает корректности.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| общий счётчик или словарь | мьютекс вокруг «проверить и изменить» | чтение и запись без защиты |
| не больше N соединений | семафор | счётчик без блокировки |
| производитель и потребитель | `queue.Queue` | общий список с замком вручную |
| много чтений, мало записей | блокировка чтение-запись или копия при записи | обычный мьютекс: читатели ждут друг друга |
| простые счётчики | атомарные операции языка | блокировка ради одного `+=` |

Сравнение с аналогами: Мьютекс прост, но допускает самоблокировку и снижает параллелизм. Очередь сообщений убирает общее состояние: данные передаются, а не делятся ([Go](../../../golang/overview.ru.md) с каналами строит на этой идее весь подход). В [C#](../../../csharp/overview.ru.md) есть `lock`, `SemaphoreSlim` и `Channel<T>` с теми же ролями. На уровне процессора такие операции опираются на атомарные инструкции и модель памяти ([архитектура ЭВМ](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)).

## Попробуйте сами

1. Почему счётчик без блокировки в сценарии оказался меньше 2000?
2. Что вернёт второй `acquire(timeout=0.1)` обычного `Lock` в том же потоке?
3. Чем семафор отличается от мьютекса?

<details>
<summary>Ответы</summary>

1. Поток прочитал значение, уступил процессор, и другой поток увеличил счётчик; первый записал устаревшее значение поверх (сценарий).
2. `False`: обычный `Lock` не вложенный, поток ждёт сам себя (сценарий).
3. Мьютекс пускает одного, семафор — до N потоков (раздел «Семафор»).

</details>

## Итоги

- Гонка данных: результат зависит от порядка переключений потоков.
- Критическая секция защищает «проверить и изменить» целиком; читайте внутри неё и то, что определяет решение.
- Мьютекс допускает одного, семафор — до N, `RLock` — вложенные захваты тем же потоком.
- `queue.Queue` передаёт задания между потоками без ручных замков.
- Отсутствие ошибки в тестах не доказывает отсутствия гонки.

**Дальше:** что происходит, когда потоки ждут замков друг друга бесконечно, — в [модуле 05](../05-deadlocks/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Гонки на уровне железа](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)

## Источники

- [Python: threading — Lock objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [Python: queue](https://docs.python.org/3/library/queue.html)
- [OSTEP: Locks](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-locks.pdf)
