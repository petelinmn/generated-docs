---
title: "05 · Representations: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Representations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

Negotiation in RFC 9110 is **proactive** (the server chooses by the `Accept-*` headers) or **reactive** (the server offers variants, the client chooses). APIs almost always use the first. The standard leaves the server free: with no suitable format it may answer `406` or return a default format.

Custom types are named with a structure suffix: `application/problem+json`, `application/merge-patch+json`. The `vnd.` prefix marks a vendor-specific type: `application/vnd.shop.order+json`.

## Reference

| Type | Purpose |
|---|---|
| `application/json` | an ordinary representation |
| `application/problem+json` | an error |
| `application/merge-patch+json`, `application/json-patch+json` | `PATCH` bodies |
| `application/x-www-form-urlencoded`, `multipart/form-data` | forms and files |
| `application/x-ndjson` | a stream of objects, one per line; not registered with IANA |
| `text/event-stream` | a stream of server events |

| JSON type | Subtlety |
|---|---|
| number | no `NaN` and `Infinity`; precision is set by the recipient |
| string | Unicode only; binary data as base64 |
| object | names should be unique (SHOULD) |
| — | there are no dates, sets or money |

## Gotchas

### Python writes NaN

```python
import json

print(json.dumps(float("nan")))
```

```text
NaN
```

This is not JSON, and a strict parser on the other side will reject the whole document. `json.dumps(value, allow_nan=False)` helps: it raises an exception.

### Duplicate keys

```python
print(json.loads('{"a":1,"a":2}'))
```

```text
{'a': 2}
```

RFC 8259 does not define the behaviour. If a gateway reads the first value and the application the last, a check can be bypassed.

### undefined disappears

```javascript
console.log(JSON.stringify({x: undefined, y: null, d: new Date(Date.UTC(2026, 11, 31, 9, 30))}));
```

```text
{"y":null,"d":"2026-12-31T09:30:00.000Z"}
```

The field `x` vanished, and the date became a string with milliseconds. `JSON.parse` will not turn it back into a date.

### An integer in Python and in the browser

Python reads `9007199254740993` exactly, while `float()` of it gives `9007199254740992.0`. Tests in Python will not find a bug the browser will see.

## Code review checklist

- [ ] Identifiers and large integers are strings.
- [ ] Money without binary fractions and with a currency.
- [ ] Time with a zone, a date without time separately.
- [ ] Enumerations are strings, a client survives a new value.
- [ ] `Vary` lists the headers the response was chosen by.
- [ ] No extra model fields leak out.
- [ ] The serializer does not let `NaN` through.

## Trade-offs and alternatives

JSON is convenient and imprecise about types: everything except numbers, strings and booleans is an agreement that has to be described. Binary formats with a schema remove some agreements and are harder to read when debugging. Several representations are convenient for clients and multiply tests.

## Interview questions

**1. How does Accept differ from Content-Type?**

<details><summary>Answer</summary>

`Accept` is what the client is ready to receive; `Content-Type` is the format of the body being sent.

</details>

**2. When 406 and when 415?**

<details><summary>Answer</summary>

`406` — cannot return in the requested format, `415` — do not accept the one sent.

</details>

**3. How to send money?**

<details><summary>Answer</summary>

As an integer in minor units or a decimal string, with a currency code.

</details>

**4. Why an identifier as a string?**

<details><summary>Answer</summary>

So that a client with double-precision numbers does not distort it; the identifier also stays opaque.

</details>

**5. What does q=0 mean?**

<details><summary>Answer</summary>

The format is not acceptable.

</details>

**6. null or an absent field?**

<details><summary>Answer</summary>

Different things, especially in Merge Patch; a rule is chosen and described.

</details>

**7. How to write a point in time?**

<details><summary>Answer</summary>

RFC 3339 with a zone, usually UTC.

</details>

**8. Trick question: is a compressed response a different representation?**

<details><summary>Answer</summary>

`Content-Encoding` changes the bytes of a representation, so a cache needs `Vary: Accept-Encoding`, and strong `ETag`s of the compressed and uncompressed ones differ.

</details>

**9. What is wrong with an array at the top level?**

<details><summary>Answer</summary>

Metadata cannot be added to it without a breaking change.

</details>

**10. Is 406 mandatory?**

<details><summary>Answer</summary>

No: the server may return a default format.

</details>

## Cheat sheet

```text
id        "9007199254740993"
money     {"amount": "1290.00", "currency": "RUB"}
instant   "2026-12-31T09:30:00Z"
date      "2026-12-31"
empty     [] for collections, null for a missing value
```

## Related materials

- [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)

## Sources

- [RFC 8259: JSON](https://www.rfc-editor.org/rfc/rfc8259.html)
- [RFC 9110: content negotiation](https://www.rfc-editor.org/rfc/rfc9110.html#name-content-negotiation)
- [MDN: Number.MAX_SAFE_INTEGER](https://developer.mozilla.org/docs/Web/JavaScript/Reference/Global_Objects/Number/MAX_SAFE_INTEGER)
