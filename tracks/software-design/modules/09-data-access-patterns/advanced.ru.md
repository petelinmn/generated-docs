---
title: "Паттерны доступа к данным: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Паттерны доступа к данным: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Repository и ORM

Современные ORM (Entity Framework Core, SQLAlchemy) уже содержат Unit of Work и часть Repository: в EF Core `DbContext` отслеживает изменения и сохраняет их `SaveChanges`, а `DbSet<T>` ведёт себя как коллекция; в SQLAlchemy похожую роль играет `Session`. Поэтому вопрос не «нужен ли репозиторий», а «что он добавляет».

| Репозиторий поверх ORM даёт | Цена |
|---|---|
| тестирование без базы (заглушка) | ещё один слой, который нужно поддерживать |
| скрытие технологии доступа к данным | утечки абстракции (`IQueryable`) |
| единое место для сложных запросов | может превратиться в свалку методов |

Практическое правило: для простого CRUD репозиторий поверх ORM часто избыточен; для сложных агрегатов и при потребности в тестах без базы — оправдан. Подробнее — в [модуле о предметно-ориентированном проектировании](../../overview.ru.md) (запланирован).

## Data Mapper против Active Record

| | Data Mapper | Active Record |
|---|---|---|
| Где логика хранения | в отдельном маппере | в самом объекте (`save()`) |
| Домен знает о БД | нет | да |
| Сложность | выше | ниже |
| Подходит | сложный домен | простой CRUD |

Active Record — разумный выбор, пока объекты почти повторяют таблицы. Когда в доменной модели появляются сложные правила и структуры, не совпадающие с таблицами, преимущество у Data Mapper.

## Проблема N+1

Загрузили список из N книг, а затем для каждой книги отдельным запросом загрузили автора: 1 + N запросов вместо двух. На больших N это становится главным тормозом:
```csharp
public record Author(int Id, string Name);
public record Book(int Id, string Title, int AuthorId);

public class FakeDb                                          // counts how many "queries" are sent
{
    public int Queries { get; private set; }
    private readonly List<Book> _books = [new(1, "A", 1), new(2, "B", 2), new(3, "C", 1)];
    private readonly Dictionary<int, Author> _authors = new() { [1] = new(1, "Ann"), [2] = new(2, "Bob") };

    public List<Book> Books() { Queries++; return _books; }
    public Author AuthorById(int id) { Queries++; return _authors[id]; }
    public Dictionary<int, Author> AuthorsByIds(IEnumerable<int> ids) { Queries++; return ids.ToDictionary(i => i, i => _authors[i]); }
}

public static class Demo
{
    public static void Run()
    {
        var naive = new FakeDb();
        foreach (var b in naive.Books()) _ = naive.AuthorById(b.AuthorId).Name;      // 1 query + one per book
        Console.WriteLine($"naive:  {naive.Queries} queries");

        var batched = new FakeDb();
        var books = batched.Books();
        var authors = batched.AuthorsByIds(books.Select(b => b.AuthorId).Distinct());   // 1 + 1
        foreach (var b in books) _ = authors[b.AuthorId].Name;
        Console.WriteLine($"batch:  {batched.Queries} queries");
    }
}
```

```python
class FakeDb:                                    # counts how many "queries" are sent
    def __init__(self) -> None:
        self.queries = 0
        self._books = [(1, "A", 1), (2, "B", 2), (3, "C", 1)]
        self._authors = {1: "Ann", 2: "Bob"}

    def books(self):
        self.queries += 1
        return self._books

    def author_by_id(self, id):
        self.queries += 1
        return self._authors[id]

    def authors_by_ids(self, ids):
        self.queries += 1
        return {i: self._authors[i] for i in ids}


naive = FakeDb()
for _, _, author_id in naive.books():            # 1 query + one per book
    naive.author_by_id(author_id)
print(f"naive:  {naive.queries} queries")

batched = FakeDb()
books = batched.books()
authors = batched.authors_by_ids({a for _, _, a in books})   # 1 + 1
for _, _, author_id in books:
    authors[author_id]
print(f"batch:  {batched.queries} queries")
```

```text
naive:  4 queries
batch:  2 queries
```

Три книги дали 4 запроса против 2. Лечение: загрузить связанное заранее (в ORM — жадная загрузка, `Include` в EF Core, `selectinload` в SQLAlchemy) или одним запросом получить все нужные записи по набору ключей.

## Ленивые запросы и закрытое соединение

Если репозиторий возвращает **ленивую** последовательность, запрос выполнится при переборе — возможно, уже после закрытия соединения или области:
```csharp
public class Connection : IDisposable
{
    public bool Open { get; private set; } = true;
    public void Dispose() => Open = false;
}

public class Repository
{
    // BUG: returns a lazy sequence that reads from the connection only when enumerated
    public IEnumerable<string> Names(Connection c)
    {
        foreach (var n in new[] { "ann", "bob" })
        {
            if (!c.Open) throw new InvalidOperationException("connection is closed");
            yield return n;
        }
    }
}

public static class Demo
{
    public static void Run()
    {
        var repo = new Repository();
        IEnumerable<string> names;
        using (var c = new Connection())
            names = repo.Names(c);                           // looks fine: the "query" has not run yet

        try { Console.WriteLine(string.Join(",", names)); }  // enumerated after the connection was closed
        catch (InvalidOperationException e) { Console.WriteLine($"error: {e.Message}"); }

        using (var c = new Connection())
            names = repo.Names(c).ToList();                  // the fix: materialize inside the connection scope
        Console.WriteLine(string.Join(",", names));
    }
}
```

```python
class Connection:
    def __init__(self) -> None:
        self.open = True

    def __enter__(self): return self

    def __exit__(self, *exc) -> None:
        self.open = False


def names(c: Connection):                        # BUG: a generator reads from the connection only when iterated
    for n in ("ann", "bob"):
        if not c.open:
            raise RuntimeError("connection is closed")
        yield n


with Connection() as c:
    result = names(c)                            # looks fine: the "query" has not run yet

try:
    print(",".join(result))                      # iterated after the connection was closed
except RuntimeError as e:
    print(f"error: {e}")

with Connection() as c:
    result = list(names(c))                      # the fix: materialize inside the connection scope
print(",".join(result))
```

```text
error: connection is closed
ann,bob
```

Код выглядит верно, но перебор происходит вне соединения. Правило: репозиторий возвращает **материализованные** коллекции (`List`, `list`), а не ленивые. Та же ловушка у `IQueryable` в .NET: запрос достраивается и выполняется вызывающим, часто в неподходящее время.

## DTO и границы

- **DTO — только данные**, без поведения; формат подстроен под потребителя (API, представление).
- **Маппинг** между сущностью и DTO — рутинный код; его пишут явно или генерируют, но не отдают «автомагии», скрывающей утечки полей.
- **Не смешивайте DTO и доменную модель:** изменения контракта API не должны менять домен, и наоборот.

## Specification и запросы

Specification в памяти удобна для правил домена («может ли клиент получить скидку»). Для запросов к базе её надо превратить в условие хранилища: в .NET — в дерево выражений (`Expression<Func<T,bool>>`), которое ORM переводит в SQL; в Python — в условие ORM. Спецификация на обычных функциях выполнится в памяти уже после выборки всех строк — это дорого.

## Как выбрать

| Ситуация | Что взять |
|---|---|
| Простой CRUD, небольшое приложение | ORM напрямую, без своего репозитория |
| Сложный домен, нужны тесты без базы | Repository + Data Mapper |
| Несколько операций должны быть атомарными | Unit of Work (часто уже есть в ORM) |
| Публичный API | DTO на границе |
| Много комбинируемых условий отбора | Specification |
| Сценарии с транзакциями | Service Layer |

## Лучшие практики

- Репозиторий возвращает доменные объекты и материализованные коллекции.
- Одна транзакция — один сценарий сервисного слоя.
- Не раскрывайте сущности в API.
- Следите за числом запросов в тестах (счётчик запросов, как в примере с N+1).
- Объявляйте репозиторий для агрегата, а не для каждой таблицы.

## Частые ошибки

- ❌ Репозиторий на каждую таблицу → ✅ репозиторий на агрегат.
- ❌ Возврат `IQueryable` из репозитория → ✅ конкретный результат или спецификация.
- ❌ Запросы в цикле → ✅ пакетная загрузка.
- ❌ DTO с логикой → ✅ только данные.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/advanced.ru.md), [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- В C#: [Архитектура приложений](../../../csharp/modules/21-architecture/advanced.ru.md)
- В базах данных: [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [DbContext Class — EF Core](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext)
- [Infrastructure persistence layer with EF Core — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Eager Loading of Related Data — EF Core](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Session Basics — SQLAlchemy](https://docs.sqlalchemy.org/en/20/orm/session_basics.html)
- [Active Record (Fowler)](https://martinfowler.com/eaaCatalog/activeRecord.html)
