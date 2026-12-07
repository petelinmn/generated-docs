---
title: "Quiz: A chatbot with history"
lang: en
track: llm
kind: recipe
doc: quiz
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# Quiz: A chatbot with history

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why did the bot "forget" the name?

- A) Temperature too low
- B) The history was not sent
- C) The model retrained
- D) The key expired

<details><summary>Answer</summary>

**B.** The model is stateless.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who sets `system`?

- A) The model
- B) The provider per request
- C) The application
- D) The user

<details><summary>Answer</summary>

**C.** It is the product's rules.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What grows every turn with full history?

- A) Model size
- B) Temperature
- C) Tool count
- D) Input tokens

<details><summary>Answer</summary>

**D.** The history is resent.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Why stream?

- A) To show the start sooner
- B) To pay less
- C) To store less
- D) To enlarge context

<details><summary>Answer</summary>

**A.** It improves perception.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What must trimming keep?

- A) Nothing
- B) The system prompt and the new question
- C) The oldest message
- D) All assistant replies

<details><summary>Answer</summary>

**B.** Without them the request loses meaning.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A client sent someone else's `session_id`. What protects?

- A) HTTPS
- B) A model instruction
- C) An owner check on the server
- D) A long id

<details><summary>Answer</summary>

**C.** A long id only makes guessing harder.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A summary "remembered" a wrong date. How to keep important facts better?

- A) Raise temperature
- B) Summarise three times
- C) Not at all
- D) In separate verifiable fields

<details><summary>Answer</summary>

**D.** A summary is a retelling.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Two questions from two tabs got mixed. The fix?

- A) Serialise turns per session
- B) Grow the thread pool
- C) Disable streaming
- D) Delete history

<details><summary>Answer</summary>

**A.** A lock or a version check.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The stream broke. What goes into the database?

- A) Store an empty assistant message
- B) Not an unfinished reply as a normal one
- C) Store as is unmarked
- D) Delete the session

<details><summary>Answer</summary>

**B.** Or mark it clearly as interrupted.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The budget uses `len(text) // 4`. Why is that bad for Russian?

- A) It is fine
- B) It breaks encoding
- C) It badly underestimates tokens
- D) Overestimates twofold

<details><summary>Answer</summary>

**C.** It depends on the tokenizer; measure.
→ [Expert theory](expert.en.md)

</details>
