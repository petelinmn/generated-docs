---
title: "Перебор с возвратом"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 12-backtracking
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, backtracking, branch-and-bound, combinatorics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Перебор с возвратом

🌐 **Русский** · [English](overview.en.md)

## Коротко

Перебор с возвратом (backtracking) строит решение по шагам: делает выбор, идёт глубже, а если тупик — отменяет выбор и пробует другой. Это систематический обход дерева вариантов. Сила метода в отсечениях: чем раньше отброшена безнадёжная ветвь, тем меньше работы.

## Ключевые идеи

- Три действия: выбрать, исследовать, отменить.
- Пространство решений растёт экспоненциально или факториально.
- Отсечения проверяют ограничения как можно раньше.
- Порядок выбора влияет на скорость в разы.
- Ветви и границы отбрасывают то, что не может стать лучше найденного.
- Генераторы не держат все решения в памяти.

## Минимальный пример

```python
def subsets(items):
    result, current = [], []
    def go(i):
        if i == len(items):
            result.append(current.copy())
            return
        go(i + 1)                      # skip
        current.append(items[i])
        go(i + 1)                      # take
        current.pop()                  # undo
    go(0)
    return result

print(subsets("abc"))
```

```text
[[], ['c'], ['b'], ['b', 'c'], ['a'], ['a', 'c'], ['a', 'b'], ['a', 'b', 'c']]
```

## Когда применять, а когда нет

- ✅ Нужно найти все решения или любое при жёстких ограничениях: головоломки, расстановки.
- ✅ Входы небольшие или отсечения сильные.
- ❌ Нужен только оптимум или количество при повторяющихся состояниях: [ДП](../11-dynamic-programming/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подмножества, перестановки, шаблон перебора |
| [2. Продвинутая теория](advanced.ru.md) | отсечения, ферзи, повторы, ветви и границы |
| [3. Экспертная теория](expert.ru.md) | эвристики порядка, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 12-backtracking level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 12-backtracking level 6` |

## Связанные материалы

- [Битовые операции](../04b-bit-manipulation/overview.ru.md)
- Пререквизиты: [04 · Рекурсия](../04-recursion-and-binary-search/overview.ru.md)
- Дальше: [13 · Строковые алгоритмы](../13-string-algorithms/overview.ru.md)
- Трудные задачи: [теория вычислений](../../../theory-of-computation/overview.ru.md), [09 · классы сложности](../../../theory-of-computation/modules/09-complexity-classes/overview.ru.md)
