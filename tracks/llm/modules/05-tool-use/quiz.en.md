---
title: "Quiz: tool use"
lang: en
track: llm
kind: module
doc: quiz
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Quiz: tool use

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who executes a tool?

- A) The provider always
- B) Your code
- C) The model itself
- D) The tokenizer

<details><summary>Answer</summary>

**B.** The model only returns a call request.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What in a tool description matters most for selection?

- A) The logo color
- B) The Python version
- C) A clear description of its purpose
- D) The name length

<details><summary>Answer</summary>

**C.** The model decides by the description when to call.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens after a tool executes?

- A) The loop ends
- B) The key changes
- C) The window resets
- D) The result is sent to the model as a new message

<details><summary>Answer</summary>

**D.** Then the model is called again.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What to do with a tool error?

- A) Return it to the model as a result
- B) Hide it
- C) Stop the program
- D) Re-run unchanged

<details><summary>Answer</summary>

**A.** The model can fix the arguments.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why a step limit?

- A) A smaller vocabulary
- B) Protection from an endless loop
- C) Speeding up the network
- D) A JSON requirement

<details><summary>Answer</summary>

**B.** The example stops at 3 steps.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why check arguments?

- A) The provider does it
- B) They are encrypted
- C) The model produces them under the influence of context data
- D) They are always right

<details><summary>Answer</summary>

**C.** Treat as user input.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What is dangerous in an internet tool result?

- A) Header size
- B) The page language
- C) Text color
- D) Embedded instructions (injection)

<details><summary>Answer</summary>

**D.** The result is untrusted data.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 Which actions does a human confirm?

- A) Irreversible: deletion, payment, sending
- B) Any read
- C) Only calculations
- D) None

<details><summary>Answer</summary>

**A.** It is insurance against error or injection.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is bad about a huge tool result?

- A) Nothing
- B) Takes window and costs tokens
- C) Breaks JSON
- D) Speeds up the model

<details><summary>Answer</summary>

**B.** Results should be shortened.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What are parallel calls?

- A) Two models
- B) A repeated request
- C) Several independent requests in one turn
- D) Two keys

<details><summary>Answer</summary>

**C.** They can be executed together.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 What makes the tool-use loop "stateless"?

- A) The server stores calls
- B) Tools store the dialogue
- C) The model remembers the session
- D) Each request resends the history with calls and results

<details><summary>Answer</summary>

**D.** That is how ordinary APIs work.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 How does tool use differ from structured output?

- A) The former requests an action and returns a result to the model, the latter sets the answer format
- B) Not at all
- C) The former is only for numbers
- D) The latter always executes code

<details><summary>Answer</summary>

**A.** The mechanisms are related, the goals differ.
→ [Expert theory](expert.en.md)

</details>
