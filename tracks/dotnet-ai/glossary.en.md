---
title: "Glossary: AI on .NET"
lang: en
track: dotnet-ai
kind: track
doc: glossary
slug: dotnet-ai
tags: [dotnet-ai, glossary]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Glossary: AI on .NET

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## IChatClient

<!-- match: `IChatClient` -->

The common .NET interface for talking to a language model of any provider. [More](modules/01-first-chat/basics.en.md)

## Message role

<!-- match: role, roles, `ChatRole` -->

Who the author of a message is: the developer, the user, the model or a tool. [More](modules/01-first-chat/basics.en.md)

## Streaming

<!-- match: streaming -->

Receiving a model's response in pieces as it appears. [More](modules/01-first-chat/basics.en.md)

## Fake client

<!-- match: fake client -->

An implementation of `IChatClient` without a network, with known answers. [More](modules/01-first-chat/basics.en.md)

## Token

<!-- match: token, tokens -->

A piece of a word; the size of a request and the price are measured in tokens. [More](modules/01-first-chat/advanced.en.md)

## Context window

<!-- match: context window -->

The limit on how many tokens a model accepts in one request. [More](modules/01-first-chat/advanced.en.md)

## System prompt

<!-- match: system prompt, system message -->

The developer's rules for a model: role, tone, limits. [More](modules/02-prompts-and-structured-output/basics.en.md)

## Structured output

<!-- match: structured output -->

A model's response that follows a schema and is parsed into a C# object. [More](modules/02-prompts-and-structured-output/basics.en.md)

## JSON Schema

<!-- match: JSON Schema -->

A description of the fields and types that JSON must contain. [More](modules/02-prompts-and-structured-output/basics.en.md)

## Constrained generation

<!-- match: constrained generation -->

Forbidding the tokens that break the schema at every step of generation. [More](modules/02-prompts-and-structured-output/expert.en.md)

## Tool

<!-- match: tool, tools -->

A method of the application that a model may ask to run. [More](modules/03-tool-calling/basics.en.md)

## AIFunction

<!-- match: `AIFunction`, `AIFunctionFactory` -->

A .NET tool: a name, a description, a schema of parameters and the call itself. [More](modules/03-tool-calling/basics.en.md)

## Function invocation

<!-- match: `UseFunctionInvocation`, `FunctionInvokingChatClient`, function invocation -->

A client layer that fulfils the requests of a model and returns the results to it. [More](modules/03-tool-calling/basics.en.md)

## Call approval

<!-- match: `ApprovalRequiredAIFunction`, human approval -->

A stop before a dangerous tool until a person decides. [More](modules/03-tool-calling/advanced.en.md)

## Client layer

<!-- match: layer, layers, `DelegatingChatClient` -->

A wrapper over `IChatClient` that adds a behavior: a log, a cache, tools. [More](modules/04-pipeline-and-di/basics.en.md)

## Pipeline

<!-- match: pipeline -->

A client assembled from layers with the model inside. [More](modules/04-pipeline-and-di/basics.en.md)

## Fallback provider

<!-- match: fallback provider, `OrderedFailoverChatClient` -->

A second model used when the main one fails. [More](modules/04-pipeline-and-di/advanced.en.md)

## Semantic cache

<!-- match: semantic cache -->

A cache that finds an answer to a question with a similar meaning. [More](modules/04-pipeline-and-di/expert.en.md)
