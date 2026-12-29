---
title: "Проектирование ПО: принципы и паттерны"
lang: ru
track: software-design
kind: track
doc: overview
slug: software-design
tags: [software-design, design-patterns, solid, gof, architecture, refactoring]
versions: "C# 15 (.NET 11); Python 3.12+"
default_level: 4
status: verified
updated: 2026-12-29
---

# Проектирование ПО: принципы и паттерны

🌐 **Русский** · [English](overview.en.md)

## Коротко

Проектирование ПО — это умение устроить код так, чтобы его было дёшево менять: принципы (SOLID, DRY, закон Деметры), типовые решения (23 паттерна «банды четырёх», корпоративные и архитектурные шаблоны) и признаки, по которым плохой дизайн замечают (запахи кода, антипаттерны). Паттерны — не рецепты, а общий словарь: название паттерна сразу объясняет и устройство, и цену. Каждая тема показана на двух языках, **C# и Python**: так видно, где паттерн нужен только в статически типизированном языке, а где его заменяет функция или протокол.

**Пререквизиты:** ООП на уровне классов, интерфейсов и наследования; см. [основы ООП в C#](../csharp/modules/04-oop-basics/overview.ru.md) или [трек Python](../python/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| C# | .NET 11 SDK (C# 15): `dotnet --version`; примеры из документов проверялись во временных проектах `net11.0` |
| Python | 3.12 или новее (примеры проверялись на 3.15); для статической проверки — `mypy` |
| Код модуля | отдельной папки `code/` нет: код приведён в самих документах и целиком проверялся запуском; запускаемые примеры и тесты добавляются командой `/learn software-design <модуль> level 5` |
| Запустить пример | скопируйте фрагмент в проект `dotnet new console` или в файл `.py` |

> Код в документах — учебный и упрощённый (без обработки всех ошибок), чтобы показать идею паттерна.

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · SOLID](modules/01-solid/overview.ru.md) — принципы единственной ответственности, открытости/закрытости, подстановки Лисков, разделения интерфейсов, инверсии зависимостей
- [02 · Базовые принципы проектирования](modules/02-core-principles/overview.ru.md) — DRY, KISS, YAGNI, закон Деметры, Tell, Don't Ask, композиция вместо наследования, связность и связанность, GRASP
- [03 · Порождающие паттерны GoF](modules/03-creational-patterns/overview.ru.md) — Singleton, Factory Method, Abstract Factory, Builder, Prototype
- [04 · Структурные паттерны GoF](modules/04-structural-patterns/overview.ru.md) — Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy
- [05 · Поведенческие паттерны GoF: часть 1](modules/05-behavioral-patterns-1/overview.ru.md) — Strategy, Observer, Command, State, Template Method

### Часть 2. Продвинутые темы

- [06 · Поведенческие паттерны GoF: часть 2](modules/06-behavioral-patterns-2/overview.ru.md) — Iterator, Chain of Responsibility, Mediator, Memento, Visitor, Interpreter
- [07 · Внедрение зависимостей и инверсия управления](modules/07-dependency-injection/overview.ru.md) — конструктор, свойства, контейнер, время жизни, composition root, локатор служб как антипаттерн
- [08 · Запахи кода и рефакторинг](modules/08-code-smells-and-refactoring/overview.ru.md) — признаки плохого дизайна и безопасные приёмы рефакторинга
- [09 · Паттерны доступа к данным и корпоративные паттерны](modules/09-data-access-patterns/overview.ru.md) — Repository, Unit of Work, Data Mapper, Service Layer, DTO, Specification
- [10 · Архитектурные шаблоны](modules/10-architectural-patterns/overview.ru.md) — многослойная, гексагональная, луковая и чистая архитектуры

### Часть 3. Темы для опытных

- [11 · Предметно-ориентированное проектирование](modules/11-domain-driven-design/overview.ru.md) — сущности, объекты-значения, агрегаты, доменные события, ограниченные контексты
- [12 · Антипаттерны и когда паттерн вредит](modules/12-anti-patterns/overview.ru.md) — God Object, Service Locator, Anemic Model, Golden Hammer, чрезмерная инженерия
- [13 · Паттерны и идиомы языков](modules/13-patterns-and-language-idioms/overview.ru.md) — что в C# и Python заменяют функции, замыкания, декораторы, протоколы и итераторы
- [14 · Проектирование для тестируемости](modules/14-designing-for-testability/overview.ru.md) — швы, тестовые двойники, чистые функции, границы и порты
- [15 · REST как архитектурный стиль](modules/15-rest-architecture/overview.ru.md) — ограничения Филдинга, модель Ричардсона, ресурсы, HATEOAS, кэш и условные запросы, долгие операции, версионирование

## Рецепты

- [Undo/redo на Command и Memento](recipes/undo-redo/overview.ru.md) — история действий в редакторе
- [Плагинная архитектура](recipes/plugin-architecture/overview.ru.md) — расширение без правки ядра
- [Конвейер проверок на Chain of Responsibility](recipes/validation-pipeline/overview.ru.md) — цепочка независимых правил

## Проекты

- [Рефакторинг системы заказов](projects/order-processing-refactoring/overview.ru.md) — от «большого комка» к паттернам

## Связанные треки

- [C#](../csharp/overview.ru.md) — язык; [архитектура приложений](../csharp/modules/21-architecture/overview.ru.md) и [внедрение зависимостей](../csharp/modules/13-di-config-logging/overview.ru.md)
- [Python](../python/overview.ru.md) — язык примеров
- [Архитектура и system design](../system-design/overview.ru.md) — то же в масштабе системы: стили архитектуры, надёжность, события
- [Тестирование](../testing/overview.ru.md)
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [WPF](../wpf/overview.ru.md) — MVVM и команды в настольных приложениях
- [Windows Forms](../winforms/overview.ru.md) — события и MVP в настольных приложениях

## Источники

- Gamma, Helm, Johnson, Vlissides. «Design Patterns: Elements of Reusable Object-Oriented Software» (1994) — каталог GoF; краткое описание: [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [SOLID (Wikipedia)](https://en.wikipedia.org/wiki/SOLID)
- [C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [The Python Standard Library](https://docs.python.org/3/library/)
