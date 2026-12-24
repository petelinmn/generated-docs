---
title: "Миграция с монолита"
lang: ru
track: microservices
kind: module
doc: overview
slug: 13-migration
part: 3
levels: [1, 2, 3, 4]
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Миграция с монолита

🌐 **Русский** · [English](overview.en.md)

## Коротко

Переписать монолит с нуля и переключиться за один день почти всегда заканчивается провалом. Надёжный путь — постепенный: фасад направляет часть маршрутов в новые сервисы (strangler fig), слой защиты от повреждения (anti-corruption layer) переводит старую модель в новую, ветвление по абстракции подменяет реализацию за интерфейсом. Данные выносят отдельно и осторожно, сравнивая результаты старого и нового кода в теневом режиме.

## Ключевые идеи

- Постепенная миграция: каждый шаг выпускается и откатывается отдельно.
- Strangler fig: фасад маршрутизирует по частям, старое «душится» новым.
- Anti-corruption layer: переводчик между старой моделью и чистой моделью нового сервиса.
- Ветвление по абстракции: реализацию прячут за интерфейсом и заменяют без остановки.
- Теневой режим сравнивает результаты старого и нового кода до переключения.
- Данные выносят последними: сначала поведение, затем хранилище.
- Начинать с части, которая меняется часто или нужна масштабу, а не с самой запутанной.

## Минимальный пример

```python
# Strangler fig: a facade routes each route to the monolith or to a new service; migration is incremental.
def monolith(path):
    return f"monolith handled {path}"

def new_reviews(path):
    return f"reviews-service handled {path}"

MIGRATED = set()

def facade(path):
    handler = new_reviews if path in MIGRATED else monolith
    return handler(path)

print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.add("/reviews")                 # switch one route, the rest stays untouched
print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.discard("/reviews")             # rollback is removing the route from the set
print(facade("/reviews"))
```

Вывод:

```text
monolith handled /reviews
monolith handled /orders
reviews-service handled /reviews
monolith handled /orders
monolith handled /reviews
```

## Когда применять, а когда нет

- ✅ Монолит тормозит команды: постепенно выносить части с понятными границами.
- ✅ Нужна безопасная замена модуля: ветвление по абстракции и теневой режим.
- ❌ «Большое переписывание»: годы без выпусков и без ценности.
- ❌ Не выносить часть, если выгода неясна: модульный монолит может быть достаточен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | strangler fig, anti-corruption layer, ветвление по абстракции на моделях |
| [2. Продвинутая](advanced.ru.md) | вынос данных, теневой режим, выбор порядка, дублирование записи |
| [3. Экспертная](expert.ru.md) | подвохи миграции, организационная часть, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: развёртывание](../12-deployment/overview.ru.md)
- Следующий модуль: [14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
