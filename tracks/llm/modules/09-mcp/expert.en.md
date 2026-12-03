---
title: "MCP: expert"
lang: en
track: llm
kind: module
doc: expert
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# MCP: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The protocol evolves: check the specification version and exact methods against the [documentation](https://modelcontextprotocol.io/specification).

## Reference

| Element | What matters |
|---|---|
| Format | JSON-RPC 2.0 |
| Tools | `tools/list`, `tools/call`; `inputSchema` in JSON Schema |
| Tool result | `content` blocks and the `isError` flag |
| Resources | reading data by identifier |
| Prompts | message templates for the user |
| Transports | stdio, HTTP |
| Negotiation | versions and capabilities at initialization |
| Security | trust in the server, rights, confirmations |

## Internals

- A client holds one connection per server; the host merges tools from several servers for the model.
- JSON-RPC error codes: in the example `-32601` (method not found) and `-32602` (invalid params).
- To the model an MCP tool is indistinguishable from an ordinary one: it arrives as a description in the tool list ([module 05](../05-tool-use/expert.en.md)).

## Gotchas

### 1. Two error channels

Verified: a missing argument gave a result with `isError: true`, an unknown tool gave the `error` field.

### 2. Output to stdout

With stdio extraneous output breaks message parsing.

### 3. Descriptions as an attack vector

The description text lands in the prompt, so the server must be trusted.

### 4. Colliding names

If several servers offer tools with the same names, the host must resolve the conflict (for example with prefixes).

## Trade-offs and alternatives

- **MCP or your own tool:** reuse against simplicity.
- **A local or remote server:** isolation and speed against shared access.
- **Many servers or few:** flexibility against the size of the tool list in the prompt.

## Interview questions

<details><summary>1. What is MCP?</summary>

An open protocol for connecting tools and data to applications with a model.

→ [Basics](basics.en.md#roles)

</details>

<details><summary>2. What are the three kinds of server capabilities?</summary>

Tools, resources, prompts.

→ [Basics](basics.en.md#server-capabilities)

</details>

<details><summary>3. What are the messages based on?</summary>

On JSON-RPC 2.0: requests with an `id`, responses with `result` or `error`.

→ [Basics](basics.en.md#messages)

</details>

<details><summary>4. How does a tool error differ from a protocol error?</summary>

The first is a result with `isError: true`, the second is the `error` field; the example shows both.

→ [Basics](basics.en.md#messages)

</details>

<details><summary>5. What transports are there?</summary>

stdio for local processes and HTTP for remote ones.

→ [Advanced theory](advanced.en.md#transports)

</details>

<details><summary>6. Why not print to stdout with stdio?</summary>

It breaks the protocol stream; logs go to stderr.

→ [Advanced theory](advanced.en.md#transports)

</details>

<details><summary>7. Why is a tool description from a server dangerous?</summary>

It lands in the prompt, and an untrusted server can inject instructions.

→ [Advanced theory](advanced.en.md#security)

</details>

<details><summary>8. How does a client use a server's tools?</summary>

Requests `tools/list`, converts to the model API's format and returns the model's call as `tools/call`.

→ [Basics](basics.en.md#the-client-side)

</details>

<details><summary>9. Gotcha: does MCP replace tool use?</summary>

No: it is a way to supply tools; the model still calls them through tool use.

→ [Expert theory](expert.en.md#gotchas)

</details>

<details><summary>10. When is MCP not needed?</summary>

When there is one integration and one application needs it.

→ [Overview](overview.en.md)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In the Claude track: [MCP](../../../claude/modules/08-mcp/overview.en.md)

## Sources

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [JSON-RPC 2.0 Specification](https://www.jsonrpc.org/specification)
