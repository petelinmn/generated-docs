---
title: "Архитектурные шаблоны"
lang: ru
track: software-design
kind: module
doc: overview
slug: 10-architectural-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [layered-architecture,hexagonal-architecture,onion-architecture,clean-architecture,ports-and-adapters,dependency-rule]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Архитектурные шаблоны

🌐 **Русский** · [English](overview.en.md)

> Как организовать приложение целиком: многослойная, гексагональная (порты и адаптеры), луковая и чистая архитектуры — и общее правило зависимостей, которое их объединяет.

## Коротко

Паттерны GoF описывают отдельные классы; **архитектурные шаблоны** описывают приложение целиком — какие у него части и в какую сторону направлены зависимости. В **многослойной** архитектуре слои зависят сверху вниз (интерфейс → бизнес-логика → данные). В **гексагональной** (порты и адаптеры), **луковой** и **чистой** архитектурах домен находится в центре и ни от чего не зависит, а база данных, UI и внешние службы подключаются снаружи через интерфейсы. Общая идея — **правило зависимостей**: зависимости направлены внутрь, к домену. Это применение [DIP](../01-solid/overview.ru.md) и [внедрения зависимостей](../07-dependency-injection/overview.ru.md) в масштабе приложения; в масштабе системы те же вопросы разбирает [трек по проектированию систем](../../../system-design/modules/11-architecture-styles/overview.ru.md).

## Ключевые идеи

- **Направление зависимостей важнее числа слоёв**: бизнес-логика не должна знать про базу и UI.
- **Многослойная архитектура проста, но по умолчанию тянет зависимость к данным**: слои сверху вниз, домен зависит от хранилища.
- **Порты и адаптеры**: ядро определяет интерфейсы (порты), внешний мир реализует их (адаптеры).
- **Луковая и чистая архитектуры — то же правило в виде колец**: домен — центр, инфраструктура — внешнее кольцо.
- **Правило зависимостей проверяют тестами архитектуры**, а не только ревью.
- **Не каждому приложению нужны кольца**: для простого CRUD достаточно двух-трёх слоёв.
- **Архитектура — это решения, которые дорого менять**: выбирайте их осознанно.

## Минимальный пример

Три слоя: каждый обращается только к нижнему:

```python
class OrderStore:                                # data layer: the lowest, knows nothing about the layers above
    def __init__(self) -> None:
        self._rows = {1: 120, 2: 40}

    def find(self, id: int):
        return self._rows.get(id)


class OrderService:                              # business layer: depends only on the data layer
    def __init__(self, store: OrderStore) -> None:
        self._store = store

    def describe(self, id: int) -> str:
        total = self._store.find(id)
        if total is None:
            return "unknown order"
        return f"big order: {total}" if total > 100 else f"small order: {total}"


class OrderPage:                                 # presentation layer: depends only on the business layer
    def __init__(self, service: OrderService) -> None:
        self._service = service

    def render(self, id: int) -> str:
        return f"<p>{self._service.describe(id)}</p>"


page = OrderPage(OrderService(OrderStore()))
for id in (1, 2, 3):
    print(page.render(id))
```

```text
<p>big order: 120</p>
<p>small order: 40</p>
<p>unknown order</p>
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что взять |
|---|---|
| Простое приложение, в основном CRUD | многослойная архитектура |
| Сложная доменная логика, много внешних систем | гексагональная, луковая или чистая |
| Нужны тесты домена без базы и UI | порты и адаптеры |
| Несколько интерфейсов к одному ядру (HTTP, консоль, очередь) | гексагональная |
| Маленькая утилита или скрипт | без архитектурных шаблонов |

- ❌ Не вводите кольца и порты для приложения, которое хранит три таблицы.
- ❌ Не называйте архитектуру «чистой», если домен импортирует ORM.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | слои, порты и адаптеры, чистая архитектура, правило зависимостей |
| [2. Продвинутая теория](advanced.ru.md) | сравнение шаблонов, тесты архитектуры, границы и DTO, миграция |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 10-architectural-patterns level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 10-architectural-patterns level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md), [09 · Паттерны доступа к данным](../09-data-access-patterns/overview.ru.md)
- Дальше: [11 · Предметно-ориентированное проектирование](../11-domain-driven-design/overview.ru.md)
- В C#: [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)
- В проектировании систем: [Стили архитектуры](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- Рецепт: [Архитектура плагинов](../../recipes/plugin-architecture/overview.ru.md)
- Дальше по теме API: [15 · REST как архитектурный стиль](../15-rest-architecture/overview.ru.md)
