---
title: "Exercises: Multimodality"
lang: en
track: llm
kind: module
doc: exercises
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Exercises: Multimodality

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Token counter

**Task:** a function giving the cost of images in dollars at a given price per million input tokens.

**Expected result:** 1000 images of 1000×1000 at $4 are about $5.18.

<details><summary>Hint</summary>

`visual_tokens × count × price / 1_000_000`.

</details>

<details><summary>Solution</summary>

```python
import math


def image_cost(width: int, height: int, count: int, price_per_mtok: float) -> float:
    tokens = math.ceil(width / 28) * math.ceil(height / 28)
    return tokens * count * price_per_mtok / 1_000_000


print(round(image_cost(1000, 1000, 1000, 4.0), 2))  # 5.18
```

The image is within the limit, so no downscaling is needed.

</details>

## 2. 🟡 Request blocks

**Task:** a function building `content` from a list of images with labels and a question at the end.

**Expected result:** five blocks for two images.

<details><summary>Hint</summary>

A "text, image" pair for each.

</details>

<details><summary>Solution</summary>

```python
def build_content(images: list[str], question: str) -> list[dict]:
    content = []
    for number, data in enumerate(images, start=1):
        content.append({"type": "text", "text": f"Image {number}:"})
        content.append({"type": "image", "source": {"type": "base64", "media_type": "image/png", "data": data}})
    content.append({"type": "text", "text": question})
    return content


print(len(build_content(["a", "b"], "Compare.")))  # 5
```

</details>

## 3. 🔴 Receipt check

**Task:** a `check_receipt` function returning a list of discrepancies, including missing lines.

**Expected result:** an empty list for a consistent receipt.

<details><summary>Hint</summary>

Money is integer cents.

</details>

<details><summary>Solution</summary>

```python
def check_receipt(receipt: dict) -> list[str]:
    if not receipt["items"]:
        return ["no items"]
    total = sum(i["price_cents"] * i["quantity"] for i in receipt["items"])
    return [] if total == receipt["total_cents"] else [f"items give {total}, receipt says {receipt['total_cents']}"]


print(check_receipt({"items": [{"price_cents": 750, "quantity": 2}], "total_cents": 1500}))  # []
```

</details>
