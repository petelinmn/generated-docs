---
title: "Quiz: 04 · Pipeline and dependency injection"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Pipeline and dependency injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `AsBuilder().UseLogging().UseDistributedCache().Build()`. What is in the log on a cache hit?

- A) nothing
- B) the call is recorded: the log is outside
- C) an exception
- D) only the response of the model

<details>
<summary>Answer</summary>


**B.** The first layer added is the outermost. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is a layer?

- A) a class of the model
- B) an `IChatClient` wrapping another `IChatClient`
- C) an HTTP header
- D) a role of a message

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does a service of the application ask for in its constructor?

- A) the provider's client
- B) `IChatClient`
- C) `ChatClientBuilder`
- D) an API key

<details>
<summary>Answer</summary>


**B.** Then the provider and the layers change without editing the service. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `UseDistributedCache()` without parameters need?

- A) Redis
- B) a registered `IDistributedCache`
- C) a database
- D) nothing

<details>
<summary>Answer</summary>


**B.** Redis is only one of the implementations. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is the `Trace` level dangerous?

<details>
<summary>Answer</summary>


The full texts of messages get into the log, including personal data. → [Basics](basics.en.md)


</details>

## 6. 🟡 The assistant shows an old stock of tea. Where to look?

- A) in the description of the tool
- B) the cache is outside the tool calls
- C) the temperature is low
- D) there are no retries

<details>
<summary>Answer</summary>


**B.** The ready answer was remembered together with the stock. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which errors are worth repeating? (several are right)

- A) 429
- B) 400
- C) 503
- D) 401

<details>
<summary>Answer</summary>


**A, C.** A retry will not fix a wrong request or a wrong key. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does a pause need a random addition?

- A) for security
- B) so that clients do not repeat the request at the same time
- C) to reset the cache
- D) for the log

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why can a stream not be repeated from the middle?

<details>
<summary>Answer</summary>


The customer already sees the beginning, and the new response will be different. Repeat before the first piece or start anew. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A question is asked with an ordinary call, then with streaming. The cache is on. How many calls of the model?

- A) 1
- B) 2
- C) 0
- D) it depends on the length

<details>
<summary>Answer</summary>


**B.** Streaming has a separate key. → [Expert](expert.en.md)


</details>

## 11. 🔴 A layer appends a system message to the passed `List`. What happens with three attempts of an outer layer?

- A) one message
- B) three identical messages
- C) an exception
- D) the message disappears

<details>
<summary>Answer</summary>


**B.** The passed list is not changed; a new one is created. → [Expert](expert.en.md)


</details>

## 12. 🔴 The standard HTTP resilience handler cuts long responses off. Why?

- A) little memory
- B) the limit of one attempt is 10 seconds
- C) too many retries
- D) there is no `ActivitySource`

<details>
<summary>Answer</summary>


**B.** The limit is increased for the model's client. → [Expert](expert.en.md)


</details>
