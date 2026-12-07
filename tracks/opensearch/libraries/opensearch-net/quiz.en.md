---
title: "Quiz: OpenSearch.Client for .NET"
lang: en
track: opensearch
kind: library
doc: quiz
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: OpenSearch.Client for .NET

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which field does the `PublishedAt` property become?

- A) `publishedat`
- B) `publishedAt`
- C) `PublishedAt`
- D) `published_at`

<details><summary>Answer</summary>

**B.** camelCase by default.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How many documents does a search without `Size` return?

- A) 100
- B) 0
- C) Up to 10
- D) All

<details><summary>Answer</summary>

**C.** The server default.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which field type suits aggregating by author?

- A) `text`
- B) `date`
- C) `binary`
- D) `keyword`

<details><summary>Answer</summary>

**D.** Whole values are needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `IsValid=false`, `Documents.Count=0`. What does it mean?

- A) The request failed
- B) Nothing matched
- C) The index is empty
- D) This is normal

<details><summary>Answer</summary>

**A.** Look at `ServerError`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 One bulk document is invalid. What about the rest?

- A) Awaiting retry
- B) Written
- C) Cancelled
- D) Written after a rollback

<details><summary>Answer</summary>

**B.** Bulk is not a transaction.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `BulkAll` retry with `BackOffRetries`?

- A) All documents
- B) Nothing
- C) Items rejected for overload
- D) Mapping errors

<details><summary>Answer</summary>

**C.** A 429 is temporary.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What continues a paged read?

- A) An unlimited page number
- B) The client's id
- C) A new index
- D) The last hit's `Sorts` values

<details><summary>Answer</summary>

**D.** `search_after`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `ThrowExceptions` is on and you search a missing index. What happens?

- A) A reply with `IsValid=false`, no exception
- B) `OpenSearchClientException`
- C) `NullReferenceException`
- D) The index gets created

<details><summary>Answer</summary>

**A.** A 404 counts as a successful call.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `DisableDirectStreaming` cost?

- A) No retries
- B) Memory for buffers
- C) Data loss
- D) TLS is off

<details><summary>Answer</summary>

**B.** Bodies are buffered.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is a callback always returning `true` dangerous?

- A) It breaks bulk
- B) It changes the mapping
- C) It disables certificate validation
- D) It slows requests

<details><summary>Answer</summary>

**C.** The server can be impersonated.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 When is `SniffingConnectionPool` wrong?

- A) In threaded code
- B) With bulk
- C) With async
- D) Behind a load balancer

<details><summary>Answer</summary>

**D.** Node addresses are unreachable.
→ [Expert theory](expert.en.md)

</details>
