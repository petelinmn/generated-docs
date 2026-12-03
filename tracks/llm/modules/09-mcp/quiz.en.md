---
title: "Quiz: MCP"
lang: en
track: llm
kind: module
doc: quiz
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# Quiz: MCP

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is MCP?

- A) A programming language
- B) A protocol for connecting tools and data to model applications
- C) A model type
- D) A vector format

<details><summary>Answer</summary>

**B.** One server fits different clients.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What message format is MCP based on?

- A) Protocol Buffers only
- B) CSV
- C) JSON-RPC 2.0
- D) SOAP

<details><summary>Answer</summary>

**C.** Requests with an `id`, responses with `result` or `error`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What three kinds of capabilities does a server provide?

- A) Tokens, layers, weights
- B) Keys, roles, groups
- C) Files, folders, disks
- D) Tools, resources, prompts

<details><summary>Answer</summary>

**D.** Tools are controlled by the model.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What did `tools/call` return in the example for a missing argument `b`?

- A) A result with `isError: true`
- B) A protocol error `-32601`
- C) An empty answer
- D) A server exception

<details><summary>Answer</summary>

**A.** A tool error is a result.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 What did calling an unknown tool return?

- A) Nothing
- B) The `error` field with code `-32602`
- C) `isError: true`
- D) The number 5

<details><summary>Answer</summary>

**B.** This is a protocol error.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 How do stdio and HTTP transports differ?

- A) stdio is only for databases
- B) HTTP is local only
- C) stdio is a local process, HTTP a remote server
- D) They are the same

<details><summary>Answer</summary>

**C.** For stdio logs go to stderr.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why not print debug output to stdout with stdio?

- A) It is slow
- B) The OS forbids it
- C) It is allowed
- D) It breaks the stream of protocol messages

<details><summary>Answer</summary>

**D.** Use stderr.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is dangerous about a tool description from a third-party server?

- A) Lands in the prompt and may contain instructions
- B) Takes disk space
- C) Changes the tokenizer
- D) Nothing

<details><summary>Answer</summary>

**A.** Trust only verified servers.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What does the client do with `tools/list`?

- A) Deletes it
- B) Converts into the model API's format
- C) Ignores it
- D) Encrypts it

<details><summary>Answer</summary>

**B.** The `tool_to_llm_format` example.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 How are client and server capabilities agreed?

- A) They are not
- B) Through DNS
- C) At initialization
- D) At every call

<details><summary>Answer</summary>

**C.** Only the agreed set is used.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Does MCP replace tool use?

- A) Yes, fully
- B) Yes, for numbers
- C) Only in Python
- D) No: it is a way to supply tools

<details><summary>Answer</summary>

**D.** The model still calls tools through tool use.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 What to do if two servers provide tools with the same name?

- A) Resolve the conflict, for example with prefixes
- B) Nothing
- C) Delete both
- D) Merge into one

<details><summary>Answer</summary>

**A.** That is the host's task.
→ [Expert theory](expert.en.md)

</details>
