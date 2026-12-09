---
title: "Glossary: Claude"
lang: en
track: claude
kind: track
doc: glossary
slug: claude
tags: [claude, glossary]
versions: "Claude 5.5 family; Claude Code, 2026-11"
status: draft
updated: 2026-12-09
---

# Glossary: Claude

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Token

<!-- match: ~token, ~tokens -->

The unit of text a model works with; context length and cost are counted in tokens. [More](modules/01-models/basics.en.md)

## Context window

<!-- match: context window -->

The maximum number of tokens (prompt + response) the model sees in one call. [More](modules/01-models/basics.en.md)

## Messages API

<!-- match: messages api, `/v1/messages` -->

The main Claude HTTP interface: a list of messages in, the model's reply out. [More](modules/02-messages-api/basics.en.md)

## System prompt

<!-- match: system prompt, `system` -->

Top-level instructions: role, rules and format that apply to the whole conversation. [More](modules/03-prompt-engineering/basics.en.md)

## Few-shot

<!-- match: few-shot, few-shot examples -->

A technique: include a few input → output examples in the prompt to show the desired format. [More](modules/03-prompt-engineering/basics.en.md)

## Temperature

<!-- match: temperature, `temperature` -->

A randomness parameter for token sampling: lower is more predictable, higher is more varied. [More](modules/02-messages-api/basics.en.md)

## Structured output

<!-- match: structured output, structured outputs, json schema -->

A response guaranteed to match a given JSON schema. [More](modules/04-structured-output/basics.en.md)

## Prompt caching

<!-- match: prompt caching, `cache_control` -->

A reused prompt prefix is processed cheaper and faster. [More](modules/05-prompt-caching/basics.en.md)

## Citations

<!-- match: citations, citation -->

References in the response to specific passages of the supplied documents. [More](modules/06-documents-and-citations/basics.en.md)

## Tool use

<!-- match: tool use, tool call, tool calls, `tool_use`, `tool_result` -->

The model asks the application to run a function and the application returns the result; the model does not run code itself. [More](modules/07-tool-use/basics.en.md)

## MCP

<!-- match: =MCP, model context protocol -->

An open protocol for connecting tools, resources and prompts to AI applications. [More](modules/08-mcp/basics.en.md)

## MCP server

<!-- match: mcp server, mcp servers -->

A process that exposes tools, resources and prompts to an MCP client. [More](modules/08-mcp/basics.en.md)

## Claude Code

<!-- match: claude code -->

A coding agent for the terminal and IDE: it reads code, runs commands and edits files. [More](modules/09-claude-code/basics.en.md)

## CLAUDE.md

<!-- match: `claude.md`, claude.md -->

A file of project instructions that Claude Code loads into context at session start. [More](modules/10-memory/basics.en.md)

## Skill

<!-- match: skill, skills -->

A folder of instructions and files the agent loads when a task matches its description. [More](modules/11-skills-and-hooks/basics.en.md)

## Hook

<!-- match: hook, hooks -->

A command the harness runs on an event (before or after a tool call); the harness, not the model, guarantees the behaviour. [More](modules/11-skills-and-hooks/basics.en.md)

## Agent

<!-- match: ~agent, ~agents -->

A loop in which the model chooses tools and steps itself until the task is done. [More](modules/12-agents/basics.en.md)

## Subagent

<!-- match: subagent, subagents -->

An agent with its own context to which the main agent delegates part of a task. [More](modules/12-agents/basics.en.md)

## Long context

<!-- match: long context, compaction -->

Working with a very large input; to keep quality the context is compacted and trimmed. [More](modules/13-long-context/basics.en.md)

## Evals

<!-- match: evals, eval, evaluation -->

A set of checks with expected results used to measure the quality of prompts and models. [More](modules/14-evals/basics.en.md)

## LLM-as-judge

<!-- match: llm-as-judge -->

Another model grades a response against criteria; faster than humans but needs calibration. [More](modules/14-evals/basics.en.md)

## Tracing

<!-- match: tracing, trace, traces -->

Recording the chain of calls (requests, tools, responses) for debugging and measurement. [More](modules/15-observability/basics.en.md)

## Prompt injection

<!-- match: prompt injection -->

Data contains instructions the model mistakes for commands; defence is isolation and limited permissions. [More](modules/16-security/basics.en.md)

## Rate limits

<!-- match: rate limit, rate limits, `429`, backoff -->

A cap on requests and tokens per minute; exceeding it returns 429 and you retry with exponential backoff. [More](modules/17-production/basics.en.md)

## Streaming

<!-- match: streaming, server-sent events, sse -->

The response arrives in pieces as it is generated, which lowers perceived latency. [More](modules/02-messages-api/basics.en.md)

## Extended thinking

<!-- match: extended thinking, thinking budget -->

A mode in which the model reasons before answering; the reasoning consumes tokens. [More](modules/01-models/basics.en.md)

## Hallucination

<!-- match: hallucination, hallucinations -->

A plausible but wrong or invented model answer. [More](modules/06-documents-and-citations/basics.en.md)

## Batch API

<!-- match: batch api, message batches -->

Asynchronous processing of many requests at a discount, without needing an instant answer. [More](modules/17-production/basics.en.md)
