---
title: "05 · Importing prices from CSV"
lang: en
track: csharp
kind: code-review
doc: task
slug: 05-price-import
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 05 · Importing prices from CSV 🟢

🌐 [Русский](05-price-import.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds loading of prices from a supplier's file. The method receives the lines of the file.

- The first line is a header, the following lines look like `sku;price`. Values never contain `;` or quotes.
- The decimal separator in the file is a **dot**. The server may run with any regional settings.
- Spaces around values are allowed, empty lines are skipped.
- A price must be positive.
- If an SKU repeats, the last line wins.
- A bad line does not stop the import: a message with the line number as an editor shows it goes to `Errors`.

## Code

`PriceImporter.cs`:

```csharp
namespace Shop.Catalog;

public sealed record ImportResult(
    IReadOnlyDictionary<string, decimal> Prices, IReadOnlyList<string> Errors);

public static class PriceImporter
{
    public static ImportResult Import(IReadOnlyList<string> lines)
    {
        var prices = new Dictionary<string, decimal>();
        var errors = new List<string>();

        for (var i = 1; i < lines.Count; i++)
        {
            try
            {
                var parts = lines[i].Split(';');
                var price = decimal.Parse(parts[1]);

                prices.Add(parts[0], price);
            }
            catch (FormatException)
            {
                errors.Add($"Line {i}: invalid price");
            }
        }

        return new ImportResult(prices, errors);
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**6 problems:** 3 blockers, 2 important ones and 1 minor. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Lines 17–18 · blocker · an empty or truncated line crashes the import**

For an empty line `Split` returns a one-element array, and `parts[1]` throws `IndexOutOfRangeException`. Only `FormatException` is caught, so the whole file is lost. The same happens with any line without `;`.

Fix: skip empty lines and check `parts.Length` before indexing.

**PR comment:** "Blocker: an empty line at the end of the file crashes the whole import with `IndexOutOfRangeException`."

</details>

<details><summary>Problem 2</summary>

**Line 17 · important · spaces are not trimmed**

The SKU ` A ` and the SKU `A` become different keys, and the price is "not found" where it is looked up.

Fix: `Split(';', StringSplitOptions.TrimEntries)`.

**PR comment:** "SKUs with spaces get into the dictionary as they are. Add `TrimEntries`."

</details>

<details><summary>Problem 3</summary>

**Line 18 · blocker · number parsing depends on server settings**

`decimal.Parse` without arguments uses the current culture. In `de-DE` the dot is the thousands separator, and `10.5` silently becomes `105`. In a culture with other separators the line simply fails to parse. On a developer machine with `en-US` everything works.

Fix: `decimal.TryParse` with `CultureInfo.InvariantCulture`. It is also worth excluding the thousands separator from the allowed styles (`NumberStyles.Float`).

**PR comment:** "Blocker: on a server with a German locale prices grow tenfold. We need `InvariantCulture`."

</details>

<details><summary>Problem 4</summary>

**Line 18 · important · the price is not checked to be positive**

`0` and `-5` are accepted silently and get into the catalog.

Fix: reject values not greater than zero and record an error.

**PR comment:** "Negative and zero prices pass. By the requirements that is a line error."

</details>

<details><summary>Problem 5</summary>

**Line 20 · blocker · a repeated SKU crashes the import**

`Dictionary.Add` throws `ArgumentException` if the key already exists. By the requirements the last line must win, and instead the whole import fails.

Fix: `prices[sku] = price`.

**PR comment:** "Blocker: `Add` throws on a duplicate. We need indexer assignment."

</details>

<details><summary>Problem 6</summary>

**Line 24 · minor · the line number is off by one**

`i` is a zero-based index, while the user counts lines from one. Following "Line 1" they will look at the header instead of the bad line.

Fix: `i + 1`.

**PR comment:** "The number in the message is an array index. In an editor this is line `i + 1`."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 14.** The loop starts at `i = 1`. It is not an off-by-one error: this skips the header.
- **Line 17.** Parsing with `Split` without quote support. For arbitrary CSV this would deserve a comment, but the requirements exclude `;` and quotes inside values.

</details>

<details><summary>Remarks that do not count</summary>

Exceptions as the normal way to validate data (`Parse` + `catch`) read worse than `TryParse`. The header is not checked: a file with swapped columns gives an error on every line without explaining why.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/PriceImporter.cs](code/Fixed/PriceImporter.cs), [code/Tests/PriceTests.cs](code/Tests/PriceTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~PriceTests"
```

</details>

<details><summary>Related materials</summary>

- [08 · Exceptions](../modules/08-exceptions/overview.en.md)
- [09a · Date and time](../modules/09a-date-and-time/overview.en.md)
- [12b · Files and streams](../modules/12b-files-and-streams/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Decimal.TryParse](https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryparse)
- [CultureInfo.InvariantCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.invariantculture)

</details>
