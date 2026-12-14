---
title: "Code review: C#"
lang: en
track: csharp
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# Code review: C#

🌐 [Русский](overview.ru.md) · **English**

Code review practice: you get a change from a pull request with its requirements, and problems are planted in it. The topics are mixed and not named in advance, as in a real review.

## How to work through it

1. Read the context: some errors are visible only from the requirements.
2. Write down your comments: the line, what will happen, how serious it is, how to fix it.
3. Open the walkthrough and compare. Count both misses and false alarms: every task has code that looks suspicious but is correct.

## Severity of comments

| Severity | Meaning |
|---|---|
| Blocker | A wrong result, lost money or data, a hang, a security hole. Must not be merged |
| Important | A requirement is broken, there will be a problem under load or in a rare case. Fix before merging |
| Minor | Readability and style. Does not block |

## Tasks

| Task | Difficulty | Part |
|---|---|---|
| [01 · Cart total with a promo code](01-cart-total.en.md) | 🟢 | 1 |
| [04 · Sales report for a period](04-sales-report.en.md) | 🟢 | 1 |
| [05 · Importing prices from CSV](05-price-import.en.md) | 🟢 | 1 |
| [06 · Mailing list](06-mailing-list.en.md) | 🟢 | 1 |
| [02 · Converting payments by exchange rate](02-currency-conversion.en.md) | 🟡 | 2 |
| [07 · Exporting orders to a file](07-order-export.en.md) | 🟡 | 2 |
| [08 · Sending notifications with retries](08-notification-retry.en.md) | 🟡 | 2 |
| [09 · Searching orders by number](09-order-search.en.md) | 🟡 | 2 |
| [03 · Seat reservation with payment](03-seat-reservation.en.md) | 🔴 | 3 |
| [10 · Sending email in the background](10-email-queue.en.md) | 🔴 | 3 |
| [11 · Cache of user profiles](11-profile-cache.en.md) | 🔴 | 3 |
| [12 · Reading messages from a stream](12-message-reader.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## Related materials

- [C# / .NET track](../overview.en.md)
