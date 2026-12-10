---
title: "Ассемблер и вызовы функций"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 04-assembly-and-calls
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ассемблер и вызовы функций

🌐 **Русский** · [English](overview.en.md)

## Коротко

Ассемблер — это машинные инструкции в читаемом виде. Ветвления и циклы превращаются в сравнения и переходы, а вызов функции — в соглашение о том, где лежат аргументы, куда вернуться и какие регистры нужно сохранить. Стек вызовов хранит кадры функций.

## Ключевые идеи

- `if` и циклы — это условные переходы.
- Вызов запоминает адрес возврата.
- Кадр стека хранит локальные переменные и сохранённые регистры.
- Соглашение о вызовах — часть ABI.
- Стек ограничен: глубокая рекурсия его переполняет.
- Переполнение буфера на стеке — классическая уязвимость.

## Минимальный пример

```python
stack = []

def factorial(n, depth=0):
    stack.append(f"factorial(n={n})")           # a new frame is pushed
    if n == 1:
        print(*stack, sep=" -> ")
        result = 1
    else:
        result = n * factorial(n - 1, depth + 1)
    stack.pop()                                  # the frame is popped on return
    return result

print(factorial(3))
```

```text
factorial(n=3) -> factorial(n=2) -> factorial(n=1)
6
```

## Когда применять, а когда нет

- ✅ Отладка падений, чтение дизассемблера и трассировок стека.
- ✅ Взаимодействие языков через нативные вызовы.
- ❌ Писать на ассемблере прикладной код почти не нужно.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стек вызовов, кадры, циклы как переходы |
| [2. Продвинутая теория](advanced.ru.md) | соглашения о вызовах и выравнивание |
| [3. Экспертная теория](expert.ru.md) | ABI разных платформ, уязвимости, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 04-assembly-and-calls level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 04-assembly-and-calls level 6` |

## Связанные материалы

- Пререквизиты: [03 · Процессор и команды](../03-cpu-and-instructions/overview.ru.md)
- Дальше: [05 · Иерархия памяти и кеши](../05-memory-hierarchy/overview.ru.md)
- Рекурсия: [алгоритмы](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md)
- В других треках: [генерация кода](../../../compilers/modules/08-code-generation/overview.ru.md) — выбор инструкций, регистры и соглашения о вызовах в компиляторе
