---
title: "Паттерны доступа к данным и корпоративные паттерны"
lang: ru
track: software-design
kind: module
doc: overview
slug: 09-data-access-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-07
---

# Паттерны доступа к данным и корпоративные паттерны

🌐 **Русский** · [English](overview.en.md)

> Как отделить бизнес-логику от хранилища: Repository, Unit of Work, Data Mapper, Service Layer, DTO и Specification — и какие ловушки (N+1, ленивые запросы) подстерегают при работе с данными.

## Коротко

Эти паттерны из каталога Мартина Фаулера («Patterns of Enterprise Application Architecture») решают одну задачу: **чтобы доменная логика не знала, как устроено хранилище**. **Repository** выглядит как коллекция объектов, **Unit of Work** собирает изменения и применяет их атомарно, **Data Mapper** переводит между объектами и строками, **Service Layer** задаёт границу прикладных сценариев, **DTO** передаёт данные через границу без лишних полей, **Specification** превращает условия отбора в объекты. Современные ORM уже реализуют часть из них (в EF Core `DbContext` объединяет Unit of Work и Repository), поэтому важно понимать, что именно вы добавляете поверх.

## Ключевые идеи

- **Repository — коллекция в терминах предметной области**, а не обёртка над SQL.
- **Unit of Work гарантирует «всё или ничего»** для группы изменений.
- **Data Mapper держит домен чистым**, Active Record — проще, но смешивает логику и хранение.
- **Service Layer — одна транзакция на сценарий**: контроллеры тонкие, домен не знает о транзакциях.
- **DTO защищает границы**: наружу уходит только обещанное (пароль сущности не утекает в API).
- **Specification делает условия именованными и комбинируемыми.**
- **Ловушки данных**: N+1 запросов и ленивые запросы, выполняемые после закрытия соединения.

## Минимальный пример

Бизнес-код зависит от интерфейса хранилища, а не от базы: в тесте его заменяет реализация в памяти:

```python
from dataclasses import dataclass
from typing import Protocol


@dataclass(frozen=True)
class Product:
    id: int
    name: str
    price: float


class ProductRepository(Protocol):               # the domain sees a collection, not a database
    def get(self, id: int) -> Product | None: ...
    def all(self) -> list[Product]: ...
    def add(self, product: Product) -> None: ...


class InMemoryProductRepository:                 # a real one would talk to SQL; a test uses this one
    def __init__(self) -> None:
        self._items: dict[int, Product] = {}

    def get(self, id: int) -> Product | None:
        return self._items.get(id)

    def all(self) -> list[Product]:
        return sorted(self._items.values(), key=lambda p: p.id)

    def add(self, product: Product) -> None:
        self._items[product.id] = product


class Catalog:
    def __init__(self, products: ProductRepository) -> None:   # business code depends on the protocol only
        self._products = products

    def price_of(self, id: int) -> float:
        product = self._products.get(id)
        if product is None:
            raise KeyError(f"no product {id}")
        return product.price


repo = InMemoryProductRepository()
repo.add(Product(1, "pen", 1.5))
repo.add(Product(2, "book", 12))
catalog = Catalog(repo)
print(f"price of 2: {catalog.price_of(2)}")
try:
    catalog.price_of(9)
except KeyError as e:
    print(e.args[0])
```

```text
price of 2: 12
no product 9
```

Все примеры запускались на C# (.NET 11) и Python 3.15; хранилище везде — в памяти, без базы данных. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Паттерн |
|---|---|
| Скрыть способ хранения за интерфейсом коллекции | Repository |
| Сохранить группу изменений атомарно | Unit of Work |
| Держать домен независимым от схемы таблиц | Data Mapper |
| Организовать прикладные сценарии и транзакции | Service Layer |
| Передать данные через границу, не раскрывая сущность | DTO |
| Повторно использовать и комбинировать условия отбора | Specification |

- ❌ Не оборачивайте ORM «репозиторием» ради одного вызова: он уже репозиторий.
- ❌ Не возвращайте сущности наружу API: используйте DTO.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | шесть паттернов с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | Repository и ORM, Data Mapper против Active Record, N+1, ленивые запросы, как выбрать |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 09-data-access-patterns level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 09-data-access-patterns level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md)
- Раньше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- В C#: [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md), [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- В базах данных: [PostgreSQL](../../../postgresql/overview.ru.md)
- [Базы данных в Go](../../../golang/modules/13-databases/overview.ru.md)
- В EF Core: [Паттерны и архитектура](../../../entity-framework-core/modules/17-patterns-and-architecture/overview.ru.md) — репозиторий, агрегаты и CQRS поверх EF Core
