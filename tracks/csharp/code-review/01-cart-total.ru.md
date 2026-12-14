---
title: "01 · Сумма корзины с промокодом"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 01-cart-total
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 01 · Сумма корзины с промокодом 🟢

🌐 **Русский** · [English](01-cart-total.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Интернет-магазин добавляет промокоды. PR вводит расчёт суммы к оплате. Требования из задачи:

- Сумма равна сумме «цена × количество» по всем строкам корзины.
- Количество в каждой строке положительное: корзина с другим значением некорректна.
- Промокод даёт скидку в процентах (целое число от 1 до 100) и действует по указанную дату **включительно**.
- Покупатели вводят код вручную, регистр букв не важен.
- Результат округляется до копеек, половина копейки — в большую сторону.
- Неизвестный или просроченный код не даёт скидки, это не ошибка.

## Код

`CartCalculator.cs`:

```csharp
namespace Shop.Checkout;

public sealed record CartLine(string Sku, decimal Price, int Quantity);

public sealed record Cart(IReadOnlyList<CartLine> Lines);

public sealed record PromoCode(string Code, int Percent, DateTime ValidUntil);

public sealed class CartCalculator
{
    private readonly Dictionary<string, PromoCode> _promoCodes;

    public CartCalculator(IEnumerable<PromoCode> promoCodes)
    {
        _promoCodes = promoCodes.ToDictionary(p => p.Code);
    }

    public decimal CalculateTotal(Cart cart, string? code, DateTime now)
    {
        try
        {
            decimal total = 0;

            foreach (var line in cart.Lines)
            {
                if (line.Quantity <= 0)
                {
                    throw new ArgumentException($"Invalid quantity for {line.Sku}");
                }

                total += line.Price * line.Quantity;
            }

            if (code != null && _promoCodes.TryGetValue(code, out var promo))
            {
                if (now <= promo.ValidUntil)
                {
                    total -= total * (promo.Percent / 100);
                }
            }

            return Math.Round(total, 2);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to calculate total: {ex.Message}");
            return 0;
        }
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор. То же самое можно сделать в чате командой `/review-me csharp 01`: Claude сверит твои замечания с разбором.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 15 · важно · код чувствителен к регистру**

Словарь создан с компаратором по умолчанию, поэтому `sale10` не находит `SALE10`. Покупатель не получает скидку и не видит никакой ошибки.

Исправление: `ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase)`.

**Комментарий к PR:** «Коды вводят вручную, а словарь различает регистр. Передай `StringComparer.OrdinalIgnoreCase`».

</details>

<details><summary>Проблема 2</summary>

**Строки 7 и 36 · важно · в последний день код не действует**

`ValidUntil` — это `DateTime`. Дата «31 декабря» без времени означает полночь в начале этого дня, и `now <= promo.ValidUntil` ложно уже в 00:00:01. Код теряет целый день действия.

Исправление: хранить `DateOnly` и сравнивать `DateOnly.FromDateTime(now) <= promo.ValidUntil`. Заодно тип перестаёт обещать точность, которой в требовании нет. Отдельный вопрос автору: в каком часовом поясе считается день.

**Комментарий к PR:** «„По 31 декабря включительно“ здесь превращается в „до начала 31 декабря“. Предлагаю `DateOnly`».

</details>

<details><summary>Проблема 3</summary>

**Строка 38 · блокер · скидка меньше 100% не применяется**

`promo.Percent / 100` — деление двух `int`, результат 0 для любого процента меньше 100. Умножение на `decimal` происходит уже после деления.

Исправление: `total -= total * promo.Percent / 100;` — сначала умножение на `decimal`, потом деление.

**Комментарий к PR:** «`Percent / 100` делится нацело и даёт 0: промокоды не работают. Нужен тест на скидку».

</details>

<details><summary>Проблема 4</summary>

**Строка 42 · важно · банковское округление**

`Math.Round` по умолчанию округляет половину к чётному (`MidpointRounding.ToEven`): 0,125 → 0,12. Требование — половина копейки вверх.

Исправление: `Math.Round(total, 2, MidpointRounding.AwayFromZero)`.

**Комментарий к PR:** «По умолчанию `Math.Round` округляет к чётному, а в требованиях — вверх. Укажи `MidpointRounding`».

</details>

<details><summary>Проблема 5</summary>

**Строки 44–48 · блокер · при любой ошибке заказ становится бесплатным**

`catch (Exception)` перехватывает и собственное исключение о неверном количестве, и любую другую ошибку, и возвращает `0`. Вызывающий код не отличит «ошибка» от «платить ничего не нужно». Корзина с отрицательным количеством даёт бесплатный заказ.

Исправление: убрать `try`/`catch` целиком. Исключение должно дойти до того, кто умеет его обработать.

**Комментарий к PR:** «Блокер: этот `catch` превращает любую ошибку в сумму 0. Давай уберём его совсем».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 31.** `line.Price * line.Quantity` умножает `decimal` на `int`. Это безопасно: `int` неявно преобразуется в `decimal` без потери точности, а деньги остаются в `decimal`. Замечание «нужно явное приведение» было бы лишним.

</details>

<details><summary>Замечания вне счёта</summary>

Справедливые, но не главные замечания: `Console.WriteLine` вместо логгера (уйдёт вместе с `catch`), `ArgumentException` без имени параметра, не проверяется диапазон `Percent`, `ToDictionary` падает на двух одинаковых кодах (для списка из настроек это может быть и желательно — спроси автора). В PR нет ни одного теста: об этом тоже стоит написать.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/CartCalculator.cs](code/Fixed/CartCalculator.cs), [code/Tests/CartTests.cs](code/Tests/CartTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~CartTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [02 · Типы и переменные](../modules/02-types-and-variables/overview.ru.md)
- [06 · Коллекции и обобщения](../modules/06-collections-and-generics/overview.ru.md)
- [08 · Исключения](../modules/08-exceptions/overview.ru.md)
- [09a · Дата и время](../modules/09a-date-and-time/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Math.Round](https://learn.microsoft.com/en-us/dotnet/api/system.math.round)
- [StringComparer](https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparer)

</details>
