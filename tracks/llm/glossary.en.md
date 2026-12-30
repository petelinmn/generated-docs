---
title: "Glossary: LLM"
lang: en
track: llm
kind: track
doc: glossary
slug: llm
tags: [llm, glossary]
versions: ""
status: draft
updated: 2026-12-28
---

# Glossary: LLM

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## LLM

<!-- match: =LLM, =LLMs, large language model, large language models -->

A neural network trained to predict the next token on a huge text corpus. [More](modules/01-how-llms-work/basics.en.md)

## Token

<!-- match: ~token, ~tokens -->

The unit of text for a model (a piece of a word); length and cost are counted in tokens. [More](modules/01-how-llms-work/basics.en.md)

## Tokenizer

<!-- match: tokenizer, tokenizers, bpe -->

Splits text into tokens and back; it differs between models. [More](modules/01-how-llms-work/basics.en.md)

## Context window

<!-- match: context window -->

The maximum number of tokens a model processes in one call. [More](modules/01-how-llms-work/basics.en.md)

## Temperature

<!-- match: temperature, `temperature` -->

A randomness parameter for choosing the next token. [More](modules/01-how-llms-work/basics.en.md)

## Hallucination

<!-- match: hallucination, hallucinations -->

A plausible but incorrect model answer. [More](modules/01-how-llms-work/basics.en.md)

## Prompt

<!-- match: prompt, prompts -->

The input text that steers a model: instructions, context, examples. [More](modules/02-prompt-engineering/basics.en.md)

## Few-shot

<!-- match: few-shot, zero-shot, chain-of-thought -->

Prompting techniques: examples in the prompt (few-shot), none (zero-shot), step-by-step reasoning. [More](modules/02-prompt-engineering/basics.en.md)

## Structured output

<!-- match: structured output, structured outputs, json schema -->

A response that conforms to a given JSON schema. [More](modules/04-structured-output/basics.en.md)

## Tool calling

<!-- match: tool use, tool calling, function calling -->

The model emits a request to call a function with arguments, the application runs it and returns the result. [More](modules/05-tool-use/basics.en.md)

## Embedding

<!-- match: embedding, embeddings -->

A vector of numbers in which texts with similar meaning end up close together. [More](modules/06-embeddings/basics.en.md)

## Cosine similarity

<!-- match: cosine similarity, cosine -->

A vector similarity measure based on the angle between them. [More](modules/06-embeddings/basics.en.md)

## Vector database

<!-- match: vector database, vector store -->

A store for vectors with fast nearest-neighbour search. [More](modules/06-embeddings/basics.en.md)

## RAG

<!-- match: =RAG, retrieval-augmented generation -->

Before answering, relevant passages are retrieved from a knowledge base and added to the prompt. [More](modules/07-rag/basics.en.md)

## Chunk

<!-- match: chunk, chunks, chunking -->

A piece of a document that is indexed and retrieved as a unit. [More](modules/07-rag/basics.en.md)

## Reranking

<!-- match: rerank, reranking, reranker -->

Re-ranking the retrieved passages with a more accurate model. [More](modules/07-rag/basics.en.md)

## Agent

<!-- match: ~agent, ~agents -->

A loop in which the model chooses tools and steps itself until the task is solved. [More](modules/08-agents/basics.en.md)

## MCP

<!-- match: =MCP, model context protocol -->

An open protocol for connecting tools and data to AI applications. [More](modules/09-mcp/basics.en.md)

## Evals

<!-- match: evals, eval, evaluation, llm-as-judge -->

Sets of checks with expected results used to measure system quality. [More](modules/10-evals/basics.en.md)

## Local model

<!-- match: local model, local models, ollama, llama.cpp -->

A model run on your own hardware rather than through a cloud API. [More](modules/11-local-models/basics.en.md)

## Quantization

<!-- match: quantization, quantized, gguf -->

Storing weights at lower precision (for example 4 bits) so the model takes less memory. [More](modules/11-local-models/basics.en.md)

## Context engineering

<!-- match: context engineering, compaction -->

Choosing what goes into the context window: instructions, data, history, tool results. [More](modules/12-context-engineering/basics.en.md)

## Transformer

<!-- match: transformer, transformers -->

A neural network architecture built on attention; the basis of modern LLMs. [More](modules/13-transformer-internals/basics.en.md)

## Attention

<!-- match: self-attention, attention mechanism -->

A mechanism that weighs which context tokens to look at when processing each token. [More](modules/13-transformer-internals/basics.en.md)

## KV cache

<!-- match: kv cache, kv-cache -->

Saved attention keys and values of past tokens so they are not recomputed during generation. [More](modules/13-transformer-internals/basics.en.md)

## Fine-tuning

<!-- match: fine-tuning, fine-tune -->

Further training a ready model on your own data to change behaviour or style. [More](modules/14-fine-tuning/basics.en.md)

## LoRA

<!-- match: =LoRA, qlora -->

A fine-tuning method that trains small added matrices instead of all weights. [More](modules/14-fine-tuning/basics.en.md)

## Latency and throughput

<!-- match: latency, throughput -->

Latency is the time to answer a request; throughput is requests per unit of time. [More](modules/15-production/basics.en.md)

## Prompt injection

<!-- match: prompt injection -->

Data contains instructions the model mistakes for commands. [More](modules/16-security/basics.en.md)

## Jailbreak

<!-- match: jailbreak, jailbreaks -->

A technique for bypassing a model's safety restrictions. [More](modules/16-security/basics.en.md)

## Agentic RAG

<!-- match: agentic rag -->

RAG in which the model decides whether to search, where, what to ask and whether to search again. [More](modules/08a-agentic-rag/basics.en.md)

## Agent harness

<!-- match: harness, harnesses, harness engineering -->

Everything in an agent except the model: instructions, tools, sandbox, loop, permissions, checks, memory. Harness engineering is its design. [More](modules/12a-harness-engineering/basics.en.md)

## Guides and sensors

<!-- match: guides and sensors, sensor, sensors -->
<!-- in: modules/12a-harness-engineering -->

Parts of a harness: guides act before the agent's step, sensors check the result after it. [More](modules/12a-harness-engineering/basics.en.md)

## Multimodality

<!-- match: multimodality, multimodal model, multimodal -->

A model's ability to take more than text: images, documents, sound. [More](modules/06a-multimodality/basics.en.md)

## Continuous batching

<!-- match: continuous batching -->

Re-forming the batch of requests at every generation step. [More](modules/14a-inference-serving/basics.en.md)

## TTFT

<!-- match: =TTFT -->

Time to the first token of a response. [More](modules/14a-inference-serving/basics.en.md)
