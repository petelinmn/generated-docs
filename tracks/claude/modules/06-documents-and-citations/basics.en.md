---
title: "Working with documents and citations: basics"
lang: en
track: claude
kind: module
doc: basics
slug: 06-documents-and-citations
part: 1
tags: [claude, pdf, vision, images, citations, files-api, document-block, base64]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Working with documents and citations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md) · **Time:** ~1.5 h

## What this module is about

Real data rarely arrives as clean text: contracts, reports, screenshots, invoices. The blocks `document` and `image` pass them to the model directly and citations allow getting an answer where each fact has an indication of where it was taken from. The module analyzes the document block and its sources, PDF limits, images, the Files API and citations; the through scenario in Python builds request blocks, checks rules (the document before the question, citations enabled on all documents) and checks each citation against the source text. It builds on [module 02](../02-messages-api/basics.en.md) (`content` as a list of blocks), [module 03](../03-prompt-engineering/basics.en.md) (documents before the question) and [module 05](../05-prompt-caching/basics.en.md) (a big document is convenient to cache).

By the end of the module the reader can:

- pass a PDF, text and an image as request blocks;
- enable citations and read blocks with `citations`;
- check that a citation is really in the source;
- name the limitations: text can be cited but images cannot.

## How the code was checked

There was no API key during preparation, so the code was run against a **local mock server** (as in [module 02](../02-messages-api/basics.en.md)): it accepts requests from the `anthropic` 2.13.0 SDK, saves the body and returns predefined replies (including ones with citations) and a file object for an upload. What was checked are the request shapes and the parsing of replies; **the replies of real models, the actual processing of PDFs and images and the accuracy of citations were not checked**. The limits and rules come from the documentation pages "PDF support", "Vision", "Citations" and "Files API"; part of the first three pages was read in an abridged summary (marked below).

## Why it matters

Real data rarely arrives as clean text: contracts, reports, screenshots, invoices. The `document` and `image` blocks let you pass them to the model directly, and citations let you get an answer that says **where** each fact comes from.

## The document block and sources

A PDF is passed in a `document` block. It has three kinds of source (`source`):

| Source | Form |
|---|---|
| base64 | `{"type": "base64", "media_type": "application/pdf", "data": "<base64>"}` |
| URL | `{"type": "url", "url": "https://…"}` |
| Files API | `{"type": "file", "file_id": "…"}` |

```python
import base64
pdf = base64.standard_b64encode(open("report.pdf", "rb").read()).decode()
content = [
    {"type": "document", "source": {"type": "base64", "media_type": "application/pdf", "data": pdf}},
    {"type": "text", "text": "Summarize this document."},
]
client.messages.create(model="claude-opus-5-5", max_tokens=1024, messages=[{"role": "user", "content": content}])
```

In the experiment the request body had the blocks `['document', 'text']` with a `base64` source and the `media_type` `application/pdf`; the base64 string has **no** line breaks (as it should be: `standard_b64encode` adds none). For a URL and a `file_id` the sources in the request were `{'type': 'url', 'url': '…'}` and `{'type': 'file', 'file_id': 'file_011mock'}`.

**Rules:**

- **the document goes before the text** of the question (the documentation's recommendation);
- the PDF must be an ordinary one: no password or encryption;
- platforms differ: on Amazon Bedrock and Google Cloud (Google managed) only base64 is available.

## PDF limits

| Limit | Value |
|---|---|
| Request size | 128 MB (Claude API) |
| Pages per request | 600; 100 for requests with a context window under 1M tokens |
| Format | a standard PDF without a password |

The limits apply to the **whole** request, including other content. Dense PDFs may exhaust the context window before the page limit. Every page is processed both as text (usually **1500–3000 tokens** depending on density) and as an image (up to 1568 visual tokens); there is no separate charge for a PDF. Plain text documents (`text/plain`, for example `.txt`, `.csv`, `.md`) can also be passed in a `document` block; the formats `.xlsx` and `.docx` are not supported in `document`.

## Images

The `image` block accepts `image/jpeg`, `image/png`, `image/gif`, `image/webp` (an animated GIF — only the first frame) and the same three kinds of source.

```python
content = [
    {"type": "text", "text": "Image 1:"},
    {"type": "image", "source": {"type": "base64", "media_type": "image/png", "data": png}},
    {"type": "text", "text": "Image 2:"},
    {"type": "image", "source": {"type": "url", "url": "https://example.com/b.jpg"}},
    {"type": "text", "text": "How are they different?"},
]
```

In the experiment the request went out with the blocks `['text', 'image', 'text', 'image', 'text']`.

- Label several images with text (`Image 1:`) so you can refer to them later.
- It is better when images come **before** the text of the question.
- Limits: up to 10 MB per image (5 MB on Bedrock), up to 100 images per request for models with a 200K context and up to 600 for the others; a maximum of 8000×8000 pixels. When there are more than 20 images in a request, stricter size limits apply.

> ⚠️ Verify: the resolution tiers (a long side of 1568 or 2576 pixels) and the resizing rules come from an abridged summary of the "Vision" page; check it before use.

## The Files API

If one file is used many times, upload it and refer to it by `file_id`: there is no need to resend base64 in every request.

```python
f = client.files.upload(file=pathlib.Path("report.pdf"))
print(f.id, f.filename, f.mime_type, f.downloadable, f.expires_at)
```

```text
file_011mock report.pdf application/pdf False None
```

In the experiment the SDK sent a multipart request `POST /v1/files` with a file name, and the mock returned a file object (the values are the mock's reply). The response fields: `id`, `type`, `filename`, `mime_type`, `size_bytes`, `created_at`, `downloadable`, `expires_at`. For uploaded files `downloadable` is `false`; no lifetime is set by default (`expires_at` is `null`). Uploading, listing, metadata and deleting are free; a file's content in a message is billed as input tokens. Details are in the [expert theory](expert.en.md#the-files-api).

## Citations

To get references to the source, enable citations on the **document**: `"citations": {"enabled": true}`. The optional `title` and `context` stand next to it (`context` is passed to the model but is not cited):

```python
doc = {"type": "document",
       "source": {"type": "text", "media_type": "text/plain", "data": "The grass is green. The sky is blue."},
       "title": "My Document", "citations": {"enabled": True}}
r = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
    messages=[{"role": "user", "content": [doc, {"type": "text", "text": "What color is the grass and sky?"}]}])
```

In the experiment the request body had `"citations": {"enabled": true}` on the document. The reply is a **list of `text` blocks**: ordinary parts and parts with a `citations` array. Let us join the text with marks:

```python
out = []
for b in r.content:
    if b.type == "text":
        out.append(b.text + "".join(f" [{c.document_title}: {c.start_char_index}-{c.end_char_index}]" for c in (b.citations or [])))
print("".join(out))
print([(b.citations[0].type, b.citations[0].cited_text) for b in r.content if b.citations])
```

```text
According to the document, the grass is green [My Document: 0-20] and the sky is blue [My Document: 20-36].
[('char_location', 'The grass is green. '), ('char_location', 'The sky is blue.')]
```

(The reply was returned by the mock to check the parsing.) A citation holds `cited_text` (a verbatim fragment), `document_index` (the document's number, from zero, across all documents of the request), `document_title` and a location: for text `start_char_index` and `end_char_index` (from zero, the end exclusive).

> Citations must be enabled on **all** documents of a request or on none; text can be cited but images cannot (a scan without a text layer cannot be cited).

## Beginner mistakes

- ❌ The question before the document → ✅ the document or image, then the text.
- ❌ Base64 on every turn of a long conversation → ✅ `file_id`.
- ❌ A base64 string with line breaks → ✅ `base64.standard_b64encode`.
- ❌ Reading only `content[0].text` in a reply with citations → ✅ iterate the blocks.
- ❌ Enabling citations on only some documents → ✅ on all or none.
- ❌ Expecting citations together with `output_config.format` → ✅ incompatible (400).
- ❌ Excel or Word in `document` → ✅ convert to text or PDF.

## An analogy: an essay with page references

A good essay supports each statement with a reference "p. 3, lines 5–8". The reader can open the original and check. But a reference may also be invented so a conscientious reviewer opens the primary source and checks the quotation verbatim. A scan without a text layer cannot be quoted: there is nothing to refer to.

```mermaid
flowchart LR
  D[document blocks: citations enabled] --> Q[question text last]
  Q --> M[model]
  M --> R[text blocks with citations]
  R --> V{cited_text == source[start:end]?}
  V -->|yes| OK[show with marks]
  V -->|no| X[reject: forged citation]
```

## A scenario: request blocks and checking citations

`text_doc` and `pdf_doc` create `document` blocks with a text and a base64 source, `build_content` puts documents before the question and demands identical citation settings. `render` joins the text blocks of the answer, adds marks `[title: start-end]` and checks each citation against the source text by character indexes. The model's answer is a prepared dictionary, the format is taken from this module. The script `cites.py` uses only the standard library (Python 3.13):

```python
import base64

def text_doc(data, title, citations=True):
    return {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": data},
            "title": title, "citations": {"enabled": citations}}

def pdf_doc(raw: bytes):
    # standard_b64encode adds no line breaks, as the API expects
    return {"type": "document", "source": {"type": "base64", "media_type": "application/pdf",
                                           "data": base64.standard_b64encode(raw).decode()}}

def build_content(docs, question):
    kinds = {d.get("citations", {}).get("enabled", False) for d in docs}
    if len(kinds) > 1:
        raise ValueError("citations must be enabled on all documents or on none")
    return [*docs, {"type": "text", "text": question}]          # documents BEFORE the question

def render(blocks, docs):
    """Join text blocks and append [title: start-end]; verify each citation against the source."""
    out = []
    for b in blocks:
        if b["type"] != "text":
            continue
        marks = []
        for c in b.get("citations", []):
            source = docs[c["document_index"]]["source"]["data"]
            if source[c["start_char_index"]:c["end_char_index"]] != c["cited_text"]:
                raise ValueError(f"citation does not match the source: {c['cited_text']!r}")
            marks.append(f" [{docs[c['document_index']]['title']}: {c['start_char_index']}-{c['end_char_index']}]")
        out.append(b["text"] + "".join(marks))
    return "".join(out)

doc = text_doc("The grass is green. The sky is blue.", "My Document")
content = build_content([doc], "What color is the grass and sky?")
print("block types:", [b["type"] for b in content])
reply = [
    {"type": "text", "text": "According to the document, the grass is green", "citations": [
        {"type": "char_location", "cited_text": "The grass is green. ", "document_index": 0, "start_char_index": 0, "end_char_index": 20}]},
    {"type": "text", "text": " and the sky is blue", "citations": [
        {"type": "char_location", "cited_text": "The sky is blue.", "document_index": 0, "start_char_index": 20, "end_char_index": 36}]},
    {"type": "text", "text": "."},
]
print(render(reply, [doc]))
forged = [{"type": "text", "text": "The sky is red", "citations": [
    {"type": "char_location", "cited_text": "The sky is red.", "document_index": 0, "start_char_index": 20, "end_char_index": 36}]}]
try: render(forged, [doc])
except ValueError as e: print("rejected:", e)
try: build_content([doc, text_doc("x", "Other", citations=False)], "q")
except ValueError as e: print("rejected:", e)
print("pdf source keys:", sorted(pdf_doc(b"%PDF-1.4 demo")["source"]), "| newline in base64:", "\n" in pdf_doc(b"x" * 200)["source"]["data"])
```

```text
block types: ['document', 'text']
According to the document, the grass is green [My Document: 0-20] and the sky is blue [My Document: 20-36].
rejected: citation does not match the source: 'The sky is red.'
rejected: citations must be enabled on all documents or on none
pdf source keys: ['data', 'media_type', 'type'] | newline in base64: False
```

### Walkthrough

- The request: blocks go in the order `document`, then `text` — the document before the question. For a PDF the `base64` source contains `type`, `media_type` and `data` and the string has no line breaks as the API requires (`newline in base64: False`).
- The answer is assembled from three blocks: two with `citations` and one without. The marks `[My Document: 0-20]` and `[My Document: 20-36]` show character ranges (the end is exclusive) and the check `source[start:end] == cited_text` confirmed both citations.
- Protection: the "citation" `The sky is red.` at the same indexes did not match the source so `render` rejected it; mixing documents with enabled and disabled citations was rejected too. Checking citations does not replace quality evaluation but catches an obvious forgery.

## When to use what

| Document source | Suits | Does not suit, better |
|---|---|---|
| base64 | a small file at the client, all platforms | big files that must be reused: the Files API |
| URL | the file is available at an open address | a closed or temporary file |
| the Files API | one file in several requests | a one-off request with a small file |
| a text source | text already extracted | scans: image processing or OCR is needed |

Comparison: citations check the origin of a fragment and not the truth of a conclusion from it. For search in a big corpus instead of passing all documents retrieval and ranking are used ([RAG in the LLM track](../../../llm/modules/07-rag/basics.en.md)). If a document is used often it is cached ([module 05](../05-prompt-caching/basics.en.md)).

## Try it yourself

1. Change `end_char_index` of the second citation in the answer to 30. What will `render` say?
2. Pass two documents one of which has `citations: false`. What happens?
3. Can an image be cited?

<details>
<summary>Answers</summary>

1. An error: the slice `source[20:30]` does not equal `cited_text` so the citation is not confirmed by the source.
2. `ValueError`: citations are enabled on all documents of a request or on none.
3. No: text can be cited; an image or a scan without a text layer cannot be cited and text is extracted for them separately.

</details>

## Summary

- Documents and images are passed as blocks `document` and `image`; the document is put before the question.
- The source is base64, a URL or the Files API; PDF limits apply to the whole request.
- Citations are enabled on all documents: the answer comes in blocks with `citations`.
- A citation is checked against the source by indexes; images cannot be cited.

**Next:** the model answers by documents; how to give it the ability to call functions and get external data is in the module [Tool use](../07-tool-use/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — kinds of documents and citations, cost, caching, streaming
- Earlier: [05 · Prompt caching](../05-prompt-caching/basics.en.md), [02 · Messages API](../02-messages-api/basics.en.md)
- Parallels: [LLM](../../../llm/overview.en.md)

## Sources

- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Vision](https://platform.claude.com/docs/en/build-with-claude/vision)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Files API](https://platform.claude.com/docs/en/build-with-claude/files)
