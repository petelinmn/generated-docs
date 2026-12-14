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

In the chat the `/review-me csharp` command does the same: it takes your comments, goes through them and saves the misses to `review.md` for repetition.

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
| [02 · Converting payments by exchange rate](02-currency-conversion.en.md) | 🟡 | 2 |
| [03 · Seat reservation with payment](03-seat-reservation.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## Related materials

- [C# / .NET track](../overview.en.md)
