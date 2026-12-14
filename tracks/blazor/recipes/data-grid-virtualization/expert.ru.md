---
title: "Таблица на 100 000 строк — масштаб и крайние случаи"
lang: ru
track: blazor
kind: recipe
doc: expert
slug: data-grid-virtualization
part: 3
tags: [blazor, virtualization, quickgrid, server-paging, debounce, keyset-pagination]
versions: ".NET 11, Microsoft.AspNetCore.Components.QuickGrid 11.0.0"
status: draft
updated: 2026-12-14
---

# Таблица на 100 000 строк — масштаб и крайние случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

`Virtualize` держит над и под видимыми строками пустые распорки, высоту которых вычисляет по общему числу. Когда распорка попадает в область видимости, компонент запрашивает новое окно. Отсюда две потребности: быстрый доступ к произвольному смещению и общее число.

## База данных

- `OFFSET n` заставляет базу пройти и отбросить `n` строк: чем дальше прокрутка, тем медленнее.
- Seek-пагинация (keyset) начинает после последнего увиденного ключа и не замедляется, но не умеет прыгать к произвольному номеру — а ползунок прокрутки это делает. Она подходит для «загрузить ещё» ([упражнение 1](exercises.ru.md)).
- `COUNT(*)` на большой таблице дорог: кешируйте его на короткое время:

**Код:** [`Ex03_CountCache.cs`](code/Examples/Ex03_CountCache.cs)

```csharp
namespace Examples;

public sealed class Ex03_CountCache(TimeProvider time, TimeSpan lifetime)
{
    private readonly Dictionary<string, (int Total, DateTimeOffset At)> cache = [];

    public async ValueTask<int> GetAsync(string search, Func<string, Task<int>> count)
    {
        if (cache.TryGetValue(search, out var hit) && time.GetUtcNow() - hit.At < lifetime)
        {
            return hit.Total;
        }
        var total = await count(search);
        cache[search] = (total, time.GetUtcNow());
        return total;
    }
}
```

Этот кеш не потокобезопасен и не ограничен по размеру: для общего использования берите `HybridCache`.

## Справочник

| Решение | Где |
|---|---|
| только видимое окно | `Virtualize`, `ItemsProvider` |
| устойчивый ключ строки | `@key`, `ItemKey` |
| отмена устаревшего | `CancellationToken` |
| пауза ввода | debounce с `TimeProvider` |
| перечитать данные | `RefreshDataAsync` |
| пустой результат | `EmptyContent` |
| асинхронный Entity Framework | адаптер QuickGrid, `IDbContextFactory` |

## Подвохи

### Подвох: данные меняются во время прокрутки

Вставка строк выше окна сдвигает смещения: пользователь видит повторы или пропуски.

### Подвох: `ItemKey` по индексу

При смене сортировки строки получат чужие компоненты.

### Подвох: огромный `ToList` в сортировке

Источник, сортирующий всё в памяти на каждый запрос, как в учебном `ProductStore`, не годится для настоящих объёмов: переносите работу в базу.

### Подвох: прокрутка не сбрасывается после поиска

Позиция прокрутки принадлежит контейнеру. Если после нового поиска нужно начало списка, прокрутите его явно.

## Компромиссы и альтернативы

- **Прокрутка или страницы.** Страницы проще, дают ссылки на место и дешевле для базы.
- **«Загрузить ещё».** Хорошо сочетается с seek-пагинацией.
- **Загрузить всё в браузер.** Для нескольких тысяч лёгких строк в WebAssembly это допустимо и быстрее в отклике.

## Вопросы с собеседований

**1. Что решает виртуализация?**

<details><summary>Ответ</summary>

Число элементов в DOM и объём рендеринга.

</details>

**2. Почему виртуализация без серверной загрузки недостаточна?**

<details><summary>Ответ</summary>

Все данные всё равно читаются и хранятся в памяти.

</details>

**3. Чем плох большой `OFFSET`?**

<details><summary>Ответ</summary>

База проходит все пропускаемые строки.

</details>

**4. Что такое seek-пагинация?**

<details><summary>Ответ</summary>

Выборка после последнего увиденного ключа.

</details>

**5. Зачем debounce?**

<details><summary>Ответ</summary>

Чтобы не запрашивать на каждую букву.

</details>

**6. Что делать с устаревшим запросом?**

<details><summary>Ответ</summary>

Отменить токеном.

</details>

**7. Почему сортировка должна быть устойчивой?**

<details><summary>Ответ</summary>

Иначе строки повторяются или теряются между окнами.

</details>

**8. Зачем нужно общее число?**

<details><summary>Ответ</summary>

Для высоты распорок и ползунка.

</details>

**9. Как обновить таблицу после изменения данных?**

<details><summary>Ответ</summary>

`RefreshDataAsync`.

</details>

**10. Когда лучше страницы?**

<details><summary>Ответ</summary>

Когда нужны ссылки на место, печать или очень дорогое смещение.

</details>

## Связанные материалы

- [15 · Производительность рендеринга](../../modules/15-rendering-performance/expert.ru.md)
- [Дорожная карта](../../overview.ru.md)

## Источники

- [Virtualization](https://learn.microsoft.com/aspnet/core/blazor/components/virtualization?view=aspnetcore-11.0)
- [Pagination in EF Core](https://learn.microsoft.com/ef/core/querying/pagination)
