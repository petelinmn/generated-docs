---
title: "Взаимные блокировки"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 05-deadlocks
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Взаимные блокировки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Взаимная блокировка — это когда участники по кругу ждут ресурсы друг друга и никто не продвинется. Для неё нужны одновременно четыре условия, и достаточно разрушить одно. На практике помогают единый порядок захвата, тайм-ауты и обнаружение циклов.

## Ключевые идеи

- Четыре условия Коффмана должны выполняться вместе.
- Единый порядок захвата убирает циклическое ожидание.
- Тайм-аут и откат позволяют выбраться.
- Обнаружение — это поиск цикла в графе ожидания.
- Алгоритм банкира избегает небезопасных состояний.
- Блокировки бывают не только на мьютексах: пулы, транзакции, очереди.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Любой код, берущий больше одного ресурса.
- ✅ Разбор зависаний в БД и пулах.
- ❌ Алгоритм банкира в прикладном коде почти не нужен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что это и условия Коффмана |
| [2. Продвинутая теория](advanced.ru.md) | предотвращение, обнаружение, банкир |
| [3. Экспертная теория](expert.ru.md) | пулы, async, базы данных, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 05-deadlocks level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 05-deadlocks level 6` |

## Связанные материалы

- Пререквизиты: [04 · Синхронизация](../04-synchronization/overview.ru.md)
- Дальше: [06 · Управление памятью](../06-memory-management/overview.ru.md)
- Поиск цикла: [графы](../../../algorithms/modules/08-graphs/overview.ru.md)
