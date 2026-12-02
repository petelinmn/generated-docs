---
title: "Предметно-ориентированное проектирование: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 11-domain-driven-design
part: 3
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Предметно-ориентированное проектирование: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Как проводить границы агрегатов

Агрегат — граница **транзакционной согласованности**: всё внутри согласовано сразу, между агрегатами — в конечном счёте (eventual consistency). Практические правила:

- **Делайте агрегаты маленькими.** Большой агрегат (клиент со всеми заказами) блокирует много данных и создаёт конфликты параллельных изменений.
- **Ссылайтесь на другие агрегаты по идентификатору**, а не по объекту: `Order` хранит `CustomerId`, а не `Customer`.
- **Одна транзакция — один агрегат.** Если правило охватывает два агрегата, согласуйте их событием.
- **Корень — единственная точка входа**, остальные объекты снаружи не изменяют.
- **Инвариант определяет границу:** в агрегат входит то, что должно быть согласовано немедленно.

## Согласованность: немедленная и в конечном счёте

| | Внутри агрегата | Между агрегатами и контекстами |
|---|---|---|
| Согласованность | немедленная, в одной транзакции | в конечном счёте, через события |
| Механизм | инвариант в корне | доменные события, очереди |
| Цена | блокировки, размер агрегата | задержка, обработка сбоев и дубликатов |

События между контекстами нужно обрабатывать **идемпотентно**: доставка может повториться. Подробнее об очередях и событиях — в [системном проектировании](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md).

## Доменные службы и репозитории

- **Доменная служба** — операция предметной области, которая не принадлежит ни одной сущности или объекту-значению (например, перевод денег между двумя счетами). Она без состояния и оперирует доменными объектами.
- **Репозиторий** — по одному на агрегат: он загружает и сохраняет агрегат целиком ([09](../09-data-access-patterns/basics.ru.md)).
- **Фабрика** — создаёт сложный агрегат с корректными начальными инвариантами.

Служба приложения (прикладной слой) отличается от доменной: она координирует сценарий и транзакцию, но не содержит правил домена.

## Карта контекстов

Контексты связаны, и тип связи — решение, а не случайность:

| Отношение | Суть |
|---|---|
| Общее ядро (shared kernel) | два контекста делят небольшую общую модель и совместно ею владеют |
| Заказчик–поставщик (customer–supplier) | поставщик учитывает потребности нижележащего контекста |
| Конформист (conformist) | нижележащий подчиняется модели вышележащего без влияния |
| Слой-переводчик (anti-corruption layer) | свой слой защищает модель от чужой |
| Открытый протокол и язык публикации | общий формат обмена (события, API) |

## Поддомены

| Тип | Что это | Как относиться |
|---|---|---|
| Основной (core) | то, что отличает бизнес от конкурентов | лучшие люди, полная модель DDD |
| Вспомогательный (supporting) | нужен, но не отличает | проще, можно CRUD |
| Универсальный (generic) | решённые задачи (платежи, почта) | купить или взять готовое |

DDD вкладывают в основной поддомен. Остальные не стоит усложнять моделью.

## Равенство и хеш

Правила равенства — частая ловушка. Объект-значение должен сравниваться по значениям и быть неизменяемым; сущность — по идентичности:
```csharp
public class Money(decimal amount) { public decimal Amount { get; set; } = amount; }   // a value object made mutable by mistake
public record SafeMoney(decimal Amount);

public static class Demo
{
    public static void Run()
    {
        // 1) a class does not compare by value unless you write Equals yourself
        Console.WriteLine($"class:  {new Money(5).Equals(new Money(5))}");
        Console.WriteLine($"record: {new SafeMoney(5).Equals(new SafeMoney(5))}");

        // 2) mutating a key inside a hash-based collection "loses" it
        var key = new List<int> { 1, 2 };
        var dict = new Dictionary<List<int>, string>(new ListComparer()) { [key] = "found" };
        key.Add(3);                                                                    // the key changed after insertion
        Console.WriteLine($"after mutating the key: {dict.ContainsKey(key)}");
    }
}

public class ListComparer : IEqualityComparer<List<int>>
{
    public bool Equals(List<int>? a, List<int>? b) => a!.SequenceEqual(b!);
    public int GetHashCode(List<int> l) => l.Aggregate(17, (h, x) => h * 31 + x);
}
```

```python
from dataclasses import dataclass


@dataclass                                       # eq=True (the default), but not frozen
class Money:
    amount: float
    currency: str


@dataclass(frozen=True)
class SafeMoney:
    amount: float
    currency: str


print(Money(5, "EUR") == Money(5, "EUR"))        # equality by value works...
try:
    {Money(5, "EUR")}                            # ...but a mutable dataclass with eq is unhashable
except TypeError as e:
    print(f"set of Money: {e}")
print(f"set of SafeMoney: {len({SafeMoney(5, 'EUR'), SafeMoney(5, 'EUR')})} element")
```

```text
class:  False
record: True
after mutating the key: False
```

Вывод Python:

```text
True
set of Money: cannot use 'Money' as a set element (unhashable type: 'Money')
set of SafeMoney: 1 element
```

Обычный класс в C# сравнивается по ссылке (`False`), `record` — по значению (`True`). Если изменить ключ **после** добавления в хеш-коллекцию, его хеш меняется, и ключ «теряется» (`False`). В Python `dataclass` с `eq=True`, но без `frozen=True` становится нехешируемым: его нельзя положить в `set` или использовать ключом. Объект-значение должен быть неизменяемым — это снимает обе проблемы.

## Как выбрать

| Ситуация | Что взять |
|---|---|
| Сложные правила и много терминов | полный DDD в основном поддомене |
| Простой CRUD | без DDD |
| Понятие значит разное в частях системы | ограниченные контексты |
| Правило охватывает два агрегата | событие и согласованность в конечном счёте |
| Нужно защитить модель от чужой | слой-переводчик |

## Лучшие практики

- Начинайте с языка: словарь терминов важнее диаграмм.
- Держите агрегаты малыми, ссылайтесь по идентификатору.
- Объекты-значения неизменяемы.
- События называйте в прошедшем времени и обрабатывайте идемпотентно.
- Применяйте DDD только в основном поддомене.

## Частые ошибки

- ❌ Агрегат «клиент со всем» → ✅ маленькие агрегаты.
- ❌ Ссылки на объекты других агрегатов → ✅ идентификаторы.
- ❌ Анемичная модель: данные в сущностях, логика в службах → ✅ правила в агрегатах ([12](../12-anti-patterns/overview.ru.md)).
- ❌ Событие как команда («отправить письмо») → ✅ событие — факт («заказ оформлен»).

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [09 · Паттерны доступа к данным](../09-data-access-patterns/advanced.ru.md), [10 · Архитектурные шаблоны](../10-architectural-patterns/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- В проектировании систем: [Event sourcing и CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md)

## Источники

- [Bounded Context (Fowler)](https://martinfowler.com/bliki/BoundedContext.html)
- [DDD Aggregate (Fowler)](https://martinfowler.com/bliki/DDD_Aggregate.html)
- [Records — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
