---
title: "Квиз: ORM и DbContext"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext]
status: draft
updated: 2026-12-15
---

# Квиз: ORM и DbContext

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `Add` без `SaveChanges`?

```csharp
context.Customers.Add(new Customer { Name = "Ada" });
```

- A) отправляет `INSERT` в базу немедленно
- B) помечает объект как новый в памяти контекста, база не меняется
- C) ничего не делает, пока объект не получит `Id`
- D) выбрасывает исключение

<details><summary>Ответ</summary>

**B.** `Add` меняет только состояние отслеживания. `INSERT` уйдёт при `SaveChanges()`. A неверно: EF Core накапливает изменения и отправляет пакетом. C неверно: ключ база сгенерирует сама. D неверно: исключение возможно только при `SaveChanges`.
→ [Базовая теория](basics.ru.md#создание-базы-и-запись-данных)

</details>

## 2. 🟢 Откуда берётся имя таблицы?

```csharp
public class Ctx(DbContextOptions<Ctx> o) : DbContext(o)
{
    public DbSet<Item> Clients => Set<Item>();
}
```

- A) `Item`
- B) `Items`
- C) `Clients`
- D) `Ctx`

<details><summary>Ответ</summary>

**C.** Для типа с `DbSet` соглашение берёт имя таблицы из свойства. Без `DbSet` было бы имя класса (`Item`). Проверено запуском: ошибка в нём звучит как `no such table: Clients`.
→ [Базовая теория](basics.ru.md#ошибки-новичка)

</details>

## 3. 🟢 Что делает `ToQueryString()`?

- A) выполняет запрос и возвращает число строк
- B) возвращает SQL запроса, не выполняя его
- C) сохраняет запрос в кэше
- D) включает логирование

<details><summary>Ответ</summary>

**B.** Метод вызывается на `IQueryable`, возвращает текст SQL (и параметры) без обращения к базе. Для журнала выполненных команд нужен `LogTo`.
→ [Базовая теория](basics.ru.md#какой-sql-уходит-в-базу)

</details>

## 4. 🟢 Выберите верные утверждения о `DbContext`

- [ ] A) его создают на единицу работы и освобождают
- [ ] B) он потокобезопасен
- [ ] C) он отслеживает загруженные сущности
- [ ] D) `SaveChanges` записывает изменения одной транзакцией

<details><summary>Ответ</summary>

**A, C, D.** B неверно: контекст не потокобезопасен, параллельные вызовы на одном экземпляре дают `InvalidOperationException`.
→ [Базовая теория](basics.ru.md#контекст-живёт-недолго)

</details>

## 5. 🟡 Какое время жизни у контекста в `AddDbContext`?

- A) singleton
- B) transient
- C) scoped
- D) задаётся только в `OnConfiguring`

<details><summary>Ответ</summary>

**C.** Один экземпляр на область (на HTTP-запрос). Для singleton-служб используют `AddDbContextFactory`.
→ [Продвинутая теория](advanced.ru.md#время-жизни-контекста)

</details>

## 6. 🟡 Что выведет код?

```csharp
services.AddDbContextPool<ShopContext>(o => o.UseSqlite(connection));
// ...
ShopContext first;
using (IServiceScope scope = provider.CreateScope())
{
    first = scope.ServiceProvider.GetRequiredService<ShopContext>();
    first.Database.EnsureCreated();
    first.Customers.Add(new Customer { Name = "Ada" });
    first.SaveChanges();
    _ = first.Customers.ToList();
}

using IServiceScope next = provider.CreateScope();
var second = next.ServiceProvider.GetRequiredService<ShopContext>();
Console.WriteLine((ReferenceEquals(first, second), second.ChangeTracker.Entries().Count()));
```

<details><summary>Ответ</summary>

```text
(True, 0)
```

Пул вернул тот же объект, но сбросил состояние: трекер пуст.
→ [Продвинутая теория](advanced.ru.md#пулинг-контекстов)

</details>

## 7. 🟡 Когда нужна `IDbContextFactory<T>`?

- A) в обычном контроллере ASP.NET Core
- B) в singleton-службе или фоновой задаче
- C) для миграций
- D) только в тестах

<details><summary>Ответ</summary>

**B.** Там нельзя получить scoped-контекст. Фабрика создаёт новый контекст на каждую единицу работы. A неверно: в контроллере хватает обычного `AddDbContext`.
→ [Продвинутая теория](advanced.ru.md#фабрика-контекстов)

</details>

## 8. 🟡 Выберите верные утверждения о пулинге

- [ ] A) размер пула по умолчанию — 1024
- [ ] B) трекер сбрасывается при возврате в пул
- [ ] C) поля вашего класса контекста тоже сбрасываются
- [ ] D) в конструктор можно внедрять scoped-службы

<details><summary>Ответ</summary>

**A, B.** C неверно: сбрасывается состояние EF Core, а ваши поля остаются. D неверно: пул живёт как singleton.
→ [Продвинутая теория](advanced.ru.md#пулинг-контекстов)

</details>

## 9. 🔴 Найдите ошибку

```csharp
var options = new DbContextOptionsBuilder<Ctx>().UseSqlite("DataSource=:memory:").Options;
using var context = new Ctx(options);
context.Database.EnsureCreated();
context.Clients.Add(new Item { Name = "a" });
context.SaveChanges();
```

<details><summary>Ответ</summary>

`DbUpdateException` с внутренней ошибкой `SQLite Error 1: 'no such table: Clients'`. `EnsureCreated` открыл соединение, создал таблицу и закрыл его; в `:memory:` вместе с соединением исчезла база. Исправление: открыть один `SqliteConnection` и передать его в `UseSqlite(connection)`.
→ [Экспертная теория](expert.ru.md#подвох-1-база-memory-в-строке-подключения-исчезает)

</details>

## 10. 🔴 Открытый вопрос

Почему `OnModelCreating` вызывается один раз, даже если создано много контекстов, и чем это опасно?

<details><summary>Ключевые пункты ответа</summary>

- Модель (`IModel`) кэшируется на тип контекста и конфигурацию параметров: построение дорогое.
- Три экземпляра подряд вызвали `OnModelCreating` один раз (проверено запуском).
- Опасно класть в метод код, зависящий от состояния экземпляра: он выполнится один раз, и другие экземпляры получат ту же модель.
- Если модель должна зависеть от значения (схема арендатора), нужен свой `IModelCacheKeyFactory`.

→ [Экспертная теория](expert.ru.md#под-капотом)

</details>
