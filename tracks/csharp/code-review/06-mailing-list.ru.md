---
title: "06 · Список рассылки"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 06-mailing-list
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 06 · Список рассылки 🟢

🌐 **Русский** · [English](06-mailing-list.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет список получателей рассылки.

- Адреса сравниваются **без учёта регистра**. Один адрес не может быть в списке дважды.
- `Subscribe` возвращает `false`, если адрес уже подписан, и список не меняется.
- `Subscribers` отдаёт получателей в порядке подписки, только для чтения.
- `Find` ищет по адресу и возвращает `null`, если его нет.
- `RemoveInactive` удаляет тех, кто не проявлял активности с даты `cutoff`, и возвращает их число. Удалённый адрес можно подписать снова.
- Проверка формата адреса делается до вызова.

## Код

`MailingList.cs`:

```csharp
namespace Shop.Mailing;

public sealed class Subscriber(string email, DateOnly lastSeen)
{
    public string Email { get; } = email;

    public DateOnly LastSeen { get; set; } = lastSeen;

    public override bool Equals(object? obj) =>
        obj is Subscriber other &&
        string.Equals(Email, other.Email, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() => Email.GetHashCode();
}

public sealed class MailingList
{
    private readonly HashSet<Subscriber> _unique = new();
    private readonly List<Subscriber> _ordered = new();

    public List<Subscriber> Subscribers => _ordered;

    public bool Subscribe(string email, DateOnly today)
    {
        var subscriber = new Subscriber(email, today);
        _ordered.Add(subscriber);
        return _unique.Add(subscriber);
    }

    public Subscriber? Find(string email) =>
        _ordered.First(s => s.Email == email);

    public int RemoveInactive(DateOnly cutoff)
    {
        var removed = 0;

        foreach (var subscriber in _ordered.ToList())
        {
            if (subscriber.LastSeen < cutoff)
            {
                _ordered.Remove(subscriber);
                removed++;
            }
        }

        return removed;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · блокер · `GetHashCode` не согласован с `Equals`**

`Equals` не различает регистр, а хэш-код — различает. `HashSet<T>` сначала сравнивает хэши и до `Equals` обычно не доходит, поэтому `ann@x.com` и `ANN@x.com` живут в нём как два получателя.

Исправление: `StringComparer.OrdinalIgnoreCase.GetHashCode(Email)`.

**Комментарий к PR:** «Блокер: равные объекты дают разные хэш-коды, `HashSet` пропускает дубликаты».

</details>

<details><summary>Проблема 2</summary>

**Строка 21 · важно · внутренний список открыт наружу**

Свойство отдаёт сам `_ordered`. Любой код может добавить или удалить получателя в обход проверки уникальности, и `_ordered` разойдётся с `_unique`.

Исправление: тип `IReadOnlyList<Subscriber>` и `_ordered.AsReadOnly()`. Одного типа свойства мало: ссылку можно привести обратно к `List<T>`.

**Комментарий к PR:** «`Subscribers` отдаёт изменяемый список. Верни обёртку только для чтения».

</details>

<details><summary>Проблема 3</summary>

**Строки 26–27 · блокер · дубликат попадает в список до проверки**

Получатель сначала добавляется в `_ordered`, потом выясняется, был ли он в `_unique`. Метод возвращает `false`, но адрес уже в списке дважды и получит два письма.

Исправление: сначала `_unique.Add`, и только при успехе — `_ordered.Add`.

**Комментарий к PR:** «Блокер: `false` возвращается, а дубликат уже добавлен».

</details>

<details><summary>Проблема 4</summary>

**Строка 31 · важно · `Find` чувствителен к регистру и бросает исключение**

`==` сравнивает строки с учётом регистра, а `First` бросает `InvalidOperationException`, если совпадений нет. Требования — без учёта регистра и `null`.

Исправление: `FirstOrDefault` со `string.Equals(..., StringComparison.OrdinalIgnoreCase)`.

**Комментарий к PR:** «`Find` должен возвращать `null` и не различать регистр».

</details>

<details><summary>Проблема 5</summary>

**Строки 33–46 · важно · удаление не затрагивает `_unique`**

Получатель исчезает из списка, но остаётся в множестве. Повторная подписка вернёт `false`, а при нынешнем порядке добавления в `Subscribe` поведение станет ещё запутаннее.

Исправление: удалять из обеих коллекций — `_unique.RemoveWhere` и `_ordered.RemoveAll`.

**Комментарий к PR:** «`RemoveInactive` чистит только список: удалённый адрес нельзя подписать заново».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 37.** `foreach (var subscriber in _ordered.ToList())` с удалением из `_ordered` внутри цикла не бросит исключение: перебирается копия.
- **Строка 9.** `LastSeen` изменяем, хотя объект лежит в `HashSet`. Это безопасно, потому что поле не участвует ни в `Equals`, ни в `GetHashCode`.

</details>

<details><summary>Замечания вне счёта</summary>

Две коллекции с одними данными нужно держать согласованными вручную: хватило бы одного `Dictionary<string, Subscriber>` с компаратором, если порядок подписки можно получить сортировкой. `_ordered.Remove` в цикле даёт квадратичное время на больших списках.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/MailingList.cs](code/Fixed/MailingList.cs), [code/Tests/MailingTests.cs](code/Tests/MailingTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~MailingTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [05 · Интерфейсы, структуры, записи](../modules/05-interfaces-structs-records/overview.ru.md)
- [06 · Коллекции и обобщения](../modules/06-collections-and-generics/overview.ru.md)
- [04 · ООП: классы и объекты](../modules/04-oop-basics/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Object.GetHashCode](https://learn.microsoft.com/en-us/dotnet/api/system.object.gethashcode)
- [`List<T>.AsReadOnly`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.asreadonly)

</details>
