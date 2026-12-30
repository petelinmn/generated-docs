---
title: "Упражнения: Мультимодальность"
lang: ru
track: llm
kind: module
doc: exercises
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (декабрь 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Упражнения: Мультимодальность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Счётчик токенов

**Задача:** функция стоимости изображения в долларах при заданной цене за миллион входных токенов.

**Ожидаемый результат:** 1000 изображений 1000×1000 по $4 — около $5.18.

<details><summary>Подсказка</summary>

`visual_tokens × count × price / 1_000_000`.

</details>

<details><summary>Решение</summary>

```python
import math


def image_cost(width: int, height: int, count: int, price_per_mtok: float) -> float:
    tokens = math.ceil(width / 28) * math.ceil(height / 28)
    return tokens * count * price_per_mtok / 1_000_000


print(round(image_cost(1000, 1000, 1000, 4.0), 2))  # 5.18
```

Изображение не превышает предел, поэтому уменьшать не нужно.

</details>

## 2. 🟡 Блоки запроса

**Задача:** функция, строящая `content` из списка изображений с подписями и вопросом в конце.

**Ожидаемый результат:** для двух изображений — пять блоков.

<details><summary>Подсказка</summary>

Пара «текст, изображение» на каждое.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Проверка чека

**Задача:** функция `check_receipt`, возвращающая список расхождений, включая отсутствие позиций.

**Ожидаемый результат:** пустой список для согласованного чека.

<details><summary>Подсказка</summary>

Деньги — целые центы.

</details>

<details><summary>Решение</summary>

```python
def check_receipt(receipt: dict) -> list[str]:
    if not receipt["items"]:
        return ["no items"]
    total = sum(i["price_cents"] * i["quantity"] for i in receipt["items"])
    return [] if total == receipt["total_cents"] else [f"items give {total}, receipt says {receipt['total_cents']}"]


print(check_receipt({"items": [{"price_cents": 750, "quantity": 2}], "total_cents": 1500}))  # []
```

</details>
