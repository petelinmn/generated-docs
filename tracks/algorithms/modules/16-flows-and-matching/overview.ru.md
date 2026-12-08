---
title: "Потоки и паросочетания"
lang: ru
track: algorithms
kind: module
doc: overview
slug: 16-flows-and-matching
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, max-flow, min-cut, bipartite-matching, graph]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Потоки и паросочетания

🌐 **Русский** · [English](overview.en.md)

## Коротко

Задача о потоке: сколько можно прокачать из источника в сток по сети с ограниченными пропускными способностями. К ней сводятся назначение исполнителей на задачи, расписания, поиск непересекающихся путей и узких мест. Теорема о максимальном потоке и минимальном разрезе связывает объём с самым узким местом.

## Ключевые идеи

- Поток не превышает пропускную способность и сохраняется в промежуточных вершинах.
- Остаточная сеть позволяет отменять прежние решения.
- Пока есть увеличивающий путь, поток не максимален.
- Максимальный поток равен минимальному разрезу.
- Паросочетание — поток с единичными ёмкостями.
- Главное умение — свести задачу к сети.

## Минимальный пример

```python
def matching(graph):
    owner = {}                                  # job -> worker
    def assign(worker, seen):
        for job in graph[worker]:
            if job in seen:
                continue
            seen.add(job)
            if job not in owner or assign(owner[job], seen):    # move the current owner
                owner[job] = worker
                return True
        return False
    for worker in graph:
        assign(worker, set())
    return owner

print(matching({"ann": ["db", "ui"], "bob": ["db"], "eve": ["ui", "ops"]}))
```

```text
{'db': 'bob', 'ui': 'ann', 'ops': 'eve'}
```

## Когда применять, а когда нет

- ✅ Распределение ресурсов с ограничениями, назначения, надёжность сетей.
- ✅ Поиск узкого места.
- ❌ Нужен один кратчайший путь: [Дейкстра](../09-shortest-paths-and-mst/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сеть, паросочетание, увеличивающие пути |
| [2. Продвинутая теория](advanced.ru.md) | Эдмондс — Карп, минимальный разрез, сведения |
| [3. Экспертная теория](expert.ru.md) | алгоритмы, назначения с ценой, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn algorithms 16-flows-and-matching level 5` |
| 6. Тесты | ещё не создан — `/learn algorithms 16-flows-and-matching level 6` |

## Связанные материалы

- Пререквизиты: [08 · Графы](../08-graphs/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- Теория графов: [дискретная математика](../../../theory-of-computation/overview.ru.md)
