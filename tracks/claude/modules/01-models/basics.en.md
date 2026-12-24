---
title: "The Claude family and model selection: basics"
lang: en
track: claude
kind: module
doc: basics
slug: 01-models
part: 1
tags: [claude, model-selection, context-window, model-ids]
versions: "Claude 5.5 family; 2026-11"
status: draft
updated: 2026-12-24
---

# The Claude family and model selection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [Overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/) · [6. Tests](code/tests/)

**Prerequisites:** [LLM](../../../llm/overview.en.md) · **Time:** ~45 min

**Level 5:** [runnable examples](code/examples/) — routing and eval matrix with no network requests.

## What this module is about

Every request to Claude begins with choosing a model: a weak one will require extra iterations and an excessively powerful one will make frequent simple tasks more expensive. The module explains the Claude 5.5 family, two ways to start the choice (from efficiency and from capability), the context window, the effort parameter and model identifiers; the through scenario in Python builds a Messages API request without network calls and checks the identifier, the effort level and the capacity of the window. It builds on the general concept of a language model, a token and a context window from the [LLM](../../../llm/overview.en.md) track; the API call itself is analyzed in detail in [module 02](../02-messages-api/basics.en.md).

By the end of the module the reader can:

- name the four model profiles of the family and their typical tasks;
- choose the strategy "efficiency-first" or "capability-first";
- set `output_config.effort` and check the allowed value;
- estimate whether a request fits the context window;
- not keep model identifiers scattered in code.

## Why it matters

The same text request can be sent to different Claude models, but the cost of a poor choice grows with workload: a weak model may require more iterations, while an excessively powerful model can increase the cost of high-frequency tasks. A basic choice comes down to four variables: capability, latency, cost and effort.

## The Claude 5.5 family

The current 5.5 family has four major profiles:

| Model | API ID | Primary profile | Typical starting workload |
|---|---|---|---|
| Claude Fable 5.2 | `claude-fable-5-2` | Maximum capability | The hardest reasoning tasks and long agentic sessions |
| Claude Opus 5.5 | `claude-opus-5-5` | Agentic coding and knowledge work | Complex development, refactoring and autonomous agents |
| Claude Sonnet 5.5 | `claude-sonnet-5-5` | Balance of speed and capability | Everyday code, analysis, content and tools |
| Claude Haiku 5.5 | `claude-haiku-5-5` | Lowest latency and cost | Classification, extraction, routing and subagents |

All support text and image input, text output, multilingual capabilities, vision and tool use. Verify current IDs, retirement data and partner-platform endpoints on the official models page.

## Two ways to start

With **efficiency-first**, start with Haiku, test quality on a real dataset and upgrade only when you find a capability gap.

With **capability-first**, start with Opus for complex agentic coding or enterprise work, evaluate quality and then reduce effort or move to a cheaper model only where evals remain acceptable. Consider Fable for the hardest reasoning workloads, when even xhigh or max effort does not meet the goal.

If the workload is not yet defined, Anthropic recommends starting with Opus 5.5. Sonnet 5.5 is a reasonable starting point when speed and capability matter for everyday coding, analysis, content and agentic workloads.

## Context and effort

The context window includes the system prompt, all messages, tools, tool results, images and documents. Thinking components are also included in the limit. Current 1M-context 5.5 models have a standard 1M input window and up to 128K synchronous output; no beta header is needed to enable the context.

Effort is set for the Messages API with `output_config.effort`. It changes response thoroughness and volume with one model ID:

```python
effort = "medium"

request = {
    "model": "claude-opus-5-5",
    "max_tokens": 4096,
    "messages": [{"role": "user", "content": "Name the trade-off between two approaches"}],
    "output_config": {"effort": effort},
}

print(request["model"], request["output_config"]["effort"])
```

Output:

```text
claude-opus-5-5 medium
```

By default, Opus 5.5 and Haiku 5.5 use `medium`; other main models use `high`. Verify exact defaults on each model page.

## Model IDs and snapshots

Use:

| Term | Meaning |
|---|---|
| API model ID | ID for the Claude API, for example `claude-opus-5-5` |
| Alias | Convenient pointer to a snapshot for generations before 4.6 |
| Pinned model ID | An identifier for a pinned model version; the weights and configuration for that ID are fixed |
| Deployment name | Name of a deployment on Microsoft Foundry, sent instead of the native ID |
| Inference profile | Deployment/routing ID on a partner platform, for example Bedrock |

For generations 4.6 and later, a dateless ID is the canonical pinned ID, while a short alias for an older model may point to the latest dated snapshot. Serving infrastructure can affect observable responses even when the pinned ID's weights do not change. IDs and lifecycle depend on the provider.

## Beginner mistakes

- ❌ Use Fable for every task → ✅ implement the workflow first and measure typical cost and quality.
- ❌ Assume 1M is useful for every request → ✅ curate context; excess context can reduce recall.
- ❌ Change models by subjective impression → ✅ store prompts, answers, scores and latency in an eval set.
- ❌ Hard-code a partner-specific ID → ✅ keep the provider and model/deployment in separate configuration.

## An analogy: choosing transport

For bread to a shop one goes by bicycle, for a long road one takes a train and cargo to another continent is carried by a plane. Expensive transport does not pay off on a short way and cheap transport will not reach a far one. Effort is the speed and thoroughness of a trip on the same transport: one can go calmly or squeeze the maximum.

```mermaid
flowchart TD
  T[task] --> Q{workload known?}
  Q -->|simple: classify, extract, route| H[Haiku 5.5]
  Q -->|everyday code, analysis| S[Sonnet 5.5]
  Q -->|complex agentic coding| O[Opus 5.5]
  Q -->|hardest reasoning| F[Fable 5.2]
  H --> E[check on an eval set, then move up only if needed]
```

## A scenario: a model router and a request check

The dictionary `MODELS` contains identifiers and profiles from this module. The function `choose` implements two ways to start the choice, `build_request` builds the body of a Messages API request and checks the identifier and the effort level and `fits` checks that the input and the maximum answer fit the window. There are no network calls; identifiers and defaults must be checked against the official models page. The script `route.py` uses only the standard library (Python 3.13):

```python
# Model profiles from the module text; IDs must be verified against the official models page.
MODELS = {
    "claude-haiku-5-5":  {"profile": "fast and cheap", "default_effort": "medium"},
    "claude-sonnet-5-5": {"profile": "balanced", "default_effort": "high"},
    "claude-opus-5-5":   {"profile": "agentic coding and knowledge work", "default_effort": "medium"},
    "claude-fable-5-2":  {"profile": "maximum capability", "default_effort": "high"},
}
EFFORTS = {"low", "medium", "high", "xhigh", "max"}
WINDOW = 1_000_000          # standard input window of the 1M-context 5.5 models (module text)

def choose(task: str, capability_first: bool) -> str:
    """The two ways to start from the module: efficiency-first or capability-first."""
    if capability_first:
        return "claude-opus-5-5"
    return {"classification": "claude-haiku-5-5", "extraction": "claude-haiku-5-5",
            "routing": "claude-haiku-5-5"}.get(task, "claude-sonnet-5-5")

def build_request(model, prompt, effort=None, max_tokens=1024):
    if model not in MODELS:
        raise ValueError(f"unknown model id: {model}")
    effort = effort or MODELS[model]["default_effort"]
    if effort not in EFFORTS:
        raise ValueError(f"unknown effort: {effort}")
    return {"model": model, "max_tokens": max_tokens,
            "messages": [{"role": "user", "content": prompt}],
            "output_config": {"effort": effort}}

def fits(tokens_in: int, max_tokens: int) -> bool:
    """Prompt, tools, documents and the answer must share the context window."""
    return tokens_in + max_tokens <= WINDOW

for task, cap in (("classification", False), ("refactoring", False), ("refactoring", True)):
    print(f"{task:15} capability_first={cap!s:5} ->", choose(task, cap))
print(build_request("claude-sonnet-5-5", "Summarize the order")["output_config"])
print(build_request("claude-opus-5-5", "Plan the migration", effort="xhigh")["output_config"])
for bad in (lambda: build_request("claude-opus-5", "x"), lambda: build_request("claude-haiku-5-5", "x", effort="turbo")):
    try: bad()
    except ValueError as e: print("rejected:", e)
print("fits:", fits(900_000, 4096), fits(999_000, 4096))
```

```text
classification  capability_first=False -> claude-haiku-5-5
refactoring     capability_first=False -> claude-sonnet-5-5
refactoring     capability_first=True  -> claude-opus-5-5
{'effort': 'high'}
{'effort': 'xhigh'}
rejected: unknown model id: claude-opus-5
rejected: unknown effort: turbo
fits: True False
```

### Walkthrough

- Routing: classification with the "efficiency-first" approach goes to Haiku, an undefined task to Sonnet and with the "capability-first" approach Opus is chosen as this module recommends for complex agentic development. The result is a starting point that is checked on an eval set and not a final decision.
- The request: without an explicit `effort` the default of the model is taken (`high` for Sonnet in `MODELS`) and an explicit `xhigh` for Opus overrides it. A wrong identifier (`claude-opus-5`) and an unknown level (`turbo`) are rejected before sending — the error is found in code and not in the server's answer.
- The window: 900,000 input tokens and 4096 for the answer fit a window of 1,000,000 tokens (`True`) and 999,000 and 4096 do not (`False`). The window includes the system prompt, messages, tools, tool results, images and documents so a reserve must be taken into account in advance.

## When to use what

| Model | Suits | Does not suit, better |
|---|---|---|
| Haiku 5.5 | classification, extraction, routing, subagents | complex reasoning and long agentic sessions |
| Sonnet 5.5 | everyday code, analysis, tools | the heaviest tasks with high requirements |
| Opus 5.5 | complex agentic development, refactoring | mass simple requests: expensive |
| Fable 5.2 | the hardest tasks where even `xhigh`/`max` is not enough | typical tasks: excessive |

Comparison: models of other providers solve the same tasks but have other identifiers, parameters and limits (see the general [LLM](../../../llm/overview.en.md) track). If the choice is decided by evaluations on your own data and not by an impression changing the model becomes manageable; how to build such evaluations is in [module 14](../14-evals/basics.en.md).

## Try it yourself

1. Call `build_request("claude-haiku-5-5", "x")`. Which effort will the request have?
2. Pass `effort="low"`. Will the function accept the value?
3. What changes if `capability_first` is set to `True` for the task `classification`?

<details>
<summary>Answers</summary>

1. `medium`: this default level is specified for Haiku in the dictionary (in the module text Opus 5.5 and Haiku 5.5 use `medium`).
2. Yes: `low` is among the allowed values and the request will be built with `{"effort": "low"}`.
3. `claude-opus-5-5` is returned: the "capability-first" approach does not take the task type into account so for mass classification it costs more than needed.

</details>

## Summary

- Family profiles: Haiku is fast and cheap, Sonnet is a balance, Opus is complex agentic work, Fable is maximum capability.
- One can start "efficiency-first" (with Haiku) or "capability-first" (with Opus) but the decision is checked on data.
- `output_config.effort` controls the thoroughness of an answer with one model identifier.
- The context window is common to input, tools and the answer.

**Next:** the model is chosen; how to build and send the request itself, read the answer and count tokens is in the module [Messages API](../02-messages-api/basics.en.md).

## Related materials

- Prerequisite: [LLM](../../../llm/overview.en.md)
- Next module: Messages API in the [Claude track](../../overview.en.md) roadmap
- Continue with [advanced theory](advanced.en.md)

## Sources

- [Claude models overview](https://platform.claude.com/docs/en/models/overview)
- [Choosing the right model](https://platform.claude.com/docs/en/about-claude/models/choosing-a-model)
- [Effort](https://platform.claude.com/docs/en/build-with-claude/effort)
- [Context windows](https://platform.claude.com/docs/en/build-with-claude/context-windows)
