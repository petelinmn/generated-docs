---
title: "Структурные паттерны GoF"
lang: ru
track: software-design
kind: module
doc: overview
slug: 04-structural-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Структурные паттерны GoF

🌐 **Русский** · [English](overview.en.md)

> Семь паттернов «банды четырёх» о том, как составлять классы и объекты в более крупные структуры: Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy.

## Коротко

Структурные паттерны описывают, **как объекты соединяются друг с другом**, не меняя самих объектов. Почти все они опираются на композицию и общий интерфейс: оболочка хранит другой объект и делегирует ему работу ([композиция вместо наследования](../02-core-principles/overview.ru.md)). Различаются они **намерением**: Adapter согласует несовместимые интерфейсы, Bridge разделяет абстракцию и реализацию, Composite собирает дерево, Decorator добавляет поведение, Facade упрощает вход в подсистему, Flyweight экономит память общими объектами, Proxy подменяет объект и контролирует доступ к нему.

## Ключевые идеи

- **Оболочка с тем же интерфейсом**: Decorator и Proxy неотличимы по структуре — различает только цель (добавить поведение или контролировать доступ).
- **Adapter меняет интерфейс, Decorator — нет**: адаптер нужен, когда существующий код «не подходит по форме».
- **Bridge — про заранее разделённые оси изменений**: он предотвращает взрыв подклассов «абстракция × реализация».
- **Composite даёт единый интерфейс листу и ветви**, поэтому клиент не различает один элемент и дерево.
- **Facade ничего не запрещает**: подсистему по-прежнему можно использовать напрямую.
- **Flyweight работает только с неизменяемым общим состоянием**: общий изменяемый объект — источник ошибок.
- **Паттерн — не цель**: в Python многое заменяют функции и динамические возможности языка.

## Минимальный пример

Adapter приводит «чужой» класс к интерфейсу, который ожидает приложение:

```python
class LegacySensor:                              # third-party code we cannot change
    def read_fahrenheit(self) -> float:
        return 98.6


class SensorAdapter:                             # exposes the interface our application expects
    def __init__(self, legacy: LegacySensor) -> None:
        self._legacy = legacy

    def celsius(self) -> float:
        return round((self._legacy.read_fahrenheit() - 32) * 5 / 9, 1)


sensor = SensorAdapter(LegacySensor())
print(f"{sensor.celsius()} C")
```

```text
37.0 C
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Паттерн |
|---|---|
| Подключить класс с неподходящим интерфейсом | Adapter |
| Независимо менять абстракцию и реализацию | Bridge |
| Работать с деревом «часть—целое» единообразно | Composite |
| Добавлять поведение объекту, не плодя подклассы | Decorator |
| Дать простой вход в сложную подсистему | Facade |
| Хранить очень много похожих объектов | Flyweight |
| Отложить создание, кэшировать, проверять права | Proxy |

- ❌ Не оборачивайте объект «на всякий случай»: каждая оболочка — ещё один слой в стеке вызовов.
- ❌ Не называйте любую обёртку фасадом: фасад упрощает подсистему, а не просто переименовывает методы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | семь паттернов с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | Decorator против Proxy и Adapter, Composite и безопасность типов, динамические прокси, как выбрать |
| [3. Экспертная теория](expert.ru.md) | справочник паттернов GoF, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 04-structural-patterns level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 04-structural-patterns level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/overview.ru.md), [03 · Порождающие паттерны](../03-creational-patterns/overview.ru.md)
- Дальше: [05 · Поведенческие паттерны GoF, часть 1](../05-behavioral-patterns-1/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md), [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
