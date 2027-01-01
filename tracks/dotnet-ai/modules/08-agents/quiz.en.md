---
title: "Quiz: 08 · Agents"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Agents

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an agent consist of?

- A) a model, instructions and tools
- B) a database and an index
- C) only a prompt
- D) several models

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How many agents are needed for a thousand customers?

- A) a thousand
- B) one, and a thousand sessions
- C) one per server and a shared session
- D) it depends on the model

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `RunAsync("…")` without a session. What about the history?

- A) shared by everyone
- B) there is none
- C) stored in a file
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does a saved session contain?

- A) an API key
- B) the messages of the dialog and the state of the providers
- C) the code of the tools
- D) the weights of the model

<details>
<summary>Answer</summary>


**B.** So it holds personal data. → [Basics](basics.en.md)


</details>

## 5. 🟢 When is an agent not needed?

<details>
<summary>Answer</summary>


When the steps are known in advance or one call of a model is enough: ordinary code is cheaper and more predictable. → [Basics](basics.en.md)


</details>

## 6. 🟡 Where does a context provider keep the customer's name?

- A) in its own field
- B) in the `StateBag` of the session
- C) in a static variable
- D) in the name of the agent

<details>
<summary>Answer</summary>


**B.** There is one provider for all sessions. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to forbid refunds over 50 reliably?

- A) write it in the instructions
- B) check it in middleware or in the tool itself
- C) ask the customer
- D) lower the temperature

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does the main agent see of an agent used as a tool?

- A) its whole history
- B) only the final answer
- C) its tools
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When to split an agent into several?

<details>
<summary>Answer</summary>


Too many tools, contradictory instructions or different permissions. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The browser sends the whole session. What is the risk?

- A) it is large
- B) the user can write invented tool results into the history
- C) the format will become outdated
- D) there is no risk

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What is the better way to check that it is time for `LoopAgent` to stop?

- A) the opinion of the same model
- B) a check of the result by code and a limit of repetitions
- C) the length of the answer
- D) the time of day

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 An agent reads letters, sees personal data and can send mail. What is dangerous?

- A) nothing
- B) the combination: foreign text can make it send the data
- C) only the mail
- D) the length of the history

<details>
<summary>Answer</summary>


**B.** At least one link is removed or approval is required. → [Expert](expert.en.md)


</details>
