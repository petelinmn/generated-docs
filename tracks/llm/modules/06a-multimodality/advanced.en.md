---
title: "Multimodality: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Multimodality: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## PDF

```python
{"type": "document", "source": {"type": "base64", "media_type": "application/pdf", "data": data}}
```

The model receives the page text and its image, so it sees tables and charts. The cost adds up from both: typically 1500–3000 text tokens per page plus up to 1568 visual ones. Limits: 128 MB per request, 600 pages (100 with a window under 1M), no passwords or encryption.

A 40-page document is some 100–180 thousand input tokens per question. For a series of questions use [prompt caching](../12-context-engineering/overview.en.md), and for a large archive, search for the right pages ([RAG](../07-rag/basics.en.md)).

## Several images

Label them with text blocks, otherwise the answer has nothing to refer to:

```python
content = []
for number, data in enumerate(pages, start=1):
    content.append({"type": "text", "text": f"Image {number}:"})
    content.append({"type": "image", "source": {"type": "base64", "media_type": "image/png", "data": data}})
content.append({"type": "text", "text": "What changed between image 1 and image 2?"})
```

## Preparing an image

```python
import math


def visual_tokens(w: int, h: int) -> int:
    return math.ceil(w / 28) * math.ceil(h / 28)


def fit(width: int, height: int, max_edge: int = 1568, max_tokens: int = 1568) -> tuple[int, int]:
    scale = min(1.0, max_edge / max(width, height))
    while True:
        w, h = max(1, int(width * scale)), max(1, int(height * scale))
        if visual_tokens(w, h) <= max_tokens:
            return w, h
        scale *= 0.999


for size in [(1920, 1080), (3840, 2160), (800, 600)]:
    w, h = fit(*size)
    print(size, "->", (w, h), visual_tokens(w, h))
```

```text
(1920, 1080) -> (1456, 819) 1560
(3840, 2160) -> (1456, 819) 1560
(800, 600) -> (800, 600) 638
```

The function approximates the standard-tier downscaling: for these sizes the result matched the documentation table. The exact rule is on the page about coordinates.

In practice: rotate the photo by EXIF, crop margins, do not recompress JPEG — artifacts spoil small text.

## Extraction with checks

A response schema guarantees the shape, not the truth. Domain checks are separate:

```python
def check_receipt(receipt: dict) -> list[str]:
    errors = []
    total = sum(item["price_cents"] * item["quantity"] for item in receipt["items"])
    if total != receipt["total_cents"]:
        errors.append(f"items give {total}, receipt says {receipt['total_cents']}")
    return errors
```

A mismatch is a reason to ask again or hand over to a human.

## Sound

> ⚠️ Check: audio capabilities of providers change fast; consult the documentation of the chosen API.

If an API does not accept sound, a pipeline is built: speech-to-text (for example the open Whisper model), then a text model. Intonation and paralinguistics are lost, but a transcript can be stored, searched and checked. "Speech-to-speech" models do without intermediate text and have lower latency.

## Best practices

- Put images and documents before the question.
- Ask to quote the value read, not only the conclusion.
- Allow the answer "unreadable".
- Collect a set of examples and [evaluate](../10-evals/basics.en.md) accuracy per field.

## Common mistakes

- ❌ A PDF where the source text exists → ✅ pass the text.
- ❌ One request over 200 pages for one figure → ✅ find the page first.
- ❌ Coordinates without rescaling → ✅ they are relative to the downscaled image.

## Comparison with other tracks

Multimodal search relies on [embeddings](../06-embeddings/advanced.en.md) — a shared vector space for text and pictures.

## Related materials

- [RAG](../07-rag/advanced.en.md)

## Sources

- [Claude: PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Claude: Coordinates and bounding boxes](https://platform.claude.com/docs/en/build-with-claude/vision-coordinates)
- [openai/whisper](https://github.com/openai/whisper)
