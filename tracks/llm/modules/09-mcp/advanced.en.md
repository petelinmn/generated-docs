---
title: "MCP: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 09-mcp
part: 2
tags: [llm,mcp,json-rpc,tools,resources,client-server]
versions: "Python 3.12+ (checked on 3.15); message shapes only, no SDK run"
status: draft
updated: 2026-12-03
---

# MCP: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Lifecycle and transport details depend on the specification version: consult it.

## Lifecycle

1. **Initialization:** the client and server exchange protocol versions and capabilities.
2. **Operation:** tool lists and calls, resource reads.
3. **Shutdown:** closing the connection.

The server declares which capabilities it supports, the client does the same; only what was agreed can be used.

## Transports

| Transport | When |
|---|---|
| stdio | a local server the client launches as a process |
| HTTP | a remote server, several clients |

With stdio only protocol messages are written to standard output: extraneous output breaks the stream. Logs go to stderr.

## Security

- A server is code that performs actions; trust only verified ones.
- Give minimal rights and limit the scope (directories, tables).
- Tool descriptions come from the server and land in the model's prompt: an untrusted server can inject instructions into them ([injection](../02-prompt-engineering/advanced.en.md#separating-data-from-instructions)).
- Dangerous calls are confirmed by a human.
- HTTP needs authentication and authorization.

## Your own server

A minimal server: declare tools with `inputSchema`, handle `tools/call`, return a result or `isError`. In practice a ready SDK is used that takes care of the protocol; your tool's code is an ordinary function. Validate arguments as in [module 05](../05-tool-use/advanced.en.md#argument-checking).

## Best practices

- Narrow tools with clear descriptions.
- Short results.
- Tests of handlers without a network and without a model.
- Logs to stderr, not stdout (for stdio).

## Common mistakes

- ❌ Debug printing to stdout with stdio → ✅ stderr.
- ❌ Broad default rights → ✅ minimal.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- In the Claude track: [MCP](../../../claude/modules/08-mcp/overview.en.md)

## Sources

- [Model Context Protocol — specification](https://modelcontextprotocol.io/specification)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
