---
title: "Deserialization and XML"
lang: en
track: application-security
kind: module
doc: overview
slug: 08-deserialization-and-xml
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Deserialization and XML

🌐 [Русский](overview.ru.md) · **English**

## In short

Deserialization turns bytes into objects. Some formats let the bytes choose which code to call, and foreign data becomes code execution. XML adds dangers of its own: external entities read files. Use formats that carry data only and state the expected types explicitly.

## Key ideas

- `pickle` and `BinaryFormatter` must not be applied to foreign data.
- The program chooses the object type, not the input.
- In XML turn off DTD and external resources.
- Limit size and nesting depth.
- A signature proves the source but does not make a dangerous format safe against its author.

## Minimal example

```python
import pickle

class Payload:
    def __reduce__(self):
        return (print, ("code ran while loading",))

pickle.loads(pickle.dumps(Payload()))
```

```text
code ran while loading
```

## When to apply it and when not

- ✅ JSON, Protocol Buffers and similar formats with a defined schema.
- ❌ Formats that restore arbitrary types, for data from outside.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | unsafe formats, pickle, what to choose |
| [2. Advanced theory](advanced.en.md) | XXE, entity expansion, polymorphic JSON |
| [3. Expert theory](expert.en.md) | gadget chains, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 08-deserialization-and-xml level 5` |
| 6. Tests | not created yet — `/learn application-security 08-deserialization-and-xml level 6` |

## Related materials

- Prerequisites: [01 · Basics and threat modelling](../01-security-basics/overview.en.md), [02 · Injection](../02-injection/overview.en.md)
- Serialization: [.NET](../../../csharp/overview.en.md), [Python](../../../python/overview.en.md)
- Next step: [09 · Secrets and configuration](../09-secrets-and-configuration/overview.en.md)
- [Identity · SSO and federation](../../../identity/modules/09-sso-and-federation/overview.en.md)
