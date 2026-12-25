---
title: "Взаимные блокировки: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Взаимные блокировки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [синхронизация](../04-synchronization/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Замки из [модуля 04](../04-synchronization/basics.ru.md) решают гонки, но создают новую проблему: потоки могут ждать друг друга вечно. К концу модуля читатель умеет:

- объяснить взаимную блокировку и четыре условия её возникновения;
- предотвращать её единым порядком захвата замков и таймаутами;
- находить цикл в графе ожидания и проверять безопасность состояния алгоритмом банкира.

## Модель: два человека в узком коридоре

**Взаимная блокировка** (deadlock) — состояние, в котором каждый из группы потоков держит ресурс и ждёт ресурс другого, и никто не может продолжить. Аналогия — двое в узком коридоре, каждый ждёт, что другой отступит. Она возможна только при четырёх условиях одновременно: **взаимное исключение** (ресурс принадлежит одному), **удержание и ожидание** (держу один, жду другой), **отсутствие вытеснения** (ресурс нельзя отнять), **циклическое ожидание** (A ждёт B, B ждёт A). Чтобы устранить блокировку, достаточно сломать любое условие; чаще всего ломают последнее — вводят общий порядок захвата.

```mermaid
flowchart LR
  T1["thread 1 holds lock A"] -->|"waits for B"| T2["thread 2 holds lock B"]
  T2 -->|"waits for A"| T1
```

## Подготовка

Нужен обычный Python 3.12 или новее; пример можно запустить командой `python app.py`.

## Зачем это нужно

Взаимная блокировка не вызывает ошибок: программа просто перестаёт отвечать, часто только под нагрузкой.

## Классический случай

Два потока берут два замка в разном порядке. Здесь тайм-аут спасает демонстрацию от вечного ожидания.

```python
import threading

a, b = threading.Lock(), threading.Lock()
ready = threading.Barrier(2)
outcome = []

def worker(first, second, name):
    with first:
        ready.wait()                              # both now hold one lock
        if second.acquire(timeout=0.2):
            second.release()
            outcome.append((name, "ok"))
        else:
            outcome.append((name, "stuck"))       # without a timeout this would wait forever
        ready.wait()

t1 = threading.Thread(target=worker, args=(a, b, "t1"))
t2 = threading.Thread(target=worker, args=(b, a, "t2"))
t1.start(); t2.start(); t1.join(); t2.join()
print(sorted(outcome))
```

```text
[('t1', 'stuck'), ('t2', 'stuck')]
```

## Четыре условия

1. Взаимное исключение: ресурсом владеет один.
2. Удержание и ожидание: держим одно, ждём другое.
3. Нет принудительного отъёма.
4. Циклическое ожидание.

## Единый порядок

```python
import threading

def transfer(accounts, source, target, amount):
    first, second = sorted([source, target], key=id)      # one global order for any pair
    with accounts[first]["lock"], accounts[second]["lock"]:
        accounts[source]["money"] -= amount
        accounts[target]["money"] += amount

accounts = {k: {"money": 100, "lock": threading.Lock()} for k in ("ann", "bob")}
threads = [threading.Thread(target=transfer, args=(accounts, *pair, 1))
           for pair in [("ann", "bob"), ("bob", "ann")] * 100]
for t in threads: t.start()
for t in threads: t.join()
print([accounts[k]["money"] for k in accounts])
```

```text
[100, 100]
```

## Ошибки новичка

- ❌ Захватывать замки в порядке аргументов → ✅ в фиксированном порядке.
- ❌ Вызывать чужой код под своим замком → ✅ он может взять другой замок.
- ❌ Ждать бесконечно → ✅ тайм-аут и диагностика.

## Сценарий: обнаружение и избегание взаимной блокировки

Первая функция ищет цикл в графе ожидания «поток → поток, которого он ждёт». Вторая — алгоритм банкира: перед выдачей ресурса проверяет, остаётся ли состояние безопасным, то есть существует ли порядок, в котором все процессы смогут завершиться. Числа — классический учебный пример с тремя типами ресурсов.

`app.py`:

```python
def find_cycle(waits_for):
    """waits_for: {thread: thread it waits for}. Returns a cycle (deadlock) or None."""
    for start in waits_for:
        seen, node = [], start
        while node in waits_for and node not in seen:
            seen.append(node)
            node = waits_for[node]
        if node in seen:
            return seen[seen.index(node):]
    return None

print(find_cycle({"t1": "t2", "t2": "t3", "t3": "t1"}))   # t1 waits for t2, ... t3 waits for t1
print(find_cycle({"t1": "t2", "t2": "t3"}))               # t3 waits for nobody: no deadlock

def is_safe(available, allocation, maximum):
    """Banker's algorithm: can every process finish in some order?"""
    need = {p: [m - a for m, a in zip(maximum[p], allocation[p])] for p in allocation}
    work, done, order = list(available), set(), []
    while len(done) < len(allocation):
        for p in allocation:
            if p not in done and all(n <= w for n, w in zip(need[p], work)):
                work = [w + a for w, a in zip(work, allocation[p])]   # p finishes and returns resources
                done.add(p); order.append(p)
                break
        else:
            return None                                # nobody can finish: unsafe state
    return order

allocation = {"P0": [0, 1, 0], "P1": [2, 0, 0], "P2": [3, 0, 2], "P3": [2, 1, 1], "P4": [0, 0, 2]}
maximum = {"P0": [7, 5, 3], "P1": [3, 2, 2], "P2": [9, 0, 2], "P3": [2, 2, 2], "P4": [4, 3, 3]}
print("safe order:", is_safe([3, 3, 2], allocation, maximum))

# P1 asks for [1, 0, 2] more: grant it only if the state stays safe
request = [1, 0, 2]
available = [a - r for a, r in zip([3, 3, 2], request)]
allocation["P1"] = [a + r for a, r in zip(allocation["P1"], request)]
print("after granting P1:", is_safe(available, allocation, maximum))

# P0 asks for [0, 2, 0] more: same check
request = [0, 2, 0]
available2 = [a - r for a, r in zip(available, request)]
allocation["P0"] = [a + r for a, r in zip(allocation["P0"], request)]
print("after granting P0 as well:", is_safe(available2, allocation, maximum))
```

```text
['t1', 't2', 't3']
None
safe order: ['P1', 'P3', 'P0', 'P2', 'P4']
after granting P1: ['P1', 'P3', 'P0', 'P2', 'P4']
after granting P0 as well: None
```

### Разбор

- Граф `t1 → t2 → t3 → t1` замкнулся: найден цикл из трёх потоков — это и есть взаимная блокировка. В цепочке `t1 → t2 → t3` последний поток никого не ждёт, цикла нет.
- Для исходного состояния алгоритм нашёл безопасный порядок завершения процессов `P1, P3, P0, P2, P4`: пока он есть, всем можно гарантировать ресурсы.
- Запрос `P1` на `[1, 0, 2]` оставляет состояние безопасным, значит выдача разрешена.
- Следом запрос `P0` на `[0, 2, 0]` приводит к небезопасному состоянию (`None`): взаимная блокировка пока не наступила, но порядка завершения больше нет. Банкир отложил бы запрос `P0`.
- Небезопасное состояние не равно взаимной блокировке: оно значит, что гарантии нет. Цена избегания — заранее известные максимумы потребностей, поэтому в обычных системах так почти не делают.

## Когда что использовать

| Задача | Решение | Не подходит, лучше |
|---|---|---|
| несколько замков для одной операции | единый порядок захвата | порядок аргументов функции |
| внешний вызов под замком | вызывать вне замка | вызов чужого кода под своим замком |
| нужна диагностика | таймаут и журнал при `acquire` | бесконечное ожидание |
| система известна заранее | алгоритм банкира | обычные приложения: максимумы неизвестны |
| можно откатиться | захватить, при неудаче освободить всё и повторить | удержание и ожидание |

Сравнение с аналогами: В базах данных взаимные блокировки обнаруживает сама СУБД и прерывает одну из транзакций (см. [PostgreSQL](../../../postgresql/overview.ru.md), блокировки строк); в приложениях их предотвращают порядком захвата. Альтернатива замкам — обмен сообщениями без общего состояния ([Go](../../../golang/overview.ru.md), очереди): взаимные ожидания возможны и там, но через каналы. Оборотная сторона избегания — потеря параллелизма.

## Попробуйте сами

1. Какое из четырёх условий ломает единый порядок захвата замков?
2. Почему небезопасное состояние ещё не равно взаимной блокировке?
3. Что покажет `acquire(timeout=...)` вместо бесконечного ожидания?

<details>
<summary>Ответы</summary>

1. Циклическое ожидание: при общем порядке цикла не образуется (раздел «Единый порядок»).
2. Небезопасное состояние означает, что нет порядка завершения, гарантирующего успех; блокировка может не наступить (сценарий).
3. Возвращает `False` по истечении срока: поток может записать диагностику или освободить удерживаемые ресурсы (раздел «Классический случай»).

</details>

## Итоги

- Взаимная блокировка требует четырёх условий; достаточно сломать одно.
- Единый порядок захвата устраняет циклическое ожидание.
- Таймаут превращает вечное ожидание в обнаруживаемую ошибку.
- Цикл в графе ожидания — признак блокировки; алгоритм банкира проверяет безопасность состояния.
- Не вызывайте чужой код под своим замком.

**Дальше:** как ОС выделяет память программам — в [модуле 06](../06-memory-management/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Модели памяти и замки](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.ru.md)

## Источники

- [OSTEP: Common Concurrency Problems](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-bugs.pdf)
- [Python: threading — Lock.acquire](https://docs.python.org/3/library/threading.html#threading.Lock.acquire)
