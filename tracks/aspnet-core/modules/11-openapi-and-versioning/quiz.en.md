---
title: "Quiz: OpenAPI and versioning"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: OpenAPI and versioning

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 At which path is the document served by default?

<details><summary>Answer</summary>

`/openapi/v1.json`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `WithName` set?

<details><summary>Answer</summary>

`operationId`. → [Basics](basics.en.md)

</details>

## 3. 🟢 Is Swagger UI part of `Microsoft.AspNetCore.OpenApi`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟡 Which response codes will the document see for `Results<Ok<string>, NotFound>`?

<details><summary>Answer</summary>

200 and 404. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What breaks clients?

- A) a new optional field in a response
- B) renaming a field
- C) a new endpoint

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
app.MapGet("/report", () => (object)BuildReport());
```

<details><summary>Answer</summary>

The `object` type gives no schema: the client does not know the response format. → [Basics](basics.en.md)

</details>

## 7. 🟡 How do you change the document title?

<details><summary>Answer</summary>

With a document transformer. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 The simplest way to version without packages?

<details><summary>Answer</summary>

The `/v1`, `/v2` groups. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `[Obsolete]` on a handler do in .NET 11?

<details><summary>Answer</summary>

Marks the operation `deprecated`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Is an endpoint with `ExcludeFromDescription` accessible?

<details><summary>Answer</summary>

Yes. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why do JSON settings affect the document?

<details><summary>Answer</summary>

The schemas are built through `System.Text.Json`. → [Expert](expert.en.md)

</details>
