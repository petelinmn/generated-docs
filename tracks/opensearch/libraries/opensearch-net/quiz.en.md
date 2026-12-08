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
updated: 2026-12-08
---

# Quiz: OpenSearch.Client for .NET

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to check after a request when exceptions are off?

- A) Only `Documents`
- B) `IsValid`
- C) Nothing
- D) `GC.Collect`

<details><summary>Answer</summary>

**B.** Errors are not thrown.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which field does the `PublishedAt` property become?

- A) `published_at`
- B) `publishedat`
- C) `publishedAt`
- D) `PublishedAt`

<details><summary>Answer</summary>

**C.** camelCase by default.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How many documents does a search without `Size` return?

- A) All
- B) 100
- C) 0
- D) Up to 10

<details><summary>Answer</summary>

**D.** The server default.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which field type suits aggregating by author?

- A) `keyword`
- B) `text`
- C) `date`
- D) `binary`

<details><summary>Answer</summary>

**A.** Whole values are needed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `IsValid=false`, `Documents.Count=0`. What does it mean?

- A) This is normal
- B) The request failed
- C) Nothing matched
- D) The index is empty

<details><summary>Answer</summary>

**B.** Look at `ServerError`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 One bulk document is invalid. What about the rest?

- A) Written after a rollback
- B) Awaiting retry
- C) Written
- D) Cancelled

<details><summary>Answer</summary>

**C.** Bulk is not a transaction.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `BulkAll` retry with `BackOffRetries`?

- A) Mapping errors
- B) All documents
- C) Nothing
- D) Items rejected for overload

<details><summary>Answer</summary>

**D.** A 429 is temporary.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What continues a paged read?

- A) The last hit's `Sorts` values
- B) An unlimited page number
- C) The client's id
- D) A new index

<details><summary>Answer</summary>

**A.** `search_after`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 `ThrowExceptions` is on and you search a missing index. What happens?

- A) The index gets created
- B) A reply with `IsValid=false`, no exception
- C) `OpenSearchClientException`
- D) `NullReferenceException`

<details><summary>Answer</summary>

**B.** A 404 counts as a successful call.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does `DisableDirectStreaming` cost?

- A) TLS is off
- B) No retries
- C) Memory for buffers
- D) Data loss

<details><summary>Answer</summary>

**C.** Bodies are buffered.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is a callback always returning `true` dangerous?

- A) It slows requests
- B) It breaks bulk
- C) It changes the mapping
- D) It disables certificate validation

<details><summary>Answer</summary>

**D.** The server can be impersonated.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 When is `SniffingConnectionPool` wrong?

- A) Behind a load balancer
- B) In threaded code
- C) With bulk
- D) With async

<details><summary>Answer</summary>

**A.** Node addresses are unreachable.
→ [Expert theory](expert.en.md)

</details>
