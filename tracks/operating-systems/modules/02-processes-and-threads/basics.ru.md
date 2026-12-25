---
title: "Процессы и потоки: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Процессы и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 01](../01-os-structure/basics.ru.md) программа просила ядро о файлах. Теперь ядро запускает саму программу, и вопрос в том, как устроена единица выполнения. К концу модуля читатель умеет:

- отличать процесс от потока и знать, что они делят;
- создавать процессы и потоки в Python и ждать их завершения;
- читать жизненный цикл процесса: состояния и переходы.

## Модель: процесс — дом, поток — жилец

**Процесс** (process) — выполняющаяся программа со своим адресным пространством (память, открытые файлы). Аналогия — квартира: стены защищают от соседей. **Поток** (thread) — линия выполнения внутри процесса: жильцы одной квартиры делят кухню (память), но у каждого своя комната (стек и регистры). Процессор в каждый момент выполняет один поток на ядро, остальные ждут своей очереди; ОС переключает их так быстро, что создаётся иллюзия параллельной работы. Процесс проходит **состояния**: новый, готов, выполняется, заблокирован (ждёт файла или сети), завершён.

```mermaid
stateDiagram-v2
  [*] --> new
  new --> ready: admit
  ready --> running: dispatch
  running --> ready: preempt
  running --> blocked: wait
  blocked --> ready: wakeup
  running --> terminated: exit
```

## Подготовка

Нужен Docker для запуска Linux-контейнера `python:3.13-slim` (команда — в [модуле 01](../01-os-structure/basics.ru.md)); остальные примеры выполняются обычным Python.

## Зачем это нужно

Компьютер выполняет сотни программ на нескольких ядрах. ОС создаёт для каждой иллюзию собственного процессора и памяти.

## Потоки делят память

```python
import os, threading

shared = []

def work(name):
    shared.append((name, os.getpid()))       # threads share the address space

threads = [threading.Thread(target=work, args=(n,)) for n in "ab"]
for t in threads: t.start()
for t in threads: t.join()
print(sorted(n for n, _ in shared), len({p for _, p in shared}))
```

```text
['a', 'b'] 1
```

## Процессы изолированы

Изменения в дочернем процессе не видны родителю.

```python
import subprocess, sys

value = 1
code = "value = 100; print(value)"          # runs in another address space
child = subprocess.run([sys.executable, "-c", code], capture_output=True, text=True)
print(child.stdout.strip(), value)
```

```text
100 1
```

## Состояния

```python
TRANSITIONS = {
    ("new", "admit"): "ready", ("ready", "dispatch"): "running", ("running", "preempt"): "ready",
    ("running", "wait"): "blocked", ("blocked", "wakeup"): "ready", ("running", "exit"): "terminated",
}

def run(events):
    state, path = "new", ["new"]
    for e in events:
        state = TRANSITIONS[state, e]
        path.append(state)
    return " -> ".join(path)

print(run(["admit", "dispatch", "wait", "wakeup", "dispatch", "exit"]))
```

```text
new -> ready -> running -> blocked -> ready -> running -> terminated
```

## Ошибки новичка

- ❌ Ждать, что переменная изменится из другого процесса → ✅ нужен межпроцессный обмен.
- ❌ Забывать `join` → ✅ дожидаться завершения.
- ❌ Полагать, что потоки Python ускорят вычисления → ✅ в сборке с GIL — нет.

## Сценарий: поток делит память, процесс получает копию

Список меняют поток и дочерний процесс, созданный вызовом `fork`. Затем родитель смотрит состояние завершённого, но ещё не «забранного» потомка и забирает его код возврата вызовом `waitpid`. Запуск — в контейнере Linux, потому что `fork` есть только в Unix.

`app.py`:

```python
import os
import threading
import time

data = [1, 2, 3]

# a thread shares the address space with its creator
t = threading.Thread(target=lambda: data.append(4))
t.start()
t.join()
print("after thread:", data)

# a child process gets a copy: its changes stay in the copy
pid = os.fork()
if pid == 0:
    data.append(99)
    print("child sees:", data, "| own pid differs:", os.getpid() != os.getppid())
    os._exit(7)                      # exit code is passed to the parent
time.sleep(0.2)                      # the child is already finished but not yet waited for

with open(f"/proc/{pid}/stat") as f:
    print("state before wait:", f.read().split()[2])   # Z = zombie: only the exit code is kept

_, status = os.waitpid(pid, 0)
print("parent sees:", data, "| exit code:", os.WEXITSTATUS(status))
print("child still known:", os.path.exists(f"/proc/{pid}"))
```

```text
after thread: [1, 2, 3, 4]
state before wait: Z
parent sees: [1, 2, 3, 4] | exit code: 7
child still known: False
```

### Разбор

- Поток добавил `4` в тот же список: потоки одного процесса видят одну память, поэтому изменение видно сразу.
- Потомок после `fork` получил копию адресного пространства: его `append(99)` изменил только копию, а родитель потом видит `[1, 2, 3, 4]`. (Ядро копирует страницы лениво, при первой записи — copy-on-write.)
- Код возврата 7 из `os._exit(7)` ядро хранит, пока родитель не спросит: до `waitpid` процесс находится в состоянии `Z` (зомби) — от него остались только запись в таблице процессов и код возврата. После `waitpid` запись исчезает, каталога `/proc/<pid>` больше нет.
- Забывать `wait` — значит копить зомби; поэтому `subprocess` и пулы процессов делают `wait` сами.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| изоляция: сбой одной части не должен ронять остальные | процессы | потоки |
| много ожидания ввода-вывода (сеть, диск) | потоки или асинхронность | процесс на запрос |
| тяжёлое вычисление на всех ядрах (Python) | процессы (`multiprocessing`) | потоки в сборке с GIL |
| общие данные и быстрый обмен | потоки с синхронизацией (модуль 04) | процессы с копированием |
| запуск чужой программы | `subprocess` | `fork` вручную |

Сравнение с аналогами: Поток дешевле процесса: его создание не копирует адресное пространство, а переключение дешевле. Зато ошибка в потоке рушит весь процесс. В [C#](../../../csharp/overview.ru.md) и [Go](../../../golang/overview.ru.md) поверх потоков ОС строятся лёгкие единицы (`Task`, горутины), которые выполняет небольшой пул потоков; в Python расширение «нескольких ядер» упирается в GIL, поэтому для вычислений берут процессы. В [Linux](../../../linux/overview.ru.md) процессы можно наблюдать через `/proc`.

## Попробуйте сами

1. Сколько записей получит список в родителе, если потомок после `fork` сделает `append`?
2. В каком состоянии процесс, который завершился, но чей код возврата ещё не забран?
3. Почему потоки в Python не ускоряют вычисления на нескольких ядрах?

<details>
<summary>Ответы</summary>

1. Изменений не будет: потомок работает с копией (сценарий).
2. `Z`, зомби: хранится только код возврата, пока родитель не вызовет `waitpid` (сценарий).
3. Глобальная блокировка интерпретатора (GIL) пускает к байт-коду один поток за раз; для вычислений берут процессы (раздел «Ошибки новичка»).

</details>

## Итоги

- Процесс — программа со своим адресным пространством; поток — линия выполнения внутри процесса.
- Потоки делят память, процессы изолированы и обмениваются данными через ОС.
- `fork` создаёт копию процесса, копирование страниц ленивое.
- Завершённый процесс остаётся зомби, пока родитель не заберёт код возврата.
- Состояния процесса: готов, выполняется, заблокирован, завершён.

**Дальше:** кто из готовых процессов получает процессор следующим — в [модуле 03](../03-cpu-scheduling/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: subprocess](https://docs.python.org/3/library/subprocess.html)
- [OSTEP: The Process API](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-api.pdf)
