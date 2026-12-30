---
title: "Multimodality"
lang: en
track: llm
kind: module
doc: overview
slug: 06a-multimodality
part: 1
levels: [1, 2, 3, 4]
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Multimodality

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A multimodal model accepts more than text: images, document pages, sometimes sound and video. For a developer this means a receipt, a screenshot or a diagram can be given to the model without separate recognition — but every picture costs tokens, and recognition mistakes look as confident as correct answers.

## Key ideas

- An image is passed as a content block next to the text.
- A picture becomes visual tokens; the price grows with the area.
- Large images are downscaled to the model's limit, and small text is lost in the process.
- A PDF is processed as text together with images of its pages.
- Not every API accepts sound: often it is first turned into text by a separate model.
- Counting, coordinates and fine detail need checking.

## Minimal example

```python
content = [
    {"type": "image", "source": {"type": "base64", "media_type": "image/jpeg", "data": data}},
    {"type": "text", "text": "List the items and the total on this receipt."},
]
client.messages.create(model="claude-opus-5-6", max_tokens=16000,
                       messages=[{"role": "user", "content": content}])
```

## When to use and when not

- ✅ Documents with tables and diagrams, screenshots, photos.
- ✅ Data extraction where the layout differs every time.
- ❌ Precise measurements and counting of small objects.
- ❌ When the source text or data exists: it is cheaper and more accurate than a picture.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | images in the API, their price and limits |
| [2. Advanced](advanced.en.md) | PDF, several images, preparation, audio |
| [3. Expert](expert.en.md) | how models see, injections through pictures, reference |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn llm 06a-multimodality level 5` |
| 6. Tests | not generated yet — `/learn llm 06a-multimodality level 6` |

## Related materials

- Prerequisites: [03 · Working with APIs](../03-llm-apis/overview.en.md), [04 · Structured output](../04-structured-output/overview.en.md)
- Next: [07 · RAG](../07-rag/overview.en.md), [16 · Security](../16-security/overview.en.md)
