---
title: "Tool use: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-24
---

# Tool use: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/overview.en.md). The model in the examples is a scripted stub; no network was called, the code was run on Python 3.15.

## What this module is about

A model knows only what was in training and in the request: it does not know the status of order A-100 and does arithmetic approximately. Tool use (function calling) lets it ask a program to run a function and get the result. The module shows a tool description, the "model — tool — model" loop, returning errors as data and limiting the number of steps. The running example is an order help desk: the tool `get_order`. It builds on [module 03](../03-llm-apis/basics.en.md) (message history: a model remembers nothing itself) and [module 04](../04-structured-output/basics.en.md) (call arguments are structured data that must be checked); exceptions are from the [Python track](../../../python/modules/06-exceptions-and-context-managers/basics.en.md).

By the end of the module the reader can:

- describe a tool so that a model picks it at the right time;
- write a tool-calling loop with a step limit;
- return an error to the model as data and let it fix the call;
- explain who actually performs the action and why this matters for security.

## A tool description

| Part | Purpose |
|---|---|
| Name | the call goes by it |
| Description | the model decides by it when to call |
| Argument schema | which fields and types the tool expects |

The exact format (the `input_schema` or `parameters` fields, block names) depends on the provider ([Claude](../../../claude/modules/07-tool-use/overview.en.md)). A good description is the main lever: say what the tool does, when to use it and when not.

## The loop

1. Send the message and the tool descriptions.
2. If the model returned a call request — execute the tool.
3. Send the result as a new message and call the model again.
4. Repeat until ordinary text arrives.

```python
import json

TOOLS = {"add": lambda a, b: a + b, "upper": lambda s: s.upper()}

def run_tool(call):
    fn = TOOLS.get(call["name"])
    if fn is None:
        return {"is_error": True, "content": f"unknown tool: {call['name']}"}
    try:
        return {"is_error": False, "content": str(fn(**call["args"]))}
    except Exception as e:
        # errors go back to the model as data so it can recover
        return {"is_error": True, "content": f"{type(e).__name__}: {e}"}

def scripted_model(messages):
    # stand-in model: asks for a tool first, then answers using the result
    if not any(m["role"] == "tool" for m in messages):
        return {"type": "tool_call", "name": "add", "args": {"a": 2, "b": 3}}
    return {"type": "text", "text": "The sum is " + messages[-1]["content"]}

def agent(model, question, max_steps=5):
    messages = [{"role": "user", "content": question}]
    for _ in range(max_steps):
        out = model(messages)
        if out["type"] == "text":
            return out["text"], len(messages)
        res = run_tool(out)
        print("tool:", out["name"], out["args"], "->", res)
        messages += [{"role": "assistant", "content": json.dumps(out)},
                     {"role": "tool", "content": res["content"]}]
    raise RuntimeError("step limit reached")

print(agent(scripted_model, "2+3?"))
print(run_tool({"name": "add", "args": {"a": 1}}))
print(run_tool({"name": "rm", "args": {}}))
```

```text
tool: add {'a': 2, 'b': 3} -> {'is_error': False, 'content': '5'}
('The sum is 5', 3)
{'is_error': True, 'content': "TypeError: <lambda>() missing 1 required positional argument: 'b'"}
{'is_error': True, 'content': 'unknown tool: rm'}
```

In a real API each call has an identifier that ties a result to its request; the stub omits it.

## Results and errors

A result is returned as a string (or a structure the API accepts). An error is also a result: the model gets the exception text and can fix the arguments. That is how the `add` call without an argument and the nonexistent `rm` were handled.

## Common beginner mistakes

- ❌ Thinking the model performed the action itself → ✅ your code does.
- ❌ A vague description → ✅ when and why to call.
- ❌ Not returning the error to the model → ✅ return it as data.

## An analogy: an assistant and a phone directory

A model is an assistant in a closed room. It cannot go out and look at the order but it can write a note: "call the warehouse, ask about A-100". The program (a messenger) makes the call, brings the answer and the assistant composes the summary. If the note is wrong ("order A-999"), the messenger brings "no such order" and the assistant writes a new one. The work is always done by the messenger and not by the assistant; so the messenger decides which calls are allowed.

```mermaid
sequenceDiagram
    participant P as Program
    participant M as Model
    participant T as Tool
    P->>M: question + tool descriptions
    M-->>P: tool call get_order(A-100)
    P->>T: run get_order
    T-->>P: result or error
    P->>M: messages + tool result
    M-->>P: final text
```

## A scenario: an order help desk

The dictionary `TOOLS` stores for each tool a description, an argument schema and a function. `run_tool` runs a call and turns an exception into a result with the flag `is_error`. `agent` is the loop: call the model, if it asks for a tool run it, add the result to the history and repeat; at most `max_steps` times. The model is replaced by a `ScriptedModel` with prepared steps so the output is reproducible without a network or a key (Python 3.13). In a real API each call has an identifier tying a result to its request; the stub omits it.

```python
import json

ORDERS = {"A-100": {"status": "shipped", "total": 40.0}, "A-101": {"status": "new", "total": 15.5}}

TOOLS = {
    "get_order": {
        "description": "Look up an order by id. Use when the user names an order id. Returns status and total.",
        "schema": {"order_id": "string"},
        "fn": lambda order_id: json.dumps(ORDERS[order_id]),
    },
    "add": {
        "description": "Add two numbers. Use for any arithmetic.",
        "schema": {"a": "number", "b": "number"},
        "fn": lambda a, b: a + b,
    },
}

def run_tool(call):
    tool = TOOLS.get(call["name"])
    if tool is None:
        return {"is_error": True, "content": f"unknown tool: {call['name']}"}
    try:
        return {"is_error": False, "content": str(tool["fn"](**call["args"]))}
    except Exception as e:
        return {"is_error": True, "content": f"{type(e).__name__}: {e}"}

class ScriptedModel:
    """Returns prepared steps; records how many messages it saw each call."""
    def __init__(self, steps):
        self.steps = list(steps)
        self.seen = []
    def __call__(self, messages):
        self.seen.append(len(messages))
        step = self.steps.pop(0)
        return step(messages) if callable(step) else step

def agent(model, question, max_steps=5):
    messages = [{"role": "user", "content": question}]
    for step in range(1, max_steps + 1):
        out = model(messages)
        if out["type"] == "text":
            return out["text"]
        res = run_tool(out)
        print(f"  step {step}: {out['name']}({out['args']}) -> {'ERROR ' if res['is_error'] else ''}{res['content']}")
        messages += [{"role": "assistant", "content": json.dumps(out)},
                     {"role": "tool", "content": res["content"]}]
    raise RuntimeError(f"step limit {max_steps} reached")

def call(name, **args):
    return {"type": "tool_call", "name": name, "args": args}

def text(t):
    return {"type": "text", "text": t}

print("1. one tool call")
m = ScriptedModel([call("get_order", order_id="A-100"),
                   lambda msgs: text("Order A-100 is " + json.loads(msgs[-1]["content"])["status"] + ".")])
print(" ", agent(m, "Where is A-100?"), "| model calls:", len(m.seen), "| messages seen:", m.seen)

print("2. error returned to the model, then fixed")
m = ScriptedModel([call("get_order", order_id="A-999"),
                   call("get_order", order_id="A-101"),
                   text("A-101 is new.")])
print(" ", agent(m, "Status of the order?"))

print("3. unknown tool")
m = ScriptedModel([call("delete_order", order_id="A-100"), text("I cannot delete orders.")])
print(" ", agent(m, "Delete A-100"))

print("4. step limit")
m = ScriptedModel([call("add", a=1, b=1)] * 10)
try:
    agent(m, "loop forever", max_steps=3)
except RuntimeError as e:
    print("  ", e)
```

```text
1. one tool call
  step 1: get_order({'order_id': 'A-100'}) -> {"status": "shipped", "total": 40.0}
  Order A-100 is shipped. | model calls: 2 | messages seen: [1, 3]
2. error returned to the model, then fixed
  step 1: get_order({'order_id': 'A-999'}) -> ERROR KeyError: 'A-999'
  step 2: get_order({'order_id': 'A-101'}) -> {"status": "new", "total": 15.5}
  A-101 is new.
3. unknown tool
  step 1: delete_order({'order_id': 'A-100'}) -> ERROR unknown tool: delete_order
  I cannot delete orders.
4. step limit
  step 1: add({'a': 1, 'b': 1}) -> 2
  step 2: add({'a': 1, 'b': 1}) -> 2
  step 3: add({'a': 1, 'b': 1}) -> 2
   step limit 3 reached
```

### Walkthrough

- Scenario 1: the model is called twice. The first time it sees 1 message (the question) and asks for `get_order`; the second time it sees 3 messages — the question, its own request and the result — and answers with text (`messages seen: [1, 3]`). The result got into the history: the model remembers nothing between calls, as in [module 03](../03-llm-apis/basics.en.md).
- Scenario 2: the request for order `A-999` caused a `KeyError` but the program did not crash: the error returned to the model as the string `ERROR KeyError: 'A-999'` and the next step asked for `A-101`. If the exception had left `run_tool` the whole dialog would have been cut off; as data, an error lets a model correct itself.
- Scenario 3: the model asked for `delete_order` which is not in `TOOLS`. The program answered `unknown tool` and the model said it cannot delete. The list of tools is the only boundary of abilities: a model will not execute anything absent from the dictionary. That is why dangerous functions are not put into `TOOLS` without checks.
- Scenario 4: the model requests `add` in a loop forever. After three steps `agent` threw `RuntimeError: step limit 3 reached`. Without a limit such a loop would spend money and time until the request quota ends.

## When to use what

| Approach | What it gives | When |
|---|---|---|
| tool use | fresh data and actions from a program | help desks, search, calculations |
| data right in the prompt | simpler, no loop | there is little data and it is known in advance |
| document search ([module 07](../07-rag/basics.en.md)) | knowledge from a large corpus | questions about documentation |
| a structured answer ([module 04](../04-structured-output/basics.en.md)) | data from text | fields are needed, not actions |
| a rigid scenario in code | predictability | the steps are known in advance |

Comparison: tools are like a public API called by an unreliable client. Everything that applies to an API (argument checks, permissions, limits) applies to tools too: a model should not be trusted more than a third-party client. If the order of steps is known in advance, plain code is more reliable and cheaper than a model choosing steps.

## Try it yourself

1. Call `run_tool(call("add", a="2", b=3))`. What is returned and why?
2. Add an extra argument `c=1` to the `add` call. What does the model get?
3. Run `agent` with `max_steps=1` and the script "a call, then text". How does it end?

<details>
<summary>Answers</summary>

1. `{'is_error': True, 'content': 'TypeError: can only concatenate str (not "int") to str'}`: a schema in a description does not protect by itself, the program checks argument types (see [module 04](../04-structured-output/basics.en.md)).
2. The error `TypeError: <lambda>() got an unexpected keyword argument 'c'` and the model can repeat the call without `c`.
3. `RuntimeError: step limit 1 reached`: one step went to a tool call and none were left for the final answer. The limit counts model calls and is chosen with a margin.

</details>

## Summary

- A tool is a name, a description and an argument schema; from the description a model decides when to call it.
- A model only requests a call and the program executes it; the `TOOLS` list is the boundary of abilities.
- The loop: a model call, running a tool, the result into the history, repeat until text.
- Errors are returned to a model as data and the number of steps is limited.
- Call arguments are checked like any external input.

**Next:** a tool can find data by an exact identifier but how to find the right text by meaning when there is no identifier? That is the job of vector representations — in the module [Embeddings](../06-embeddings/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Structured output](../04-structured-output/overview.en.md)

## Sources

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [Function calling — OpenAI](https://platform.openai.com/docs/guides/function-calling)
