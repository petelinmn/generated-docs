---
title: "Multimodality: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Multimodality: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [working with APIs](../03-llm-apis/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The store receives photos of receipts and delivery notes. So far the model has only been given text. By the end you can send an image, estimate its cost in advance and know where the model makes mistakes.

## Preparation

`pip install anthropic` (or `uv add anthropic`) and a key in the `ANTHROPIC_API_KEY` variable. A photo `receipt.jpg` next to the script.

## The model: a picture as a mosaic

A model reads text in pieces — [tokens](../01-how-llms-work/basics.en.md). An image is cut the same way: into 28×28 pixel squares, and each square is one visual token. The model then processes them together with the text ones.

```mermaid
flowchart LR
  I["image"] --> P["28×28 patches"] --> V["visual tokens"]
  T["prompt text"] --> K["text tokens"]
  V --> M["model"]
  K --> M
  M --> A["text answer"]
```

## A request with an image

```python
import base64
import anthropic

client = anthropic.Anthropic()

with open("receipt.jpg", "rb") as file:
    data = base64.standard_b64encode(file.read()).decode()

message = client.messages.create(
    model="claude-opus-5-6",
    max_tokens=16000,
    messages=[{"role": "user", "content": [
        {"type": "image", "source": {"type": "base64", "media_type": "image/jpeg", "data": data}},
        {"type": "text", "text": "List the items and the total on this receipt."},
    ]}],
)
print(message.stop_reason, [b.text for b in message.content if b.type == "text"])
```

The answer depends on the photo and may differ every time, so it is not shown here. Walkthrough of the request:

- `content` is a list of blocks, not a string;
- `media_type` must match the file: `image/jpeg`, `image/png`, `image/gif` or `image/webp`; for an animation the first frame is used;
- the bytes are passed in base64. Instead you can give a URL or the `file_id` of a file uploaded through the Files API.

## What it costs

```python
import math


def visual_tokens(width: int, height: int) -> int:
    return math.ceil(width / 28) * math.ceil(height / 28)


for w, h in [(200, 200), (1000, 1000), (1920, 1080), (280, 28), (281, 29)]:
    print(f"{w}x{h}: {visual_tokens(w, h)}")
```

```text
200x200: 64
1000x1000: 1296
1920x1080: 2691
280x28: 10
281x29: 22
```

A partial square counts as a whole one: one extra pixel on each side turned 10 tokens into 22. The formula holds while the image is within the model's limit. A larger image is first downscaled keeping the aspect ratio:

| Resolution tier | Models | Long edge | Visual tokens |
|---|---|---|---|
| high | Claude 4.7 and later | up to 2576 px | up to 4784 |
| standard | the rest | up to 1568 px | up to 1568 |

A 3840×2160 picture becomes 2576×1449 and takes 4784 tokens on a high-tier model, and 1456×819 with 1560 tokens on a standard one.

## Limits

- An encoded image is up to 10 MB in the Claude API (5 MB on Amazon Bedrock).
- Up to 600 images per request (100 for models with a 200k window). With more than 20, a stricter side limit applies to each.
- The model may err on blurry, rotated and very small images (under 200 px), counts objects approximately and gives approximate coordinates.
- Claude does not name people from a photo.

## When to use

| Task | Fits | Alternative |
|---|---|---|
| fields from assorted receipts | multimodal model + [schema](../04-structured-output/basics.en.md) | OCR + templates if there is one format |
| text from millions of scans | expensive | specialized OCR |
| "what is wrong on this screenshot" | multimodal model | — |
| exact part dimensions | no | computer vision with calibration |

## Try it yourself

<details>
<summary>Halve each side of 2000×2000. How much cheaper does it get?</summary>

Roughly four times: tokens are proportional to the area. But compare after downscaling to the model's limit.

</details>

<details>
<summary>Remove the text block and leave only the picture.</summary>

The request is valid, but the model does not know what is wanted and will most likely describe the image.

</details>

## Beginner mistakes

- ❌ Sending a 12 MP photo when 1 MP is enough → ✅ downscale in advance.
- ❌ Cropping so that the context is gone → ✅ keep captions and headings.
- ❌ Trusting a total without checking → ✅ recompute the lines in code.

## Summary

- An image is a content block, priced by its area.
- The resolution limit depends on the model.
- An extraction result is checked by code.

**Next:** PDF, several images and sound — in [advanced theory](advanced.en.md).

## Related materials

- [Structured output](../04-structured-output/basics.en.md)

## Sources

- [Claude: Vision](https://platform.claude.com/docs/en/build-with-claude/vision)
