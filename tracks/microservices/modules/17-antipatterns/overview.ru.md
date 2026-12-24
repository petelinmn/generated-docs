---
title: "Антипаттерны микросервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 17-antipatterns
part: 3
levels: [1, 2, 3, 4]
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Антипаттерны микросервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Большинство неудач с микросервисами повторяются: распределённый монолит, сервисы-«нанодетали», болтливые вызовы, общая база, цепочки синхронных вызовов, отсутствие владельца. Они возникают, когда границы проведены неверно или распределённая система создана без инфраструктуры и дисциплины. Знание типичных ошибок помогает заметить их до того, как они станут дорогими.

## Ключевые идеи

- Распределённый монолит: сервисы развёртывают только вместе, но платят за сеть.
- Слишком мелкие сервисы (nano) дают болтливость и фиксированные издержки на каждый.
- Общая база данных связывает сервисы схемой и мешает независимым изменениям.
- Циклы зависимостей и длинные цепочки синхронных вызовов снижают доступность.
- Микросервисы без автоматизации, наблюдаемости и владельцев становятся неуправляемыми.
- Переход «потому что модно» без проблемы, которую он решает, — самый дорогой антипаттерн.
- Лечат антипаттерны пересмотром границ, а не добавлением инфраструктуры.

## Минимальный пример

```python
# Distributed monolith detector: a dependency cycle or a shared database means services deploy together.
deps = {"orders": {"payment", "stock"}, "payment": {"customers"}, "customers": {"orders"}, "stock": set()}
shared_db = {"orders": "db1", "payment": "db1", "stock": "db2", "customers": "db3"}

def cycles(deps):
    found = set()
    def dfs(node, path):
        for nxt in deps.get(node, ()):
            if nxt in path:
                cyc = path[path.index(nxt):] + [nxt]
                found.add(tuple(cyc))
            else:
                dfs(nxt, path + [nxt])
    for n in deps:
        dfs(n, [n])
    return {tuple(sorted(set(c))) for c in found}

print("cycles:", [" ".join(c) for c in cycles(deps)])
by_db = {}
for svc, db in shared_db.items():
    by_db.setdefault(db, []).append(svc)
print("shared databases:", {db: s for db, s in by_db.items() if len(s) > 1})
```

Вывод:

```text
cycles: ['customers orders payment']
shared databases: {'db1': ['orders', 'payment']}
```

## Когда применять, а когда нет

- ✅ Проверять систему на признаки антипаттернов регулярно, а не после аварии.
- ✅ Перед дроблением сервиса оценить издержки и выгоду.
- ❌ Не лечить распределённый монолит сервис-мешем: проблема в границах.
- ❌ Не вводить микросервисы без проблемы, которую они решают.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | распределённый монолит, болтливость, стоимость дробления на моделях |
| [2. Продвинутая](advanced.ru.md) | каталог антипаттернов, признаки, лечение |
| [3. Экспертная](expert.ru.md) | диагностика, метрики, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: организация и закон Конвея](../16-organization/overview.ru.md)
- Следующий модуль: [18 · Много регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)
- [Что такое микросервисы](../01-what-are-microservices/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
