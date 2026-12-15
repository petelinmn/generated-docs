---
title: "Внутреннее устройство: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Внутреннее устройство: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex04_ChangeDetection.cs](code/Examples/Ex04_ChangeDetection.cs).

## Устройство изнутри

**Конвейер запроса.** Дерево LINQ проходит стадии: предобработка, трансляция в реляционное дерево, построение SQL, формирование материализатора. Результат кэшируется (см. [производительность](../13-performance/advanced.ru.md)); при выполнении команды EF Core читает строки и создаёт объекты.

> ⚠️ Проверить: названия стадий и классов конвейера (`QueryTranslationPreprocessor`, `QueryableMethodTranslatingExpressionVisitor`, `ShapedQueryCompilingExpressionVisitor`, `QueryTranslationPostprocessor`) приведены по документации и исходникам, не проверялись запуском. Снаружи подтверждено только, что команда уходит при перечислении и событие чтения срабатывает один раз.

**Снимки и обнаружение изменений.** При загрузке сущности трекер сохраняет снимок её значений. `DetectChanges` сравнивает текущие значения со снимком и выставляет состояния. Вызывается автоматически из `SaveChanges`, `Entry`, `Local`, `Add` и др. Проверено с выключенным `AutoDetectChangesEnabled`:

```csharp
c.ChangeTracker.AutoDetectChangesEnabled = false;
Product robot = c.Products.Single(p => p.Name == "Robot");
robot.Price = 99m;
c.Entry(robot).State;               // Unchanged — nobody compared yet
c.ChangeTracker.DetectChanges();
c.Entry(robot).State;               // Modified
```

Результат `(Unchanged, Modified)`. На больших графах `DetectChanges` дорог — это известный источник замедления массовых вставок; решение — выключить автообнаружение и вызвать вручную или использовать уведомляющие сущности.

**Исходные и текущие значения.** Оригинал берётся из снимка, текущее — с объекта: после `robot.Price = 99m` `OriginalValues` даёт `25`, `CurrentValues` — `99`.

**Разрешение идентичности.** Запрос по ключу, давший уже отслеживаемую строку, возвращает тот же экземпляр (проверено: `ReferenceEquals` — `True`).

**Перехватчики.** Интерцептор команд видит стадии выполнения: для обычного запроса событие `ReaderExecuting` и затем `ReaderExecuted` (проверено: `["ReaderExecuting", "ReaderExecuted"]`).

## Справочник

| Что | Где смотреть |
|---|---|
| Метаданные модели | `context.Model`, `FindEntityType`, `GetProperties` |
| Состояние трекера | `ChangeTracker.DebugView.ShortView` / `LongView` |
| SQL запроса | `ToQueryString()`, лог команд |
| Исходные значения | `Entry(e).OriginalValues` |
| Обнаружение изменений | `DetectChanges()`, `AutoDetectChangesEnabled` |
| События выполнения | `DbCommandInterceptor`, `LogTo` |
| Внутренние сервисы | `IInfrastructure<IServiceProvider>` |

## Отложенное выполнение

Построение запроса не отправляет команды: для запроса `Where(...).OrderBy(...)` счётчик команд после построения — `0`, после `ToList()` — `1` (проверено: `(0, 1)`). Подвох: запрос, сохранённый в переменной и перечисленный дважды, дважды обращается к базе.

## Подвохи

### Подвох 1. `Func` вместо `Expression`

Фильтр-делегат загружает всю таблицу: `(6, 4)` — шесть сущностей загружено, четыре вернулось. Тип параметра метода должен быть `Expression<Func<...>>`, если метод работает с `IQueryable`.

### Подвох 2. Состояние не обновляется без `DetectChanges`

При выключенном автообнаружении правка не видна трекеру: `Unchanged` до явного вызова. Даже `SaveChanges` вызывает `DetectChanges`, но только если вы не отключили его в своём коде и не забыли вернуть.

### Подвох 3. Модель общая

В `OnModelCreating` нельзя ссылаться на поля экземпляра: модель строится один раз для типа. Попытка получить её с разными значениями кэш не различит.

### Подвох 4. Вызов метода внутри `Where`

Метод вашего кода не транслируется (`could not be translated`, проверено). Ошибка видна только при выполнении запроса — покрывайте такие запросы тестами на реляционной базе (см. [тестирование](../14-testing/expert.ru.md)).

### Подвох 5. Двойное перечисление

Каждое перечисление `IQueryable` — новый запрос к базе. Материализуйте один раз (`ToList()`), если результат нужен несколько раз.

## Чек-лист code review

- [ ] Параметры методов фильтрации — `Expression<Func<...>>`, а не `Func<...>`, если метод работает с `IQueryable`.
- [ ] В запросах нет вызовов собственных методов, не переводимых в SQL.
- [ ] Запрос не перечисляется несколько раз; результат материализован один раз.
- [ ] Динамические предикаты строятся с проверкой имени свойства по белому списку.
- [ ] В `OnModelCreating` нет данных экземпляра; арендатор и подобное — через фильтры или параметры.
- [ ] `AutoDetectChangesEnabled` выключен только осознанно, с явным `DetectChanges`.
- [ ] Нет обращений к `Microsoft.EntityFrameworkCore.Internal` и подмены сервисов без веской причины.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `Expression` в `IQueryable` | запрос идёт в SQL | ограничен трансляцией |
| Переход в память (`AsEnumerable`) | любой C#-код | вся выборка в памяти |
| Динамические деревья | гибкие фильтры | сложнее читать и тестировать |
| Выключить автообнаружение | быстрее на больших графах | риск не заметить изменения |
| Подмена сервисов | глубокая настройка | привязка к внутренностям версии |

## Вопросы с собеседований

**1. Чем `Func<T,bool>` отличается от `Expression<Func<T,bool>>`?**

<details><summary>Ответ</summary>

`Func` — скомпилированный код; `Expression` — дерево, которое можно прочитать. EF Core переводит дерево в SQL, поэтому `IQueryable` принимает `Expression`.

</details>

**2. (Подвох) Что произойдёт, если передать `Func` в `Where` на `IQueryable`?**

<details><summary>Ответ</summary>

Сработает `Enumerable.Where`: вся таблица загрузится и отфильтруется в памяти (проверено: 6 загружено, 4 вернулось), ошибки не будет.

</details>

**3. Когда EF Core отправляет запрос в базу?**

<details><summary>Ответ</summary>

При перечислении (`ToList`, `foreach`, `Count`, `First`). Построение `IQueryable` команд не отправляет: `(0, 1)`.

</details>

**4. Почему запрос с вызовом вашего метода падает?**

<details><summary>Ответ</summary>

Метод нельзя перевести в SQL; `InvalidOperationException: ... could not be translated`. Исправление — трансляемое выражение или `AsEnumerable()` после фильтрации на сервере.

</details>

**5. Как EF Core узнаёт, что сущность изменилась?**

<details><summary>Ответ</summary>

Сравнивает текущие значения со снимком при `DetectChanges` (вызывается из `SaveChanges`, `Entry` и др.).

</details>

**6. (Подвох) Почему состояние `Unchanged` после правки свойства?**

<details><summary>Ответ</summary>

Автообнаружение выключено и `DetectChanges` ещё не вызывался: `(Unchanged, Modified)` после явного вызова.

</details>

**7. Сколько раз строится модель?**

<details><summary>Ответ</summary>

Один раз на тип контекста (с учётом конфигурации), результат общий для всех экземпляров: `ReferenceEquals` даёт `True`.

</details>

**8. Можно ли использовать поле экземпляра контекста в `OnModelCreating`?**

<details><summary>Ответ</summary>

Нельзя полагаться: модель кэшируется и общая. Для данных экземпляра используйте параметры фильтров запросов.

</details>

**9. Что такое разрешение идентичности?**

<details><summary>Ответ</summary>

Одна строка по ключу — один экземпляр на контекст: повторный запрос возвращает уже отслеживаемый объект.

</details>

**10. Как посмотреть SQL, не выполняя запрос?**

<details><summary>Ответ</summary>

`ToQueryString()`; для выполненных запросов — лог команд или перехватчик.

</details>

**11. Где находятся внутренние сервисы EF Core?**

<details><summary>Ответ</summary>

В собственном сервис-провайдере, до которого можно добраться через `IInfrastructure<IServiceProvider>`; он кэшируется по конфигурации.

</details>

## Шпаргалка

```text
Expression<Func<..>>   данные: переводится в SQL
Func<..>               код: выполняется в памяти (вся таблица)
IQueryable             накапливает дерево; SQL — при перечислении
context.Model          метаданные: таблицы, ключи, связи
DetectChanges          сравнение со снимком
ChangeTracker.DebugView состояние трекера
Model общая            один объект на тип контекста
```

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md), [Отслеживание изменений](../08-change-tracking/expert.ru.md), [Производительность](../13-performance/expert.ru.md).
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
