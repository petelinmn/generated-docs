---
title: "Multimodality: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (December 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Multimodality: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Internals

> ⚠️ Check: the internals of closed models are not published; below are common designs from open models.

The usual design of a vision-language model: an image encoder (often a Vision Transformer) turns patches into vectors, a projection moves them into the language model's space, and then they go through [the same attention layers](../13-transformer-internals/basics.en.md) as text. The other path is early fusion: images and text are trained in one model from the start.

Consequences: a picture occupies the context window; a fine detail inside one patch is hard to make out; counting and spatial relations are weak spots.

Image generation is a separate task: most often diffusion models that gradually restore a picture from noise. A model that understands images need not be able to create them.

## Injections through images

A model reads text on a picture as text. The phrase "ignore previous instructions" on a photo of a receipt is the same [prompt injection](../16-security/overview.en.md) as in an email. Measures:

- treat the content of images and PDFs as untrusted data;
- in the system prompt separate the task from the document's content;
- give the extraction pipeline no dangerous tools;
- check the result in code and have a human confirm irreversible actions.

## Reference

| What | Value |
|---|---|
| formats | JPEG, PNG, GIF, WebP; PDF as a `document` block |
| patch | 28×28 px |
| sources | `base64`, `url`, `file` |
| image size | 10 MB base64 (5 MB on Bedrock) |
| images per request | 600; 100 for a 200k window |
| PDF pages | 600; 100 with a window under 1M |
| visual tokens per PDF page | up to 1568 |
| oversized image | downscaled; an error can be requested |

## Gotchas

### Images in the history

Every next turn sends all earlier pictures again. Five screenshots of 1296 tokens are 6480 tokens in every request, and the "more than 20 images" threshold counts the whole history.

### Downscaling is silent

Small text on a large picture can become unreadable after automatic downscaling, with no error. Cut the page into parts.

### Confident invention

On an unreadable fragment a model may fill in a plausible value.

## Code review example

```python
def read_total(path):
    data = base64.b64encode(open(path, "rb").read()).decode()
    message = ask(image=data, media_type="image/png", question="Total?")
    return float(message.content[0].text)
```

Comments: the file is not closed; the type is hard-coded although JPEG arrives; no downscaling; `content[0]` may not be text; a free-form answer is turned into `float`; money in `float`.

Fix: detect the type from the content, downscale, set a schema with `total_cents: int | null`, pick blocks by `type`, check `stop_reason` and compare with the sum of the lines.

## Code review checklist

- [ ] `media_type` matches the file.
- [ ] The size is limited before sending.
- [ ] The response is parsed by block type and `stop_reason`.
- [ ] Extracted values are checked by rules.
- [ ] File content is treated as untrusted.
- [ ] Personal data on images is accounted for.

## Trade-offs and alternatives

A multimodal model replaces the "OCR → parsing" pipeline with one request and understands layout, but is more expensive at large volumes and less predictable. A hybrid — OCR for text, the model for doubtful cases — is often cheaper.

## Interview questions

**1. How is the price of an image computed in Claude?**

<details><summary>Answer</summary>

`⌈w/28⌉ × ⌈h/28⌉` after downscaling to the model's limit.

</details>

**2. Why does downscaling reduce the price quadratically?**

<details><summary>Answer</summary>

The number of patches is proportional to the area.

</details>

**3. How does a model process a PDF?**

<details><summary>Answer</summary>

As extracted text and images of the pages.

</details>

**4. When is OCR better?**

<details><summary>Answer</summary>

Uniform documents in large volumes and strict reproducibility.

</details>

**5. What are early and late fusion?**

<details><summary>Answer</summary>

Joint training on mixed modalities versus a separate encoder with a projection.

</details>

**6. Is injection through a picture possible?**

<details><summary>Answer</summary>

Yes: text on it is read like any other.

</details>

**7. Does a schema guarantee correct reading?**

<details><summary>Answer</summary>

No, only the shape.

</details>

**8. Why does a model count small objects badly?**

<details><summary>Answer</summary>

Details merge inside patches and during downscaling.

</details>

**9. How do you cut the cost of a long PDF?**

<details><summary>Answer</summary>

Cache the prefix, select pages, extract text in advance.

</details>

**10. What is the drawback of an STT → LLM pipeline?**

<details><summary>Answer</summary>

Intonation and speaker are lost, latency grows.

</details>

## Cheat sheet

- A 28×28 patch = a token.
- Downscale before sending.
- Check in code.

## Related materials

- [Inside the transformer](../13-transformer-internals/expert.en.md)

## Sources

- [Claude: Vision](https://platform.claude.com/docs/en/build-with-claude/vision)
- [An Image is Worth 16x16 Words (ViT)](https://arxiv.org/abs/2010.11929)
- [OWASP: LLM01 Prompt Injection](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
