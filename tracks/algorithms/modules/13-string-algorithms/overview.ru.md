---
title: "Строковые алгоритмы"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 13-string-algorithms
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Строковые алгоритмы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Строковые алгоритмы ищут образцы в тексте, дополняют слова и сравнивают последовательности. Их общая идея — не сравнивать заново то, что уже известно о строке: для этого строят таблицы префиксов, хеши, деревья и массивы суффиксов.

## Ключевые идеи

- Наивный поиск в худшем случае `O(n·m)`.
- Префикс-функция даёт поиск за `O(n + m)` (КМП).
- Скользящий хеш (Рабин — Карп) сравнивает окна за `O(1)`.
- Бор (trie) хранит общие префиксы один раз.
- Ахо — Корасик ищет много образцов за один проход.
- Для Unicode «одинаковые на вид» строки могут быть разными.

## Минимальный пример

```python
def kmp_find_all(text, pattern):
    pi = [0] * len(pattern)
    for i in range(1, len(pattern)):
        k = pi[i - 1]
        while k and pattern[i] != pattern[k]:
            k = pi[k - 1]
        pi[i] = k + (pattern[i] == pattern[k])
    found, k = [], 0
    for i, ch in enumerate(text):          # the text index never moves back
        while k and ch != pattern[k]:
            k = pi[k - 1]
        k += ch == pattern[k]
        if k == len(pattern):
            found.append(i - k + 1)
            k = pi[k - 1]
    return found

print(kmp_find_all("abababacaba", "aba"))
```

```text
[0, 2, 4, 8]
```

## Когда применять, а когда нет

- ✅ Многократный поиск, много образцов, автодополнение, анализ последовательностей.
- ✅ Поток, по которому нельзя вернуться назад.
- ❌ Обычный поиск подстроки: берите встроенные `in` и `find`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | наивный поиск, префикс-функция, КМП |
| [2. Продвинутая теория](advanced.ru.md) | Рабин — Карп, бор, Ахо — Корасик |
| [3. Экспертная теория](expert.ru.md) | Z-функция, суффиксный массив, Unicode, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 13-string-algorithms level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 13-string-algorithms level 6` |

## Связанные материалы

- Пререквизиты: [03 · Хеш-таблицы](../03-stacks-queues-hash-tables/overview.ru.md), [06 · Деревья](../06-trees/overview.ru.md)
- Дальше: [14 · Запросы на отрезках и префиксные деревья](../14-range-queries/overview.ru.md)
- Сравнение строк: [редакционное расстояние](../11-dynamic-programming/overview.ru.md)
- Теория: [конечные автоматы и регулярные языки](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)
