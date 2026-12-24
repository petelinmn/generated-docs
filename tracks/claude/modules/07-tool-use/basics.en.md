---
title: "Tool use: basics"
lang: en
track: claude
kind: module
doc: basics
slug: 07-tool-use
part: 1
tags: [claude, tool-use, function-calling, tool-choice, parallel-tool-calls, agent-loop]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Tool use: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Messages API](../02-messages-api/overview.en.md) · **Time:** ~1.5 h

## What this module is about

A model knows only what is in its training and in the request: it does not see the weather, an order database or a file system. Tool use allows describing functions that the application executes at the model's request: the model chooses a tool and arguments, the application performs the call and returns the result. The module analyzes the four-step loop, a tool definition, parallel calls, errors and choosing a tool; the through scenario in Python runs this loop with a prepared "model", handles the error of one of two parallel calls and limits the number of steps. It builds on [module 02](../02-messages-api/basics.en.md) (answer blocks, `stop_reason`) and [module 04](../04-structured-output/basics.en.md) (`input_schema` is also JSON Schema); the same mechanism in general form is described in the [LLM](../../../llm/modules/05-tool-use/basics.en.md) track.

By the end of the module the reader can:

- define a tool with a name, a description and a parameter schema;
- run the loop "request — call — result — answer";
- return all results of parallel calls in one message;
- report a tool error through `is_error`;
- limit the loop by a number of steps.

## How the code was checked

There is no API key, so the examples ran in Python 3 with the `anthropic` 2.13.0 SDK against a **local mock server**. The mock returns scripted replies (a `tool_use` for the first request, a final text after a `tool_result`) and applies two rules from the documentation: results must immediately follow the tool call, and forced tool use is refused on `claude-opus-5-5`/`claude-sonnet-5-5`. So the *request shapes* and the loop logic are checked; real model decisions are not. Outputs below are the mock's.

## Why it matters

A model on its own knows only its training data and the conversation. A tool gives it hands: look up the weather, query a database, read a file. The model never executes anything: it **asks**, and your code decides whether and how to run it. This split is the whole safety model of tool use.

## The loop in four steps

```mermaid
sequenceDiagram
    participant A as Your app
    participant C as Claude API
    A->>C: messages + tools
    C-->>A: tool_use (stop_reason = tool_use)
    A->>A: run the function
    A->>C: assistant turn + user turn with tool_result
    C-->>A: final text (stop_reason = end_turn)
```

1. Send the request with `tools`.
2. If `stop_reason == "tool_use"`, append the reply `content` **unchanged** as an `assistant` message.
3. Run each `tool_use` block and build one `tool_result` per block.
4. Send them in a single `user` message; repeat until the reply is not `tool_use`.

## Defining a tool

```python
tools = [{
    "name": "get_weather",
    "description": "Get the current weather in a city. Use it when the user asks about weather.",
    "input_schema": {"type": "object",
                     "properties": {"location": {"type": "string"}},
                     "required": ["location"]},
}]
```

- `name` — 1–128 characters from `a-z A-Z 0-9 _ -`.
- `description` — the most important field: what the tool does, when to use it, what it returns. The documentation advises at least 3–4 sentences.
- `input_schema` — a JSON Schema object with the parameters.

## Call and result

```python
import anthropic
client = anthropic.Anthropic()

def run_tool(name, args):
    if name == "get_weather":
        return f"15 degrees in {args['location']}"
    raise ValueError(f"unknown tool {name}")

def ask(question, **kw):
    messages = [{"role": "user", "content": question}]
    for step in range(10):                      # always cap the loop
        r = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
                                   tools=tools, messages=messages, **kw)
        print(step, r.stop_reason, [b.type for b in r.content])
        if r.stop_reason != "tool_use":
            return "".join(b.text for b in r.content if b.type == "text")
        messages.append({"role": "assistant", "content": r.content})
        results = []
        for b in r.content:
            if b.type == "tool_use":
                try:
                    results.append({"type": "tool_result", "tool_use_id": b.id, "content": run_tool(b.name, b.input)})
                except Exception as e:
                    results.append({"type": "tool_result", "tool_use_id": b.id, "content": str(e), "is_error": True})
        messages.append({"role": "user", "content": results})
    raise RuntimeError("too many steps")

print(ask("Weather in Paris?"))
```

```text
0 tool_use ['text', 'tool_use']
1 end_turn ['text']
It is 15 degrees in Paris.
```

Notes:

- A `tool_use` block has `id`, `name` and `input` (an object matching the schema). The reply may also contain text before it ("Let me check.").
- A `tool_result` block has `tool_use_id` (the `id` of the call), `content` (a string or a list of blocks) and optionally `is_error`.
- The `assistant` message is the reply `content` as it came: the next request must repeat it exactly.

## Parallel calls

The model may request several independent tools in one reply. Return **all** results in **one** user message:

```python
print(ask("PARALLEL Weather in Paris and Rome?"))
```

```text
0 tool_use ['text', 'tool_use', 'tool_use']
1 end_turn ['text']
It is 15 degrees in Paris.
```

The last request held three messages (the question, the assistant turn, one user message) and the results `['toolu_01', 'toolu_02']`. Do not send each result in its own message: it breaks the pairing and teaches the model to call tools less in parallel. With `tool_choice={"type": "auto", "disable_parallel_tool_use": True}` the same question gave a single call in the mock.

## Errors in tools

If a tool fails, still answer the call: `is_error: true` and a message the model can act on (what happened, what to try). Claude may retry with other arguments or explain the failure to the user. "failed" helps nobody; "Rate limit exceeded. Retry after 60 seconds." does.

An **order violation** is a client error. With text before the result the mock (following the documented rule) answered:

```text
BadRequestError 400 tool_use ids were found without tool_result blocks immediately after.
```

The wording is the documentation's; the status line is the mock's.

## Choosing a tool

`tool_choice` controls whether and which tool is used:

| Value | Meaning |
|---|---|
| `{"type": "auto"}` | the model decides (default when `tools` are given) |
| `{"type": "any"}` | it must call some tool |
| `{"type": "tool", "name": "get_weather"}` | it must call exactly this tool |
| `{"type": "none"}` | tools are not used |

```python
r = client.messages.create(..., tool_choice={"type": "none"})
```

```text
I cannot check the weather.
```

> ⚠️ Verify: according to the documentation, `any` and `tool` return a 400 on Claude Fable 5.2, Opus 5.5, Sonnet 5.5 (and some others); the mock reproduces this for the first two model ids, and the real error text was not seen. Use `auto` there. Details are in the [advanced theory](advanced.en.md#forced-tool-use-and-models).

## Beginner mistakes

- ❌ Appending only the text of the reply to the history instead of the whole `content` → ✅ the whole `content`.
- ❌ Text before `tool_result` blocks → ✅ results first.
- ❌ One message per result → ✅ all results in one message.
- ❌ Skipping a failed call → ✅ `tool_result` with `is_error`.
- ❌ A `while True` loop → ✅ a step limit.
- ❌ A vague description ("weather") → ✅ when to use it and what it returns.

## An analogy: an assistant with a phone

An assistant does not know the weather but can ask you to call a hotline. They say: "Find out the weather in Paris and in Atlantis". You call both numbers, come back with two notes — "15 degrees in Paris" and "no such city" — and they compose an answer taking both into account. If the assistant starts asking for calls endlessly you have the right to stop them after a few times.

```mermaid
sequenceDiagram
  participant A as app
  participant M as model
  A->>M: messages + tools
  M-->>A: tool_use t1, t2 (stop_reason = tool_use)
  A->>A: run both, one fails
  A->>M: assistant turn + ONE user turn with tool_result t1, t2 (t2 is_error)
  M-->>A: final text (end_turn)
```

## A scenario: a loop with two parallel calls

`ScriptedModel` replaces the API: it returns prepared answers so the scenario is deterministic and needs no key. The function `ask` implements the loop: it appends the model's reply unchanged, executes each `tool_use`, turns an exception into a `tool_result` with `is_error` and sends all results in one message; the number of steps is limited. The tool `get_weather` fails for the city `Atlantis` on purpose. The script `tools.py` uses only the standard library (Python 3.13):

```python
import re

TOOLS = [{"name": "get_weather", "description": "Get the current weather in a city.",
          "input_schema": {"type": "object", "properties": {"location": {"type": "string"}}, "required": ["location"]}}]

def valid_tool_name(name):
    return bool(re.fullmatch(r"[A-Za-z0-9_-]{1,128}", name))

def run_tool(name, args):
    if name == "get_weather":
        if args["location"] == "Atlantis":
            raise LookupError("unknown city")
        return f"15 degrees in {args['location']}"
    raise ValueError(f"unknown tool {name}")

class ScriptedModel:
    """Stands in for the API: returns prepared replies, one per call."""
    def __init__(self, replies): self.replies, self.calls = list(replies), 0
    def create(self, messages):
        self.calls += 1
        return self.replies.pop(0)

def tool_use(id_, city):
    return {"type": "tool_use", "id": id_, "name": "get_weather", "input": {"location": city}}

def ask(model, question, max_steps=10):
    messages = [{"role": "user", "content": question}]
    for step in range(max_steps):                         # always cap the loop
        reply = model.create(messages)
        if reply["stop_reason"] != "tool_use":
            return reply["content"][0]["text"], messages
        messages.append({"role": "assistant", "content": reply["content"]})   # unchanged
        results = []
        for block in reply["content"]:
            if block["type"] != "tool_use":
                continue
            try:
                results.append({"type": "tool_result", "tool_use_id": block["id"], "content": run_tool(block["name"], block["input"])})
            except Exception as e:                        # report the error to the model, do not crash
                results.append({"type": "tool_result", "tool_use_id": block["id"], "content": str(e), "is_error": True})
        messages.append({"role": "user", "content": results})                 # ONE message for all results
    return "stopped: step limit", messages

parallel = ScriptedModel([
    {"stop_reason": "tool_use", "content": [tool_use("t1", "Paris"), tool_use("t2", "Atlantis")]},
    {"stop_reason": "end_turn", "content": [{"type": "text", "text": "Paris: 15 degrees; I could not find Atlantis."}]},
])
answer, messages = ask(parallel, "Weather in Paris and Atlantis?")
print("answer:", answer)
print("API calls:", parallel.calls, "| messages:", [m["role"] for m in messages])
print("results in one message:", [(r["tool_use_id"], r.get("is_error", False), r["content"]) for r in messages[-1]["content"]])

loop = ScriptedModel([{"stop_reason": "tool_use", "content": [tool_use("t", "Paris")]}] * 3)
print("endless model:", ask(loop, "?", max_steps=3)[0], "| calls:", loop.calls)
print("names:", {"get_weather": valid_tool_name("get_weather"), "get weather": valid_tool_name("get weather"), "129 characters": valid_tool_name("x" * 129)})
```

```text
answer: Paris: 15 degrees; I could not find Atlantis.
API calls: 2 | messages: ['user', 'assistant', 'user']
results in one message: [('t1', False, '15 degrees in Paris'), ('t2', True, 'unknown city')]
endless model: stopped: step limit | calls: 3
names: {'get_weather': True, 'get weather': False, '129 characters': False}
```

### Walkthrough

- The loop: in two calls to the model (`API calls: 2`) three messages accumulated in the history — the user's question, the assistant turn with calls and the user message with results. The results of both calls are in one message, each bound to its own `tool_use_id`.
- The error: the call for `Atlantis` returned `is_error: True` with the text `unknown city` and did not break the program. The model saw the reason and honestly said in the final answer that the city was not found. An error message must hint at what to do next and not just "error".
- The step limit: an "endless" model that keeps asking for a tool was stopped after three calls (`stopped: step limit`). Without a limit the loop can spend money and time without bound. Tool names are checked by the rule `[A-Za-z0-9_-]{1,128}`.

## When to use what

| Decision | Suits | Does not suit, better |
|---|---|---|
| tool use | external data or actions are needed | the request text suffices: just a prompt |
| parallel calls | independent calls | call B depends on the result of A: step by step |
| `is_error` with a hint | a failure the model can work around | a fatal error: stop the loop |
| a step limit | always | — |
| an MCP server ([module 08](../08-mcp/basics.en.md)) | a shared set of tools for many clients | one tool in one application |

Comparison: a tool executes your code so all its arguments are untrusted data and are checked like user input ([security, module 16](../16-security/basics.en.md)). An agent loop ([module 12](../12-agents/basics.en.md)) is the same loop but with a plan and several tools and subagents.

## Try it yourself

1. Make `max_steps=1` in the first call of `ask`. What is returned?
2. Remove `try/except` around `run_tool`. What happens on `Atlantis`?
3. Why is the model's reply appended "unchanged"?

<details>
<summary>Answers</summary>

1. `stopped: step limit`: in one step the model has not yet given a final answer and the loop stopped.
2. The exception `LookupError` will break the program, the result for `Paris` will be lost and the model will not get a chance to explain the failure to the user.
3. The `tool_use` blocks contain identifiers to which results refer; if a block is changed or lost the `tool_use_id` stops matching and the API will reject the request.

</details>

## Summary

- The model asks for a call (`stop_reason == "tool_use"`), the application executes it and returns a `tool_result`.
- The results of all parallel calls are sent in one user message.
- A tool error is a `tool_result` with `is_error` and a clear text and not an exception.
- The loop is always limited by a number of steps and tool arguments are treated as untrusted.

**Next:** tools are described in the application every time; how to move them into a shared server connected to different clients is in the module [MCP](../08-mcp/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — server tools, token cost, caching, the SDK runner
- Earlier: [02 · Messages API](../02-messages-api/basics.en.md), [04 · Structured outputs](../04-structured-output/basics.en.md)
- Parallels: [LLM](../../../llm/overview.en.md)

## Sources

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Parallel tool use](https://platform.claude.com/docs/en/agents-and-tools/tool-use/parallel-tool-use)
