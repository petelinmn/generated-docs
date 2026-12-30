---
title: "Алгоритмы и структуры данных"
lang: ru
track: algorithms
kind: track
doc: overview
slug: algorithms
tags: [computer-science, algorithms, data-structures, complexity]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-29
---

# Алгоритмы и структуры данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Алгоритм — точная последовательность шагов, решающая задачу, а структура данных — способ хранить данные так, чтобы нужные операции выполнялись быстро. Этот трек учит оценивать стоимость решения до того, как оно написано, и выбирать структуру под задачу. Примеры написаны на Python: он близок к псевдокоду и не отвлекает от сути.

**Пререквизиты:** основы любого языка; примеры читаются после [основ Python](../python/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.12+ |
| Менеджер проектов | [uv](https://docs.astral.sh/uv/) |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |
| Запустить один пример | `uv run python examples/ex01_name.py` |

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Анализ сложности](modules/01-complexity-analysis/overview.ru.md) — O, Ω, Θ, худший и средний случай, амортизированный анализ, память
- [02 · Массивы и связные списки](modules/02-arrays-and-linked-lists/overview.ru.md) — динамический массив, односвязный и двусвязный список, локальность памяти, два указателя
- [03 · Стеки, очереди и хеш-таблицы](modules/03-stacks-queues-hash-tables/overview.ru.md) — LIFO и FIFO, дек, монотонный стек, хеш-функции, коллизии, расширение таблицы
- [04 · Рекурсия и бинарный поиск](modules/04-recursion-and-binary-search/overview.ru.md) — стек вызовов, разделяй и властвуй, основная теорема, поиск по ответу
- [04a · Два указателя и скользящее окно](modules/04a-two-pointers/overview.ru.md) — встречные указатели, окна, префиксные суммы, монотонная очередь
- [04b · Битовые операции](modules/04b-bit-manipulation/overview.ru.md) — флаги, XOR, перебор подмножеств, ДП по маскам
- [05 · Сортировки](modules/05-sorting/overview.ru.md) — вставками, слиянием, быстрая, пирамидальная, подсчётом, поразрядная, устойчивость, Timsort

### Часть 2. Продвинутые темы

- [06 · Деревья поиска](modules/06-trees/overview.ru.md) — обходы, BST, балансировка, AVL, красно-чёрные деревья, B-деревья
- [07 · Кучи и очереди с приоритетом](modules/07-heaps-and-priority-queues/overview.ru.md) — двоичная куча, heapify, top-k, медиана потока
- [08 · Графы и обходы](modules/08-graphs/overview.ru.md) — представления, BFS, DFS, компоненты связности, топологическая сортировка
- [09 · Кратчайшие пути и остовные деревья](modules/09-shortest-paths-and-mst/overview.ru.md) — Дейкстра, Беллман — Форд, Флойд — Уоршелл, A*, Краскал, Прим, система непересекающихся множеств
- [10 · Жадные алгоритмы](modules/10-greedy/overview.ru.md) — выбор отрезков, коды Хаффмана, когда жадность не работает
- [11 · Динамическое программирование](modules/11-dynamic-programming/overview.ru.md) — мемоизация и табуляция, рюкзак, LCS, редакционное расстояние
- [12 · Перебор с возвратом](modules/12-backtracking/overview.ru.md) — перестановки, подмножества, отсечения, ветви и границы

### Часть 3. Темы для опытных

- [13 · Строковые алгоритмы](modules/13-string-algorithms/overview.ru.md) — префикс-функция, KMP, Рабин — Карп, Z-функция, суффиксный массив
- [14 · Запросы на отрезках и префиксные деревья](modules/14-range-queries/overview.ru.md) — дерево отрезков, дерево Фенвика, разреженная таблица, trie
- [15 · Вероятностные структуры и рандомизация](modules/15-probabilistic-structures/overview.ru.md) — фильтр Блума, Count-Min, HyperLogLog, skip list, reservoir sampling
- [16 · Потоки и паросочетания](modules/16-flows-and-matching/overview.ru.md) — максимальный поток, минимальный разрез, двудольные паросочетания

## Связанные треки

- [Python](../python/overview.ru.md) — язык примеров и встроенные структуры данных
- [Теория вычислений](../theory-of-computation/overview.ru.md) — доказательства, графы и пределы эффективных алгоритмов
- [C# / .NET](../csharp/overview.ru.md) — коллекции .NET построены на тех же структурах
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC, репликация, шардирование изнутри
- [Тестирование](../testing/overview.ru.md)
- [Unity](../unity/overview.ru.md)

## Источники

- [Python: Time Complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [MIT 6.006 Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
