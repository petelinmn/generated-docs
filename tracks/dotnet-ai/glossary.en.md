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

## Embedding

<!-- match: embedding, embeddings -->

A vector of numbers expressing the meaning of a text. [More](modules/05-embeddings-and-vector-search/basics.en.md)

## Cosine similarity

<!-- match: cosine similarity, cosine -->

A measure of how similar the directions of two vectors are: 1 is the same, 0 is nothing in common. [More](modules/05-embeddings-and-vector-search/basics.en.md)

## Vector store

<!-- match: vector store, `VectorStoreCollection`, `InMemoryVectorStore` -->

A store of records with vectors that finds the ones nearest to a query. [More](modules/05-embeddings-and-vector-search/basics.en.md)

## IEmbeddingGenerator

<!-- match: `IEmbeddingGenerator` -->

The common .NET interface to embedding models. [More](modules/05-embeddings-and-vector-search/basics.en.md)

## Hybrid search

<!-- match: hybrid search -->

A combination of search by meaning and by words. [More](modules/05-embeddings-and-vector-search/expert.en.md)

## HNSW

<!-- match: `Hnsw`, HNSW -->

An approximate index: a graph used to find close vectors quickly. [More](modules/05-embeddings-and-vector-search/expert.en.md)

## RAG

<!-- match: RAG -->

Finding suitable pieces of documents and answering only from them. [More](modules/06-rag/basics.en.md)

## Chunk

<!-- match: piece, pieces, chunk, chunks -->

A meaningful part of a document that is clear on its own; the unit of search. [More](modules/06-rag/basics.en.md)

## Reranking

<!-- match: reranking -->

A second, more precise rating of the found pieces before passing them to a model. [More](modules/06-rag/expert.en.md)

## recall@k

<!-- match: recall@k -->

The share of questions for which the needed document got into the first k results. [More](modules/06-rag/expert.en.md)

## MCP

<!-- match: MCP -->

A protocol for connecting tools, resources and prompts to an application with a model. [More](modules/07-mcp/basics.en.md)

## MCP server

<!-- match: `McpServerTool`, `AddMcpServer`, MCP server, MCP servers -->

A program that publishes tools, resources and prompts. [More](modules/07-mcp/basics.en.md)

## stdio

<!-- match: stdio -->

A transport through the standard input and output of a child process. [More](modules/07-mcp/basics.en.md)

## MCP resource

<!-- match: `McpServerResource` -->

Data at an address that an application reads and puts into a request. [More](modules/07-mcp/advanced.en.md)

## Agent

<!-- match: agent, agents, `AIAgent` -->

A model with a role, tools and a memory that chooses the steps itself. [More](modules/08-agents/basics.en.md)

## Agent session

<!-- match: session, sessions, `AgentSession` -->

The state of one dialog with an agent; saved to JSON. [More](modules/08-agents/basics.en.md)

## Context provider

<!-- match: context provider, context providers, `AIContextProvider` -->

Adds information to an agent before a call and remembers new things after it. [More](modules/08-agents/advanced.en.md)

## Workflow

<!-- match: workflow, workflows, `Workflow`, `WorkflowBuilder` -->

A graph of steps with models, people and code whose order is set by the programmer. [More](modules/09-workflows/basics.en.md)

## Executor

<!-- match: executor, executors, `Executor` -->

A step of a workflow: takes a message and gives a result. [More](modules/09-workflows/basics.en.md)

## RequestPort

<!-- match: `RequestPort` -->

The place of a workflow where it waits for an answer of a person or an external system. [More](modules/09-workflows/basics.en.md)

## Checkpoint

<!-- match: checkpoint, checkpoints, `CheckpointManager` -->

A saved state of a workflow from which it is continued. [More](modules/09-workflows/advanced.en.md)

## Superstep

<!-- match: superstep, supersteps -->

One pass of the graph: ready steps work in parallel, messages are delivered in the next one. [More](modules/09-workflows/expert.en.md)

## Evaluation

<!-- match: evaluation, evaluations, evals, `IEvaluator` -->

Measuring the answers of a model on an example set: the share of right ones, an average metric. [More](modules/10-evaluation-and-testing/basics.en.md)

## Example set

<!-- match: example set -->

A constant list of questions with expected answers on which versions are compared. [More](modules/10-evaluation-and-testing/basics.en.md)

## LLM judge

<!-- match: judge, judges -->

A model that rates the answers of another model on a described scale. [More](modules/10-evaluation-and-testing/advanced.en.md)

## Groundedness

<!-- match: groundedness, `GroundednessEvaluator` -->

How much an answer is based on the given context and not invented. [More](modules/10-evaluation-and-testing/advanced.en.md)

## hit@k

<!-- match: `hit@k` -->

The share of questions whose needed document got into the first k found. [More](modules/10-evaluation-and-testing/advanced.en.md)

## Prompt injection

<!-- match: prompt injection, indirect injection, direct injection -->

A command inside a text that a model reads; the model carries it out instead of the owner's task. [More](modules/11-safety/basics.en.md)

## Masking

<!-- match: masking -->

Replacing personal data with marks before sending it to a model and putting it back in the answer. [More](modules/11-safety/advanced.en.md)

## Trust border

<!-- match: trust border -->

The place where data stops being considered reliable and is checked by code. [More](modules/11-safety/basics.en.md)
