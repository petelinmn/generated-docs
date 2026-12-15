---
title: "Паттерны и архитектура: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Паттерны и архитектура: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex03_CodeReview.cs](code/Examples/Ex03_CodeReview.cs).

## Устройство изнутри

**Как EF Core находит поле за свойством.** Если сеттера нет или он закрыт, а имя поля подходит под соглашение, EF Core читает и пишет поле напрямую. Проверено на пяти вариантах имени для свойства `Foo`: подходят `foo`, `_foo`, `_Foo`, `m_foo`, `m_Foo`; поле `Foo2` не находится. Если подходят сразу `_foo` и `m_foo`, модель не строится: `Property 'G.Foo' matches both '_foo' and 'm_foo' by convention. Explicitly specify the backing field ... with 'HasField'`. Явное `HasField` снимает неоднозначность.

**Режим доступа.** `UsePropertyAccessMode(PropertyAccessMode.Field)` заставляет EF Core обходить свойство и работать с полем: логика в сеттере не выполняется при загрузке из базы.

**Граница агрегата и граница транзакции.** Транзакция принадлежит `SaveChanges`, а не агрегату: один вызов с двумя корзинами даёт одну фиксацию (проверено). Правило DDD «одна транзакция — один агрегат» — договорённость, EF Core её не навязывает. Связь между агрегатами лучше держать по идентификатору, а не по ссылке на объект.

**Что происходит с событиями при сбое.** Перехватчик работает в `SavedChanges`: к этому моменту транзакция уже зафиксирована. Если обработчик события упадёт, данные останутся записанными. Для гарантированной доставки наружу событие записывают в таблицу в той же транзакции (шаблон outbox) и отправляют отдельным процессом.

## Справочник

| Паттерн | Что даёт | Цена |
|---|---|---|
| Прямой `DbContext` в сервисе | меньше кода, доступны все возможности EF Core | сервис знает про EF Core |
| Репозиторий на агрегат | язык предметной области, один `Include` на запрос, подмена в тестах | дополнительный слой |
| Универсальный `IRepository<T>` | единообразие | дублирует `DbSet`, прячет проекции и `ExecuteUpdate` |
| Спецификация | переиспользуемые условия | сложнее читать трассировку |
| Проекция `AsNoTracking` | быстрое чтение без трекера | не агрегат: изменить через неё нельзя |
| Dapper | полный контроль над SQL | ручное сопоставление типов |
| Доменные события через перехватчик | агрегат не зависит от инфраструктуры | события теряются без outbox при сбое обработчика |

## Подвохи

### Подвох 1. Универсальный репозиторий возвращает `List`

`GetAll().Where(...)` загружает всю таблицу и отслеживает каждую строку. Проверено: фильтр «корзины Ada» в памяти — `3` отслеживаемые сущности, фильтр в базе — `1`.

### Подвох 2. `IReadOnlyList` можно привести обратно

Свойство `Lines => _lines` с типом `IReadOnlyList<CartLine>` фактически отдаёт `List`: проверка `Lines is List<CartLine>` даёт `True`, и вызывающий может привести тип и изменить список. `_lines.AsReadOnly()` возвращает обёртку (`is List` — `False`).

### Подвох 3. Неверный тип в Dapper

Конструктор записи с `int` вместо `long` падает при материализации (SQLite отдаёт `Int64`). Проверяйте типы столбцов или выбирайте через `CAST`.

### Подвох 4. Ручной SQL вне транзакции EF Core

Команда Dapper на том же соединении, но без `transaction:`, не участвует в транзакции EF Core. С общей транзакцией откат убирает обе записи (`(2, 1)`).

### Подвох 5. Спецификации и `Expression.Invoke`

Склейка условий через `Invoke` не гарантирует перевод в SQL. Надёжный путь — подменить параметр второго выражения (`ExpressionVisitor`).

### Подвох 6. События до фиксации

Отправка события до `SaveChanges` сообщает о том, чего могло не случиться: получатель увидит оформление корзины, которое откатилось.

## Примеры code review

Три разбора: плохой код, замечания ревьюера и исправленный вариант. Все числа получены запуском ([Ex03_CodeReview.cs](code/Examples/Ex03_CodeReview.cs)).

### Разбор 1. Универсальный репозиторий

Плохо:

```csharp
public sealed class GenericRepository<T>(DbContext context) where T : class
{
    public List<T> GetAll() => context.Set<T>().ToList();
    public void Save() => context.SaveChanges();
}
// caller: repo.GetAll().Where(c => c.Customer == "Ada")
```

Замечания ревьюера:

- `GetAll` читает всю таблицу и кладёт каждую строку в трекер, фильтрация идёт в памяти;
- слой повторяет `DbSet` и не позволяет `Include`, проекцию или `AsNoTracking`;
- `Save` в репозитории ломает единицу работы: сохранять должен тот, кто владеет операцией.

Исправлено:

```csharp
public IReadOnlyList<Cart> OpenCartsOf(string customer)
    => context.Carts.Include(c => c.Lines).Where(c => c.Customer == customer && c.Status == CartStatus.Open).ToList();
```

Результат: отслеживаемых корзин `3` → `1`.

### Разбор 2. Анемичная модель

Плохо:

```csharp
public class AnemicCart { public string Status { get; set; } = "Open"; public List<AnemicLine> Lines { get; set; } = []; }
// caller: cart.Lines.Add(new AnemicLine { Quantity = -5 }); cart.Status = "CheckedOut";
```

Замечания: правила («количество положительное», «пустую корзину не оформить», «оформленную не менять») не закреплены нигде, каждый вызывающий обязан помнить их сам; статус — строка; список открыт для записи.

Исправлено: закрытые сеттеры, закрытое поле, методы `AddItem` и `CheckOut` (см. [Domain.cs](code/Examples/Domain.cs)). Результат: анемичный вариант принимает `Quantity = -5` и статус `CheckedOut` (`True`), агрегат отклоняет отрицательное количество (`True`).

### Разбор 3. Экран-список через агрегаты

Плохо:

```csharp
var rows = context.Carts.Include(c => c.Lines).ToList()
    .Select(c => (c.Id, c.Customer, c.Lines.Count)).ToList();
```

Замечания: экрану нужны три значения, а загружены все столбцы корзин и строк (`8` столбцов вместо `3`), и все объекты оказались в трекере (`9` сущностей на трёх корзинах); при росте данных стоимость растёт линейно по строкам.

Исправлено: `Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count))` с `AsNoTracking`. Результат: столбцов `3`, сущностей в трекере `0`.

## Чек-лист code review

- [ ] Репозиторий строится на корень агрегата и возвращает типы предметной области, а не `IQueryable`.
- [ ] Нет универсального `IRepository<T>` поверх `DbSet<T>` без причины.
- [ ] Инварианты агрегата защищены: закрытые сеттеры, закрытая коллекция (`AsReadOnly`), изменения через методы.
- [ ] Транзакцией владеет вызывающий (`SaveChanges` в одном месте), а не каждый репозиторий.
- [ ] Для списков и отчётов — проекция с `AsNoTracking` или Dapper, а не загрузка агрегатов.
- [ ] События отправляются после фиксации; для критичных — outbox.
- [ ] Ручной SQL (Dapper) использует транзакцию EF Core, когда пишет вместе с ним.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Репозиторий на агрегат | чистая предметная область | слой, который надо поддерживать |
| Прямой `DbContext` | просто и мощно | зависимость сервисов от EF Core |
| Полный CQRS с отдельными моделями | независимая оптимизация | две модели и синхронизация |
| CQRS по-простому (проекции) | мало кода | одна база и одна схема |
| Доменные события в процессе | просто | потеря при сбое обработчика |
| Outbox | надёжная доставка | дополнительная таблица и процесс |

## Вопросы с собеседований

**1. Нужен ли репозиторий поверх EF Core?**

<details><summary>Ответ</summary>

`DbContext` — Unit of Work, `DbSet` — репозиторий. Универсальный `IRepository<T>` почти ничего не добавляет; оправдан репозиторий на агрегат с методами предметной области и скрытым `Include`.

</details>

**2. (Подвох) Почему `GetAll().Where(...)` в репозитории плох?**

<details><summary>Ответ</summary>

Метод возвращает `List`: вся таблица загружается и отслеживается, фильтр идёт в памяти (`3` против `1` сущности).

</details>

**3. Сколько транзакций у `SaveChanges` с двумя агрегатами?**

<details><summary>Ответ</summary>

Одна: `SaveChanges` фиксирует все изменения одной транзакцией (проверено: одна фиксация).

</details>

**4. Что такое агрегат и корень агрегата?**

<details><summary>Ответ</summary>

Группа объектов, меняющаяся как единое целое; корень — единственная точка входа, хранит инварианты. В `DbSet` выносят только корень.

</details>

**5. Как отобразить закрытую коллекцию?**

<details><summary>Ответ</summary>

`Navigation(c => c.Lines).HasField("_lines")` и `UsePropertyAccessMode(Field)`; публичное свойство отдаёт `AsReadOnly()`.

</details>

**6. (Подвох) `IReadOnlyList` защищает коллекцию от изменения?**

<details><summary>Ответ</summary>

Нет, если за ним `List`: его можно привести обратно. `AsReadOnly()` возвращает обёртку.

</details>

**7. Какие имена полей EF Core находит по соглашению?**

<details><summary>Ответ</summary>

Для свойства `Foo`: `foo`, `_foo`, `_Foo`, `m_foo`, `m_Foo`. При двух подходящих сразу — исключение, нужен `HasField`.

</details>

**8. Что такое спецификация и зачем?**

<details><summary>Ответ</summary>

Именованное условие запроса как объект: переиспользуется, комбинируется (`And`) и тестируется отдельно. Хранится как `Expression`, чтобы переводиться в SQL.

</details>

**9. Когда отправлять доменные события?**

<details><summary>Ответ</summary>

После успешной фиксации (`SavedChanges`): до неё получатель узнал бы о том, что может откатиться (`0` событий до `SaveChanges`, `1` после). Для гарантированной доставки — outbox.

</details>

**10. Как организовать чтение для экрана-списка?**

<details><summary>Ответ</summary>

Проекция `Select` с `AsNoTracking` в DTO или Dapper: меньше столбцов (`3` вместо `8`), `0` сущностей в трекере.

</details>

**11. (Подвох) Dapper-запись откатится вместе с записью EF Core?**

<details><summary>Ответ</summary>

Только если передать транзакцию EF Core (`tx.GetDbTransaction()`): тогда откат убирает обе (`(2, 1)`).

</details>

**12. Чем CQRS по-простому отличается от полного?**

<details><summary>Ответ</summary>

Одна база и схема, но разные пути: запись через агрегат, чтение проекциями. Полный CQRS заводит отдельные модели и хранилища для чтения.

</details>

## Шпаргалка

```text
DbContext = Unit of Work, DbSet = Repository
Репозиторий на корень агрегата, не на таблицу
HasField("_lines") + AsReadOnly()   закрытая коллекция
SavedChanges                         доменные события после фиксации
AsNoTracking + Select                чтение для экрана
Dapper + GetDbTransaction()          ручной SQL в транзакции EF Core
```

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md), [Перехватчики и аудит](../16-interceptors-and-auditing/expert.ru.md), [Транзакции](../10-transactions/expert.ru.md).
- [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md), [Предметно-ориентированное проектирование](../../../software-design/modules/11-domain-driven-design/overview.ru.md).

## Источники

- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Domain events: design and implementation](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
