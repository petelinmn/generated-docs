---
title: "Quiz: 09 · Workflows of several agents"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 09-workflows
part: 2
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Workflows of several agents

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who sets the order of steps in a workflow?

- A) the model
- B) a graph written by the programmer
- C) the customer
- D) the database

<details>
<summary>Answer</summary>


**B.** The model works inside a step. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `RequestPort` do?

- A) opens a network port
- B) stops the workflow until an answer from outside
- C) calls the model
- D) ends the workflow

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A message fits no condition. What will happen?

- A) an exception at once
- B) it will go nowhere, there will be no output
- C) it will go along the first edge
- D) it will be repeated

<details>
<summary>Answer</summary>


**B.** That is why a default branch is needed. → [Basics](basics.en.md)


</details>

## 4. 🟢 What happens to the thread while a workflow waits for an employee?

- A) it is occupied
- B) it is free: the state is stored, there is no work
- C) it spins in a loop
- D) it has finished with an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 When is a workflow not needed?

<details>
<summary>Answer</summary>


When there are few calls, no pauses and a restart is not a problem: an `async` method is enough. → [Basics](basics.en.md)


</details>

## 6. 🟡 The server was restarted while a request was waiting. What is needed to continue?

- A) nothing
- B) the same graph, the store and the `CheckpointInfo`
- C) a new run from the beginning
- D) the history of the chat

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Two independent requests to a model take 3 seconds each. How to fit into 3?

- A) with a chain
- B) with a fan-out and a barrier
- C) impossible
- D) with a group chat

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 After the topic is chosen a specialist must talk to the customer. Which pattern?

- A) parallel
- B) a handoff
- C) a chain
- D) an agent as a tool

<details>
<summary>Answer</summary>


**B.** An agent as a tool would return the answer to the dispatcher. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why must a payment in a step be idempotent?

<details>
<summary>Answer</summary>


After a failure the whole superstep is repeated, and without a key the money will be sent twice. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A step threw an exception. What will `RunAsync` do?

- A) throw it
- B) return a run with an error event
- C) repeat the step
- D) hang

<details>
<summary>Answer</summary>


**B.** Error events are checked explicitly. → [Expert](expert.en.md)


</details>

## 11. 🔴 A superstep has three steps: 1, 1 and 10 seconds. When will the next superstep begin?

- A) in 1 s
- B) in 10 s
- C) in 12 s
- D) at once

<details>
<summary>Answer</summary>


**B.** A superstep waits for the slowest. → [Expert](expert.en.md)


</details>

## 12. 🔴 A graph with an ordinary class step is run a second time. What will happen?

- A) it will work as the first time
- B) an exception: the step cannot reset its state
- C) a compilation error
- D) the fields of the step will be cleared by themselves

<details>
<summary>Answer</summary>


**B.** The graph is built anew, or `IResettableExecutor` is implemented. → [Expert](expert.en.md)


</details>
