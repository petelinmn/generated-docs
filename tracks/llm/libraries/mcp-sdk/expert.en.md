---
title: "MCP SDK: expert"
lang: en
track: llm
kind: library
doc: expert
slug: mcp-sdk
part: 2
tags: [mcp, sdk, tool-use, json-rpc]
versions: "mcp 2.3.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# MCP SDK: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## What a server declares

| Primitive | Decorator | Who chooses |
|---|---|---|
| Tool | `@mcp.tool()` | the model |
| Resource | `@mcp.resource(uri)` | the application |
| Prompt | `@mcp.prompt()` | the user |

A client may in turn offer capabilities to the server, such as asking the user for data (elicitation).

## Transports

| Transport | Where | Authentication |
|---|---|---|
| stdio | a local process on the same machine | process rights, secrets via the environment |
| Streamable HTTP | a remote server | the MCP authorisation spec (OAuth) |
| in-process | tests | none |

The earlier HTTP+SSE transport is deprecated.

> ⚠️ Check: Streamable HTTP and authorisation were not run here.

## Gotchas

- A `print` in a stdio server breaks the protocol.
- A third-party server's tool descriptions enter the model's context and may carry instructions (tool poisoning).
- Many tools consume context and confuse selection.
- Relative paths in a server's configuration depend on where the client started it.
- Major SDK versions differ in names (`MCPServer` in 2.x, `FastMCP` in 1.x): pin the version.

## Host-side safety

1. Connect only vetted servers and pin their versions.
2. Show the user the call before an action with consequences.
3. Validate arguments on the server side even though there is a schema.
4. A tool result is untrusted data.
5. Give a server minimal rights and separate keys.

## Interview questions

<details><summary>1. Where does a tool's schema come from?</summary>

From type annotations and the docstring.

→ [basics](basics.en.md#a-server)

</details>

<details><summary>2. Why an in-process client?</summary>

To test a server without a process or network.

→ [basics](basics.en.md#a-client)

</details>

<details><summary>3. How does a client learn of a tool error?</summary>

From `is_error` in the result.

→ [basics](basics.en.md#errors)

</details>

<details><summary>4. What does it take to give an MCP tool to a model?</summary>

Map name, description and schema into the API's format.

→ [advanced](advanced.en.md#mcp-tools-in-a-models-format)

</details>

<details><summary>5. Who executes a tool call?</summary>

The host application.

→ [advanced](advanced.en.md#the-agent-loop)

</details>

<details><summary>6. Where should a stdio server log?</summary>

To stderr.

→ [advanced](advanced.en.md#the-stdio-transport)

</details>

<details><summary>7. Who chooses resources?</summary>

The application.

→ [expert](expert.en.md#what-a-server-declares)

</details>

<details><summary>8. Which transport suits a remote server?</summary>

Streamable HTTP.

→ [expert](expert.en.md#transports)

</details>

<details><summary>9. What is tool poisoning?</summary>

Malicious instructions in a tool description.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why validate arguments despite a schema?</summary>

Client and model are untrusted; a schema checks neither rights nor meaning.

→ [expert](expert.en.md#host-side-safety)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [09 · Model Context Protocol](../../modules/09-mcp/overview.en.md)
- [05 · Tool use](../../modules/05-tool-use/overview.en.md)
- [Your own MCP server](../../recipes/mcp-server/overview.en.md)
- [MCP SDK for Claude](../../../claude/libraries/mcp-sdk/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)

## Sources

- [MCP specification](https://modelcontextprotocol.io/specification)
- [MCP Python SDK](https://github.com/modelcontextprotocol/python-sdk)
- [Build an MCP server](https://modelcontextprotocol.io/docs/develop/build-server)
- [Security best practices](https://modelcontextprotocol.io/docs/tutorials/security/security_best_practices)
