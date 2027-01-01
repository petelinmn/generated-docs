---
title: "AI on .NET"
lang: en
track: dotnet-ai
kind: track
doc: overview
slug: dotnet-ai
tags: [csharp, dotnet, llm, agents, mcp, rag]
versions: ".NET 11, Microsoft.Extensions.AI, MCP C# SDK"
default_level: 4
status: draft
updated: 2026-12-31
---

# AI on .NET

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about applications with language models in [C#](../csharp/overview.en.md): the common abstractions of Microsoft.Extensions.AI, tool calling, search over your own data, agents and MCP servers. How the models themselves work is covered in the [LLM](../llm/overview.en.md) track.

**Prerequisites:** C#: modules 01–13; LLM: the introductory modules.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the support assistant of an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 11 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Model | tests and basic examples run without a network or keys on a fake `IChatClient`; a real model is optional |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The first chat](modules/01-first-chat/overview.en.md) — `IChatClient`, messages, roles, streaming
- [02 · Prompts and structured output](modules/02-prompts-and-structured-output/overview.en.md) — the system prompt, templates, a response into a C# type
- [03 · Tool calling](modules/03-tool-calling/overview.en.md) — `AIFunction`, parameter descriptions, the call loop, approvals
- [04 · Pipeline and dependency injection](modules/04-pipeline-and-di/overview.en.md) — chat middleware, caching, logging, retries

### Part 2. Advanced topics

- [05 · Embeddings and vector search](modules/05-embeddings-and-vector-search/overview.en.md) — `IEmbeddingGenerator`, vector stores, similarity
- [06 · Retrieval-augmented generation](modules/06-rag/overview.en.md) — chunking, retrieval, citations
- [07 · MCP servers and clients](modules/07-mcp/overview.en.md) — tools and resources, transports, authorization
- [08 · Agents](modules/08-agents/overview.en.md) — Microsoft Agent Framework, sessions, memory
- [09 · Multi-agent workflows](modules/09-workflows/overview.en.md) — step graphs, human in the loop, recovery

### Part 3. Expert topics

- [10 · Evaluation and testing](modules/10-evaluation-and-testing/overview.en.md) — a fake client, example sets, metrics
- [11 · Safety](modules/11-safety/overview.en.md) — prompt injection, tool permissions, personal data
- [12 · Production](modules/12-production/overview.en.md) — cost and tokens, limits, tracing, local models

## Related tracks

- [C#](../csharp/overview.en.md)
- [LLM](../llm/overview.en.md)
- [Claude](../claude/overview.en.md)
- [ASP.NET Core](../aspnet-core/overview.en.md)

## Sources

- [AI for .NET developers](https://learn.microsoft.com/dotnet/ai/)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
