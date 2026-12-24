---
title: "Организация и закон Конвея"
lang: ru
track: microservices
kind: module
doc: overview
slug: 16-organization
part: 3
levels: [1, 2, 3, 4]
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Организация и закон Конвея

🌐 **Русский** · [English](overview.en.md)

## Коротко

Микросервисы — решение не только технологическое, но и организационное. Закон Конвея гласит: структура системы повторяет структуру общения команд, которые её строят. Поэтому границы сервисов и границы команд проектируют вместе: команда владеет сервисами целиком и «сквозно», а нагрузка на неё ограничена. Без этого независимое развёртывание превращается в ожидание других команд.

## Ключевые идеи

- Закон Конвея: система копирует структуру коммуникаций организации.
- Обратный манёвр Конвея: сначала проектируют команды, чтобы получить нужную архитектуру.
- Команда владеет сервисом от кода до эксплуатации: «вы построили — вы запускаете».
- Команды по слоям (UI, логика, база) создают передачи работы между ними; команды по функциональности — нет.
- Когнитивная нагрузка команды ограничивает число сервисов, которыми она владеет.
- Платформенная команда даёт внутренние инструменты, а не принимает чужую работу.
- Границы владения должны совпадать с ограниченными контекстами ([[02]]).

## Минимальный пример

```python
# Conway's law: the system copies the communication structure of the teams that build it.
features = ["gift cards", "split payments", "stock alerts", "faster delivery"]

# Every feature needs UI, business logic and data changes.
layers = ("web", "backend", "db")

def handoffs_layered():
    # layered teams: each feature crosses every layer team
    return {f: len(layers) for f in features}

def handoffs_feature_teams():
    # feature teams: one team owns UI, logic and data of its area
    return {f: 1 for f in features}

layered, owned = handoffs_layered(), handoffs_feature_teams()
print("teams touched per feature, layered teams :", layered)
print("teams touched per feature, feature teams :", owned)
print("handoffs between teams for these 4 features:", sum(layered.values()) - len(features), "vs", sum(owned.values()) - len(features))
```

Вывод:

```text
teams touched per feature, layered teams : {'gift cards': 3, 'split payments': 3, 'stock alerts': 3, 'faster delivery': 3}
teams touched per feature, feature teams : {'gift cards': 1, 'split payments': 1, 'stock alerts': 1, 'faster delivery': 1}
handoffs between teams for these 4 features: 8 vs 0
```

## Когда применять, а когда нет

- ✅ Много сервисов и несколько команд: нужны ясные границы владения.
- ✅ Изменения часто затрагивают несколько команд: пересмотреть границы.
- ❌ Не делить на микросервисы раньше, чем появятся команды, которые ими владеют.
- ❌ Не отдавать один сервис нескольким командам без владельца.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | закон Конвея, команды по функциональности, нагрузка на команду на моделях |
| [2. Продвинутая](advanced.ru.md) | Team Topologies, платформенная команда, владение и дежурства |
| [3. Экспертная](expert.ru.md) | подвохи реорганизации, анти-шаблоны, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)
- Следующий модуль: [17 · Антипаттерны](../17-antipatterns/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Миграция](../13-migration/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
