---
title: "Tool use: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Tool use: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## A step limit

A model can call tools endlessly. The loop is always bounded by a number of steps (and, where possible, by time and cost):

```python
def agent(model, max_steps):
    for step in range(1, max_steps + 1):
        if model(step) == "final":
            return f"finished at step {step}"
    raise RuntimeError(f"step limit {max_steps} reached")

print(agent(lambda s: "final" if s == 2 else "tool", 5))
try:
    agent(lambda s: "tool", 3)   # a model that never stops calling tools
except RuntimeError as e:
    print(e)
```

```text
finished at step 2
step limit 3 reached
```

## Argument checking

The arguments are produced by the model, and data in the context influences it too. Check types, ranges and permissions as for user input. Do not substitute arguments into SQL or shell commands directly.

## Security

- Give tools the minimum rights.
- Dangerous actions (deletion, payment, sending) are confirmed by a human.
- Tool results are untrusted data: they may contain **prompt injection** ([module 02](../02-prompt-engineering/advanced.en.md#separating-data-from-instructions)).
- Log the calls.

## Multiple calls

A model may request several independent calls at once; they can be executed in parallel and all the results returned together (details depend on the provider).

## Best practices

- Few tools with clear boundaries.
- Clear names and descriptions.
- Short results: large answers eat the window ([module 01](../01-how-llms-work/basics.en.md#the-context-window)).
- Tests with a stub model.

## Common mistakes

- ❌ No step limit → ✅ a limit.
- ❌ Trusting arguments → ✅ check them.
- ❌ Huge results in the context → ✅ shorten them.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
