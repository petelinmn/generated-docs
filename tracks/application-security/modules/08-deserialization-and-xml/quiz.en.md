---
title: "Quiz: deserialization and XML"
lang: en
track: application-security
kind: module
doc: quiz
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: deserialization and XML

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows which level a question comes from: 🟢 [basic theory](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which of these must not be applied to foreign data?

- A) `json.loads`
- B) `pickle.loads`
- C) `yaml.safe_load`
- D) parsing Protocol Buffers

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 2. 🟢 When does the function from `__reduce__` run?

<details><summary>Answer</summary>

During `pickle.loads`, before the program sees the object. → [Basic theory](basics.en.md)

</details>

## 3. 🟢 Who should choose the type of the restored object?

- A) the input data
- B) the program
- C) the client through a header
- D) DNS

<details><summary>Answer</summary>

**B.** → [Basic theory](basics.en.md)

</details>

## 4. 🟡 What is XXE?

<details><summary>Answer</summary>

An external entity in a DTD that inserts a file or the answer of an address. → [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Find the dangerous setting

```csharp
var s = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = new XmlUrlResolver() };
```

<details><summary>Answer</summary>

Both parts together: the DTD is parsed and external resources are loaded. → [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `System.Text.Json` do with an unknown `$type`?

- A) creates the type by name
- B) ignores it
- C) throws `JsonException`
- D) returns `null`

<details><summary>Answer</summary>

**C.** → [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which limits are needed while parsing? Choose all

- [ ] A) body size
- [ ] B) nesting depth
- [ ] C) entity expansion
- [ ] D) length of the program's class names

<details><summary>Answer</summary>

**A, B, C.** → [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which value remains for `{"a":1,"a":2}` in `json.loads`?

<details><summary>Answer</summary>

`2`, the last one. → [Expert theory](expert.en.md)

</details>

## 9. 🔴 What is a gadget chain?

<details><summary>Answer</summary>

A chain of existing classes that runs code on load. → [Expert theory](expert.en.md)

</details>

## 10. 🔴 Does HMAC make `pickle` safe?

<details><summary>Answer</summary>

Only while the key is secret and only a trusted side signs; a leaked key gives code execution. → [Expert theory](expert.en.md)

</details>

## 11. 🔴 What does the code print?

```python
import json
try: json.loads("[" * 100000)
except RecursionError: print("RecursionError")
```

<details><summary>Answer</summary>

```text
RecursionError
```

→ [Expert theory](expert.en.md)

</details>
