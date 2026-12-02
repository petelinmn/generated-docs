---
title: "Порождающие паттерны GoF"
lang: ru
track: software-design
kind: module
doc: overview
slug: 03-creational-patterns
part: 1
levels: [1, 2, 3, 4]
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Порождающие паттерны GoF

🌐 **Русский** · [English](overview.en.md)

> Пять паттернов «банды четырёх», отвечающих на вопрос «как создавать объекты»: Singleton, Factory Method, Abstract Factory, Builder, Prototype — и почему создание объектов нужно развязывать от их использования.

## Коротко

Порождающие паттерны скрывают, **как и какой именно** объект создаётся, чтобы остальной код зависел от абстракции, а не от конкретного класса ([DIP](../01-solid/overview.ru.md)). Из 23 паттернов GoF пять порождающих: **Singleton** (единственный экземпляр), **Factory Method** (подкласс выбирает, что создать), **Abstract Factory** (семейство согласованных объектов), **Builder** (пошаговая сборка сложного объекта) и **Prototype** (копирование готового образца). На практике добавляют «простую фабрику» (реестр создателей) — это не паттерн GoF, но самый частый приём.

## Ключевые идеи

- **Создание — отдельная ответственность**: `new` рассыпан по коду — значит, замена реализации требует правок везде.
- **Singleton опасен**: это глобальное состояние; в приложениях лучше один экземпляр в контейнере, а не статический.
- **Factory Method** оставляет алгоритм в базе, а выбор продукта — подклассам.
- **Abstract Factory** гарантирует, что продукты семейства подходят друг другу (светлая тема не смешается с тёмной).
- **Builder** нужен, когда у объекта много параметров и правил валидации; в Python его часто заменяют именованные аргументы.
- **Prototype** требует решить, что копировать глубоко: неглубокая копия делит вложенные объекты.
- **Паттерн — не цель**: применяйте, когда создание действительно сложно или меняется.

## Минимальный пример

Самая простая фабрика — реестр: формат отчёта выбирается по строке, а вызывающий код не знает классов:

```python
class CsvExporter:
    def export(self, rows):
        return ",".join(rows)


class JsonExporter:
    def export(self, rows):
        return "[" + ",".join(f'"{r}"' for r in rows) + "]"


# Not a GoF pattern, but the most common "factory" in practice: a registry of creators.
_creators = {"csv": CsvExporter, "json": JsonExporter}


def create_exporter(fmt: str):
    try:
        return _creators[fmt]()
    except KeyError:
        raise ValueError(f"unknown format '{fmt}'") from None


print(create_exporter("json").export(["x", "y"]))
try:
    create_exporter("xml")
except ValueError as e:
    print(e)
```

```text
["x","y"]
unknown format 'xml'
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Паттерн |
|---|---|
| Выбирать реализацию по конфигурации или параметру | простая фабрика, Factory Method |
| Создавать согласованные наборы объектов | Abstract Factory |
| Собирать объект из многих необязательных частей с проверкой | Builder |
| Дёшево получить копию готового сложного объекта | Prototype |
| Ровно один общий ресурс | один экземпляр под управлением контейнера (не классический Singleton) |

- ❌ Не вводите фабрику для класса, который создаётся в одном месте и не меняется.
- ❌ Не используйте Singleton как «удобный глобальный доступ».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пять паттернов и простая фабрика: код на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | потокобезопасность, Singleton против DI, Builder против kwargs, глубокое копирование, как выбрать |
| [3. Экспертная теория](expert.ru.md) | справочник паттернов GoF, связи, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 03-creational-patterns level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 03-creational-patterns level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/overview.ru.md)
- Дальше: [04 · Структурные паттерны GoF](../04-structural-patterns/overview.ru.md)
- В C#: [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md), [Основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
