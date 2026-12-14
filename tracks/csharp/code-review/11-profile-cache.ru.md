---
title: "11 · Кэш профилей пользователей"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 11-profile-cache
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 11 · Кэш профилей пользователей 🔴

🌐 **Русский** · [English](11-profile-cache.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет кэш профилей перед базой данных.

- `ProfileCache` — **singleton**, его вызывают параллельные запросы.
- Одновременные обращения за одним `id` приводят к **одной** загрузке из базы.
- Запись живёт не дольше 5 минут: профили меняют и другие приложения.
- Ошибка загрузки не кэшируется.
- Отмена одним вызывающим не влияет на остальных.
- После завершения `RenameAsync` чтения возвращают новое имя.
- `GetForBadgeAsync` возвращает имя заглавными буквами для печати бейджа, сами данные профиля не меняются.

## Код

`ProfileCache.cs`:

```csharp
using System.Collections.Concurrent;

namespace Shop.Profiles;

public sealed class Profile
{
    public required int Id { get; init; }

    public required string Name { get; set; }
}

public interface IProfileStore
{
    Task<Profile> LoadAsync(int id, CancellationToken ct);

    Task SaveNameAsync(int id, string name, CancellationToken ct);
}

public sealed class ProfileCache(IProfileStore store)
{
    private readonly ConcurrentDictionary<int, Task<Profile>> _cache = new();

    public Task<Profile> GetAsync(int id, CancellationToken ct = default) =>
        _cache.GetOrAdd(id, key => store.LoadAsync(key, ct));

    public async Task<Profile> GetForBadgeAsync(int id, CancellationToken ct = default)
    {
        var profile = await GetAsync(id, ct);
        profile.Name = profile.Name.ToUpperInvariant();
        return profile;
    }

    public async Task RenameAsync(int id, string name, CancellationToken ct = default)
    {
        _cache.TryRemove(id, out _);
        await store.SaveNameAsync(id, name, ct);
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 2 блокера и 4 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 21 · важно · записи не устаревают**

Словарь хранит всё вечно: изменения из других приложений не видны до перезапуска, а память растёт с числом пользователей.

Исправление: срок жизни записи и ограничение размера. В реальном коде — `HybridCache` или `IMemoryCache`.

**Комментарий к PR:** «Нет срока жизни, а по требованиям — 5 минут. Предлагаю `HybridCache`».

</details>

<details><summary>Проблема 2</summary>

**Строка 24 · важно · фабрика `GetOrAdd` выполняется несколько раз**

`ConcurrentDictionary` не держит блокировку во время вызова фабрики. Два потока, пришедшие одновременно, оба запустят загрузку, а в словаре останется одна задача.

Исправление: хранить `Lazy<Task<Profile>>`: лишних объектов может создаться несколько, но запустится только тот, что попал в словарь.

**Комментарий к PR:** «`GetOrAdd` не гарантирует один вызов фабрики. Нужен `Lazy`».

</details>

<details><summary>Проблема 3</summary>

**Строка 24 · блокер · ошибка кэшируется навсегда**

В словарь кладётся задача, и если она завершилась ошибкой, все следующие вызовы получают ту же ошибку. Один секундный сбой базы делает профиль недоступным до перезапуска.

Исправление: при неудаче удалять именно эту запись (`TryRemove(KeyValuePair)`).

**Комментарий к PR:** «Блокер: упавшая задача остаётся в кэше. После сбоя профиль не загрузится никогда».

</details>

<details><summary>Проблема 4</summary>

**Строка 24 · блокер · токен первого вызывающего управляет общей загрузкой**

Задача общая, а загружается с токеном того, кто пришёл первым. Его отмена отменяет загрузку для всех ожидающих, и отменённая задача остаётся в кэше.

Исправление: загружать с `CancellationToken.None`, а каждому вызывающему ждать через `WaitAsync(ct)`.

**Комментарий к PR:** «Блокер: отмена одного запроса ломает остальные. Токен должен отменять только ожидание».

</details>

<details><summary>Проблема 5</summary>

**Строка 29 · важно · изменяется объект из кэша**

`GetForBadgeAsync` переписывает `Name` у того самого экземпляра, который получают все. После печати бейджа весь сайт показывает имя заглавными.

Исправление: сделать `Profile` неизменяемым и возвращать копию (`profile with { Name = … }`).

**Комментарий к PR:** «Меняем общий объект из кэша. Лучше `record` с `init` и копия через `with`».

</details>

<details><summary>Проблема 6</summary>

**Строки 35–36 · важно · кэш сбрасывается до записи**

Чтение, пришедшее между удалением и сохранением, положит в кэш старое имя, и оно останется там после переименования.

Исправление: сначала сохранить, потом удалить запись — в `finally`, потому что неудачная запись тоже могла что-то изменить.

**Комментарий к PR:** «Инвалидация должна быть после записи, иначе старое имя вернётся в кэш».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 23.** `GetAsync` возвращает задачу без `async`/`await`. Здесь это допустимо: нет ни `using`, ни `try`, которые требовали бы дождаться результата.
- **Строка 35.** `TryRemove(id, out _)` не проверяет результат. Это нормально: записи могло и не быть.

</details>

<details><summary>Замечания вне счёта</summary>

Даже в исправленной версии чтение, начатое до записи и закончившееся после инвалидации, не попадёт обратно в кэш, но отдаст старое имя своему вызывающему. При нескольких экземплярах приложения локальный кэш у каждого свой: нужен распределённый кэш или сообщения об инвалидации.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/ProfileCache.cs](code/Fixed/ProfileCache.cs), [code/Tests/ProfileTests.cs](code/Tests/ProfileTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ProfileTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [18 · Многопоточность](../modules/18-concurrency/overview.ru.md)
- [18a · Примитивы синхронизации](../modules/18a-synchronization-primitives/overview.ru.md)
- [Кэширование](../recipes/caching/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [ConcurrentDictionary.GetOrAdd](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd)
- [`Lazy<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)

</details>
