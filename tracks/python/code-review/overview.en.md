---
title: "Code review: Python"
lang: en
track: python
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# Code review: Python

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
| [02 · A user's playlist](02-playlist.en.md) | 🟢 | 1 |
| [03 · Daily sales report](03-daily-report.en.md) | 🟢 | 1 |
| [04 · Importing prices from CSV](04-price-import.en.md) | 🟢 | 1 |
| [05 · Discount rules](05-discount-rules.en.md) | 🟡 | 2 |
| [06 · Exporting a report to a file](06-report-export.en.md) | 🟡 | 2 |
| [07 · Retrying a payment](07-payment-retry.en.md) | 🟡 | 2 |
| [08 · Searching users](08-user-search.en.md) | 🟡 | 2 |
| [09 · Polling suppliers concurrently](09-price-fetcher.en.md) | 🔴 | 3 |
| [10 · A rate limiter](10-rate-limiter.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/python/code-review/code
python -m pip install pytest   # once; with uv this step is not needed
python -m pytest               # or: uv run pytest
```

## Related materials

- [Python track](../overview.en.md)
