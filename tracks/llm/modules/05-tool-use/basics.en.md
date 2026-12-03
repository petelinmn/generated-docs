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
updated: 2026-12-03
---

# Tool use: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 03](../03-llm-apis/overview.en.md). The model in the examples is a scripted stub; no network was called, the code was run on Python 3.15.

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [04 · Structured output](../04-structured-output/overview.en.md)

## Sources

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [Function calling — OpenAI](https://platform.openai.com/docs/guides/function-calling)
