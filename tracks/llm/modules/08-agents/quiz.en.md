---
title: "Quiz: agents"
lang: en
track: llm
kind: module
doc: quiz
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-03
---

# Quiz: agents

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What determines the execution path in an agent?

- A) The network
- B) The model
- C) A fixed script
- D) The tokenizer

<details><summary>Answer</summary>

**B.** In a chain the path is fixed, in an agent the model picks.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What actions make up the agent loop?

- A) Only learn
- B) Only wait
- C) Decide, act, observe, repeat
- D) Only answer

<details><summary>Answer</summary>

**C.** The loop ends with `finish` or a limit.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Why a step trace?

- A) For speed
- B) For compression
- C) It is not needed
- D) To debug the agent's path

<details><summary>Answer</summary>

**D.** The example prints every step.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is an agent's working memory?

- A) The model's context
- B) The hard disk
- C) The API key
- D) The token vocabulary

<details><summary>Answer</summary>

**A.** When it grows, old parts are compressed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 When is an agent not needed?

- A) It is always needed
- B) When the steps are known in advance
- C) When there are many steps
- D) When tools are needed

<details><summary>Answer</summary>

**B.** A chain suffices.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 What is the "orchestrator and workers" pattern?

- A) One tool
- B) A cache
- C) The main model splits the task and hands it out
- D) Two API keys

<details><summary>Answer</summary>

**C.** Fits tasks with dynamic subtasks.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The price of multi-agent?

- A) Always fewer tokens
- B) There is no price
- C) Always faster
- D) More calls and harder debugging

<details><summary>Answer</summary>

**D.** Use it for real benefit.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to detect looping?

- A) Repeated actions with the same arguments
- B) By answer length
- C) By color
- D) Cannot be done

<details><summary>Answer</summary>

**A.** Add a stop.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What to evaluate in an agent besides the result?

- A) Nothing
- B) The trajectory: steps and tools
- C) Only the name
- D) Only the language

<details><summary>Answer</summary>

**B.** And repeat the runs.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What to pass between agents?

- A) API keys
- B) Nothing
- C) Short structured messages
- D) The whole context

<details><summary>Answer</summary>

**C.** Otherwise noise and costs grow.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Why does reliability fall with trajectory length?

- A) The model gets tired
- B) Tokens run out
- C) It is not true
- D) An early-step error distorts later ones

<details><summary>Answer</summary>

**D.** Errors cascade.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What does a memory summary lose?

- A) Details that did not make it into the summary
- B) Nothing
- C) Only names
- D) Only numbers

<details><summary>Answer</summary>

**A.** What is lost is unavailable to the model.
→ [Expert theory](expert.en.md)

</details>
