---
title: "05 · Representations: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Representations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Weights and ranges in Accept

`Accept: text/csv;q=0, */*` reads as "anything but CSV". For every offer of the server the most specific matching range is taken: `text/csv` is more precise than `text/*`, and that than `*/*`. `q=0` means "not acceptable".

## Compression and language

| Request | Response | What is negotiated |
|---|---|---|
| `Accept-Encoding: gzip, br` | `Content-Encoding: br` | compression; the content type does not change |
| `Accept-Language: ru, en;q=0.8` | `Content-Language: ru` | the language of texts |

Every such header that affects the response needs `Vary`. Codes and machine values are not translated: only text for a human is.

## The response envelope

| Option | Example | Trade-off |
|---|---|---|
| The resource as it is | `{"id": "1", ...}` | short |
| An envelope | `{"data": {...}, "meta": {...}}` | there is room for metadata |
| An array at the top level | `[...]` | fields cannot be added later without breaking |

Collections are safer returned as an object from the start: `{"items": [...]}`.

## Field selection and related objects

The parameters `?fields=id,total` and `?expand=customer` reduce the number of requests and the response size. They increase the number of variants that have to be tested and cached.

## Schema

The shape of representations is described in OpenAPI and JSON Schema. A description makes it possible to check responses in tests and generate clients — the topic of the module about the contract in the [roadmap](../../overview.en.md).

## Best practices

- Use strings, not numbers, for enumeration values.
- Warn clients that the set of values of an enumeration may grow.
- Always declare the encoding for text formats; for JSON it is UTF-8.
- Ignore or reject unknown request fields — by one rule for the whole API.

## Common mistakes

- ❌ Reusing the database model as a representation → ✅ a separate model: otherwise internal fields leak out.
- ❌ Changing the type of a field (`1` → `"1"`) → ✅ this is a breaking change.
- ❌ Forgetting `Vary` with negotiation → ✅ a cache will serve the wrong format.

## Related materials

- [API design](../../../system-design/modules/05-api-design/advanced.en.md)

## Sources

- [RFC 9110: Accept](https://www.rfc-editor.org/rfc/rfc9110.html#name-accept)
- [JSON Schema](https://json-schema.org/understanding-json-schema)
