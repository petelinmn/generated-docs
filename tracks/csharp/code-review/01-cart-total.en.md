---
title: "01 · Cart total with a promo code"
lang: en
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


# 01 · Cart total with a promo code 🟢

🌐 [Русский](01-cart-total.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An online shop is adding promo codes. The PR introduces the calculation of the amount to pay. Requirements from the ticket:

- The total is the sum of "price × quantity" over all cart lines.
- The quantity in every line is positive: a cart with any other value is invalid.
- A promo code gives a percentage discount (an integer from 1 to 100) and is valid through the given date **inclusive**.
- Customers type the code by hand, letter case does not matter.
- The result is rounded to cents, half a cent goes up.
- An unknown or expired code gives no discount; this is not an error.

## Code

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

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that. You can also do it in the chat with `/review-me csharp 01`: Claude compares your comments with the walkthrough.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 2 blockers and 3 important ones. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 15 · important · the code is case-sensitive**

The dictionary is created with the default comparer, so `sale10` does not find `SALE10`. The customer gets no discount and sees no error.

Fix: `ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase)`.

**PR comment:** "Codes are typed by hand, but the dictionary is case-sensitive. Pass `StringComparer.OrdinalIgnoreCase`."

</details>

<details><summary>Problem 2</summary>

**Lines 7 and 36 · important · the code does not work on its last day**

`ValidUntil` is a `DateTime`. The date "31 December" without a time means midnight at the start of that day, so `now <= promo.ValidUntil` is already false at 00:00:01. The code loses a whole day of validity.

Fix: store a `DateOnly` and compare `DateOnly.FromDateTime(now) <= promo.ValidUntil`. The type then stops promising a precision that the requirement does not have. A separate question for the author: in which time zone is the day counted?

**PR comment:** "'Through 31 December inclusive' becomes 'until 31 December starts' here. I suggest `DateOnly`."

</details>

<details><summary>Problem 3</summary>

**Line 38 · blocker · a discount below 100% is not applied**

`promo.Percent / 100` divides two `int` values, so the result is 0 for any percentage below 100. The multiplication by a `decimal` happens after the division.

Fix: `total -= total * promo.Percent / 100;` — multiply by the `decimal` first, then divide.

**PR comment:** "`Percent / 100` is integer division and gives 0: promo codes do not work. We need a test for the discount."

</details>

<details><summary>Problem 4</summary>

**Line 42 · important · banker's rounding**

By default `Math.Round` rounds a half to the even digit (`MidpointRounding.ToEven`): 0.125 → 0.12. The requirement is that half a cent goes up.

Fix: `Math.Round(total, 2, MidpointRounding.AwayFromZero)`.

**PR comment:** "`Math.Round` rounds to even by default, the requirement says up. Specify `MidpointRounding`."

</details>

<details><summary>Problem 5</summary>

**Lines 44–48 · blocker · any error makes the order free**

`catch (Exception)` catches both the method's own exception about a bad quantity and any other error, and returns `0`. The caller cannot tell "an error" from "nothing to pay". A cart with a negative quantity gives a free order.

Fix: remove the `try`/`catch` altogether. The exception must reach the code that knows how to handle it.

**PR comment:** "Blocker: this `catch` turns any error into a total of 0. Let's remove it completely."

</details>

<details><summary>Traps: what is fine here</summary>

**Line 31.** `line.Price * line.Quantity` multiplies a `decimal` by an `int`. This is safe: the `int` converts to `decimal` implicitly without losing precision, and money stays in `decimal`. A comment like "add an explicit cast" would be noise.

</details>

<details><summary>Remarks that do not count</summary>

Fair but secondary remarks: `Console.WriteLine` instead of a logger (it goes away with the `catch`), `ArgumentException` without a parameter name, the range of `Percent` is not checked, `ToDictionary` throws on two equal codes (for a list from settings this may even be desirable — ask the author). The PR has no tests at all: that is worth a comment too.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/CartCalculator.cs](code/Fixed/CartCalculator.cs), [code/Tests/CartTests.cs](code/Tests/CartTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~CartTests"
```

</details>

<details><summary>Related materials</summary>

- [02 · Types and variables](../modules/02-types-and-variables/overview.en.md)
- [06 · Collections and generics](../modules/06-collections-and-generics/overview.en.md)
- [08 · Exceptions](../modules/08-exceptions/overview.en.md)
- [09a · Date and time](../modules/09a-date-and-time/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Math.Round](https://learn.microsoft.com/en-us/dotnet/api/system.math.round)
- [StringComparer](https://learn.microsoft.com/en-us/dotnet/api/system.stringcomparer)

</details>
