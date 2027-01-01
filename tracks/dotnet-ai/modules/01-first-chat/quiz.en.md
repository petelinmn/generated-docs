---
title: "Quiz: 01 · The first chat"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The first chat

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The second question "And when?" got the answer "What do you mean?". Why?

- A) the model is broken
- B) there were no past messages in the request
- C) the temperature is low
- D) streaming is needed

<details>
<summary>Answer</summary>


**B.** The application passes the history. → [Basics](basics.en.md)


</details>

## 2. 🟢 With which role is a customer's question passed?

- A) `System`
- B) `User`
- C) `Assistant`
- D) `Tool`

<details>
<summary>Answer</summary>


**B.** `System` would give it the weight of the developer's rules. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does streaming give?

- A) a more exact response
- B) a lower price
- C) the text is visible as it appears
- D) the memory of a dialog

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What changes on moving from OpenAI to Ollama?

- A) all calls
- B) the creation of the client
- C) the roles of messages
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is there a fake client in the examples?

<details>
<summary>Answer</summary>


It is free, works without a network and gives the same answer at every run. The same technique is needed in tests. → [Basics](basics.en.md)


</details>

## 6. 🟡 `FinishReason == Length`. What happened?

- A) the response is finished
- B) the response was cut off by the token limit
- C) the question is too long
- D) a filter worked

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `Temperature = null` mean?

- A) zero
- B) the default value of the provider
- C) an error
- D) the maximum

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does a long dialog become more expensive?

- A) the model gets tired
- B) the whole history is paid for in every request
- C) the temperature grows
- D) because of streaming

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The customer closed the window during a response. What to do?

<details>
<summary>Answer</summary>


Cancel the request with a token: otherwise the response will be generated and paid for. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 `response.Text` is empty. Is it always an error?

- A) yes
- B) no, the response may contain only a tool call
- C) yes, repeat the request
- D) no, the text is always in `RawRepresentation`

<details>
<summary>Answer</summary>


**B.** Look at `Contents` and `FinishReason`. → [Expert](expert.en.md)


</details>

## 11. 🔴 Your own layer writes to a log, but for some requests there are no records. Why?

<details>
<summary>Answer</summary>


Only `GetResponseAsync` is overridden, and a part of the code uses streaming. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to use an option that `ChatOptions` does not have?

<details>
<summary>Answer</summary>


`AdditionalProperties` if the client understands it, or `RawRepresentationFactory` with the original object of the provider. → [Expert](expert.en.md)


</details>
