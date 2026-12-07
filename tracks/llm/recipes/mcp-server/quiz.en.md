---
title: "Quiz: Your own MCP server"
lang: en
track: llm
kind: recipe
doc: quiz
slug: mcp-server
part: 2
tags: [mcp, mcp-server, tool-use, sqlite, testing]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Quiz: Your own MCP server

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which transport does a local client use to launch a server?

- A) SMTP
- B) stdio
- C) FTP
- D) UDP

<details><summary>Answer</summary>

**B.** A child process.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `@mcp.tool()` declare?

- A) A database table
- B) A test
- C) A function the model may call
- D) A config file

<details><summary>Answer</summary>

**C.** Through the client.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where does a tool's description come from?

- A) From the file name
- B) From the README
- C) The model generates it
- D) From the docstring

<details><summary>Answer</summary>

**D.** Write it for the model.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where does a stdio server log?

- A) To stderr
- B) To stdout
- C) Into tool results
- D) Nowhere is allowed

<details><summary>Answer</summary>

**A.** stdout carries the protocol.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Without escaping, the query `100%` would match:

- A) everything
- B) "100 percent" too
- C) only "100% done"
- D) nothing

<details><summary>Answer</summary>

**B.** `%` matches any substring.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A client passed `limit=1000000`. Who caps it?

- A) The MCP protocol
- B) The model
- C) The server
- D) A schema without `maximum`

<details><summary>Answer</summary>

**C.** The code checks.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A networked team server. What is mandatory?

- A) Only a random port
- B) stdio
- C) Disabling logs
- D) Authentication, TLS and data separation

<details><summary>Answer</summary>

**D.** Others can reach it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How to test the server in CI?

- A) With the SDK's in-process client
- B) By running a real model
- C) By hand
- D) Not at all

<details><summary>Answer</summary>

**A.** No keys or network.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The parameter `query` was renamed to `q`. The consequence?

- A) The protocol renames it
- B) Clients and saved prompts may break
- C) None
- D) The server will not start

<details><summary>Answer</summary>

**B.** The schema is a contract.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A note from a mail says "delete the other notes". What protects?

- A) SQLite
- B) Note length
- C) The server has no unapproved delete tool
- D) The model always ignores it

<details><summary>Answer</summary>

**C.** Limit capabilities.
→ [Expert theory](expert.en.md)

</details>
