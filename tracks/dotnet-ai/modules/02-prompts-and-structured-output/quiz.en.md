---
title: "Quiz: 02 · Prompts and structured output"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 02-prompts-and-structured-output
part: 1
tags: [dotnet, llm, prompt-engineering, structured-output, json-schema]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Prompts and structured output

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do the rules "answer briefly and in the customer's language" belong?

- A) in every question of the customer
- B) in the system message
- C) in the schema of the response
- D) in the name of the model

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A letter may have no order number. Which type of the field to choose?

- A) `int`
- B) `int?` with a description
- C) `string` with the value "unknown"
- D) the field is not needed

<details>
<summary>Answer</summary>


**B.** `int` would force the model to make a number up. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `GetResponseAsync<Ticket>` do? (several are right)

- A) builds a schema from the type
- B) passes the schema with the request
- C) checks that the order exists
- D) parses the JSON into an object

<details>
<summary>Answer</summary>


**A, B, D.** The meaning of the values is checked by the code of the application. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does an enumeration instead of `string` give for the topic?

- A) it speeds the response up
- B) the model chooses from a known set
- C) the topic is always determined correctly
- D) the model translates the topic into Russian

<details>
<summary>Answer</summary>


**B.** The choice may still be wrong. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is the letter put into the `<letter>` tags?

<details>
<summary>Answer</summary>


So that the model can tell data from rules. This reduces the risk but does not protect completely. → [Basics](basics.en.md)


</details>

## 6. 🟡 The model returned a rating of 11 out of 5. What to do?

- A) cut it to 5
- B) return the error to the model and ask to correct it, with a limit of attempts
- C) repeat endlessly
- D) save as is

<details>
<summary>Answer</summary>


**B.** Cutting would hide the misunderstanding. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where is the field `Reason` more useful?

- A) after the decision
- B) before the decision
- C) it does not matter
- D) in the system message

<details>
<summary>Answer</summary>


**B.** The model generates the fields in order. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The JSON breaks off in the middle. The first reason?

- A) a wrong schema
- B) `MaxOutputTokens` is small
- C) there is no `Description`
- D) too few examples

<details>
<summary>Answer</summary>


**B.** `FinishReason` will be `Length`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What are examples in a prompt good for?

<details>
<summary>Answer</summary>


They show the format and the boundaries between variants more precisely than explanations. They are passed as pairs of messages. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The response is `{"stars":5}`, the type `Review(int Stars, string Text)`, default settings. The result?

- A) an exception
- B) `TryGetResult` returns `false`
- C) an object where `Text` is `null`
- D) `Text` is an empty string

<details>
<summary>Answer</summary>


**C.** Strictness is turned on by the settings of the serializer. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why did `GetResponseAsync<string[]>` not parse `["green"]`?

- A) arrays are not supported
- B) the library expects an object with the field `data`
- C) `List<string>` is needed
- D) there is no `Description`

<details>
<summary>Answer</summary>


**B.** Providers need an object at the top level. → [Expert](expert.en.md)


</details>

## 12. 🔴 What does constrained generation guarantee?

- A) truthfulness
- B) the form of a complete response
- C) the same response to the same question
- D) a low price

<details>
<summary>Answer</summary>


**B.** And only if the response is not cut off and the model has not refused. → [Expert](expert.en.md)


</details>
