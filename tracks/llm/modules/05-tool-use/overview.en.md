---
title: "Tool use"
lang: en
track: llm
kind: module
doc: overview
slug: 05-tool-use
part: 1
levels: [1, 2, 3, 4]
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-07
---

# Tool use

🌐 [Русский](overview.ru.md) · **English**

> A model does not perform actions itself: it asks for a tool to be called, and your code calls it and returns the result.

## In short

**Tool use** (function calling) lets a model request external actions: search, calculation, a database query. You describe the tools (name, purpose, argument schema), the model returns a call request, **your code** executes it and sends the result back; the loop runs until the model answers with text.

## Key ideas

- **A model only asks:** your code always executes.
- **A tool description** is a prompt: the model decides by it what to call.
- **The loop:** request → call → result → answer.
- **Tool errors are returned to the model** as data so it can correct itself.
- **A step limit** protects against an endless loop.
- **Arguments cannot be trusted:** they are checked like user input.
- **Dangerous actions** need a human's confirmation.

## Minimal example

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

The stub model requested `add`, the code executed the call and returned the result, then the model answered with text. Errors (`TypeError`, an unknown tool) were returned as data. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| Fresh data or exact calculation is needed | a tool |
| The answer is entirely in text | no tool needed |
| Only a format is needed | [structured output](../04-structured-output/overview.en.md) |

- ❌ Do not give tools more rights than the task needs.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | tool description, the loop, results |
| [2. Advanced theory](advanced.en.md) | errors, limits, security, multiple calls |
| [3. Expert theory](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 05-tool-use level 5` |
| 6. Tests | not created yet — `/learn llm 05-tool-use level 6` |

## Related materials

- Before: [03 · Working with the API](../03-llm-apis/overview.en.md), [04 · Structured output](../04-structured-output/overview.en.md)
- Next: [06 · Embeddings](../06-embeddings/overview.en.md)
- In the Claude track: [Tool use](../../../claude/modules/07-tool-use/overview.en.md)
- Security: [16 · LLM security](../16-security/overview.en.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.en.md)
- [Agent frameworks](../../libraries/agent-frameworks/overview.en.md)
- [Recipe: an agent with tools](../../recipes/agent-with-tools/overview.en.md)
- [03 · Tool calling (.NET AI)](../../../dotnet-ai/modules/03-tool-calling/overview.en.md)
