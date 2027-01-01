---
title: "Quiz: 07 · MCP servers and clients"
lang: en
track: dotnet-ai
kind: module
doc: quiz
slug: 07-mcp
part: 2
tags: [dotnet, llm, mcp, tool-calling, authorization]
versions: ".NET 11; ModelContextProtocol 2.5; MCP 2026-07-28"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · MCP servers and clients

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does MCP give?

- A) a new language model
- B) a common way to connect tools to applications with a model
- C) a replacement for HTTP
- D) a vector database

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A stdio server writes its log to the standard output. What is the trouble?

- A) the log is slow
- B) the output is taken by the protocol
- C) there are no permissions
- D) none

<details>
<summary>Answer</summary>


**B.** The log is sent to the error stream. → [Basics](basics.en.md)


</details>

## 3. 🟢 Who decides to call a tool, and who to read a resource?

- A) both the model
- B) a tool the model, a resource the application
- C) both the server
- D) a tool the user, a resource the model

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why are the tools of a server immediately suitable for `IChatClient`?

- A) they have the same names
- B) `McpClientTool` inherits `AIFunction`
- C) the model rewrites them
- D) they are not suitable

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 One tool for one application. Is MCP needed?

<details>
<summary>Answer</summary>


No: an in-process `AIFunction` is simpler and faster. MCP is justified when there are several consumers. → [Basics](basics.en.md)


</details>

## 6. 🟡 A tool has to return the customer's orders. Where to take the customer from?

- A) from an argument
- B) from `ClaimsPrincipal`
- C) from the description
- D) from a resource

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A tool threw `InvalidOperationException("db-17 is silent")`. What will the client see?

- A) this text
- B) a general phrase and `IsError`
- C) a broken connection
- D) the code 500

<details>
<summary>Answer</summary>


**B.** Your own text is shown through `McpException`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `AddAuthorizationFilters`?

- A) it encrypts calls
- B) it enables `[Authorize]` on tools: hides and forbids
- C) it issues tokens
- D) it speeds up

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A tool needs an answer from the user. What does it do?

<details>
<summary>Answer</summary>


It throws `InputRequiredException` with a question; the client shows the question and repeats the call with the answer. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A server runs in three instances behind a load balancer. Which mode to choose?

- A) `Stateful`
- B) `Stateless`
- C) stdio
- D) any without settings

<details>
<summary>Answer</summary>


**B.** Any instance will handle a request. `Stateful` would require binding. → [Expert](expert.en.md)


</details>

## 11. 🔴 Someone else's server marked a tool `ReadOnly`. Is it possible not to ask for approval?

- A) yes
- B) no, it is only a hint that nobody has checked
- C) yes, if there is a description
- D) only over HTTP

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A server received a user's token and passed it to another API. What is violated?

- A) nothing
- B) the token is meant for this server; its own one is needed further
- C) the JSON format
- D) the version of the protocol

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
