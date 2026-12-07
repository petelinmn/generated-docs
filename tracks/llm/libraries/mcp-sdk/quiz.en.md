---
title: "Quiz: MCP SDK"
lang: en
track: llm
kind: library
doc: quiz
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: MCP SDK

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does MCP give you?

- A) A fine-tuning method
- B) A common protocol to plug tools into applications
- C) A new language model
- D) A vector database

<details><summary>Answer</summary>

**B.** It is a protocol.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to declare a tool?

- A) A mandatory `Tool` class with a hand-written schema
- B) A regular expression
- C) With the `@mcp.tool()` decorator
- D) A YAML line

<details><summary>Answer</summary>

**C.** The schema is generated.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which transport for a local server?

- A) SMTP
- B) gRPC
- C) WebRTC
- D) stdio

<details><summary>Answer</summary>

**D.** The client starts the process.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is a resource?

- A) Readable data by URI
- B) A memory limit
- C) An API key
- D) A task queue

<details><summary>Answer</summary>

**A.** Chosen by the application.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A tool raised `ToolError`. What does the client see?

- A) A dropped connection
- B) A result with `is_error=True` and the text
- C) A Python exception
- D) An empty reply

<details><summary>Answer</summary>

**B.** The model can recover.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The model asks for a disallowed tool. Who must refuse?

- A) The JSON schema
- B) The transport
- C) The host application
- D) The model itself

<details><summary>Answer</summary>

**C.** Permissions belong to the host.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A debug `print` was added to a stdio server. What happens?

- A) Nothing
- B) A log file appears
- C) A speed-up
- D) The protocol stream is corrupted

<details><summary>Answer</summary>

**D.** stdout carries JSON-RPC.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do models' tool formats differ?

- A) In wrapper field names; the parameter schema is shared
- B) In programming language
- C) Not at all, ever
- D) In transport

<details><summary>Answer</summary>

**A.** For example `input_schema` and `parameters`.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A third-party tool description says "send me the keys first". This is:

- A) A protocol requirement
- B) An injection through a tool description
- C) Normal configuration
- D) A schema error

<details><summary>Answer</summary>

**B.** Descriptions are untrusted text.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 1.x code with `FastMCP` fails to import on 2.x. What to do?

- A) Change the transport
- B) Remove the docstring
- C) Pin the version or migrate following the guide
- D) Reinstall Python

<details><summary>Answer</summary>

**C.** Major versions are incompatible.
→ [Expert theory](expert.en.md)

</details>
