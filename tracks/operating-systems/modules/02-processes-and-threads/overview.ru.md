---
title: "Процессы и потоки"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 02-processes-and-threads
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессы и потоки

🌐 **Русский** · [English](overview.en.md)

## Коротко

Процесс — это запущенная программа со своим адресным пространством и ресурсами. Поток — последовательность выполнения внутри процесса: потоки делят память, но имеют собственные стек и регистры. Корутины и зелёные потоки переключаются в пространстве пользователя и обходятся дешевле.

## Ключевые идеи

- Процесс изолирует, поток разделяет.
- Состояния: готов, выполняется, ждёт, завершён.
- Переключение контекста сохраняет и восстанавливает регистры.
- `fork` копирует процесс, `exec` заменяет программу.
- Завершённый, но не «собранный» процесс — зомби.
- Корутины переключаются только в точках ожидания.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Процессы — для изоляции и параллельных вычислений в CPython с GIL.
- ✅ Потоки и корутины — для ожидания ввода-вывода.
- ❌ Не создавать поток на каждую мелкую задачу: использовать пул.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | процессы, потоки, изоляция |
| [2. Продвинутая теория](advanced.ru.md) | состояния, переключение, fork/exec, пулы |
| [3. Экспертная теория](expert.ru.md) | модели потоков, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 02-processes-and-threads level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 02-processes-and-threads level 6` |

## Связанные материалы

- Пререквизиты: [01 · Что делает ОС](../01-os-structure/overview.ru.md)
- Дальше: [03 · Планирование процессора](../03-cpu-scheduling/overview.ru.md)
- В языках: [Python: конкурентность](../../../python/modules/15-concurrency/overview.ru.md), [asyncio](../../../python/modules/14-asyncio/overview.ru.md)
