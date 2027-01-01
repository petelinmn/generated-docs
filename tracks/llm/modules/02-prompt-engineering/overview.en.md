---
title: "Prompt engineering"
lang: en
track: llm
kind: module
doc: overview
slug: 02-prompt-engineering
part: 1
levels: [1, 2, 3, 4]
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Prompt engineering

🌐 [Русский](overview.ru.md) · **English**

> A prompt is the interface to a model: the clearer the role, task, format and examples, the more predictable the result; prompt quality is measured, not guessed.

## In short

**Prompt engineering** is designing the model's input: instructions, context, examples and the answer format. A good prompt is clear, specific, separates data from instructions and is tested on a set of cases. It is not "magic spells" but engineering: hypothesis, edit, measurement.

## Key ideas

- **Clarity beats cleverness:** write as you would explain the task to a new colleague.
- **Role and context:** who answers, for whom and why.
- **Examples (few-shot)** show a format better than a description.
- **The answer format is set explicitly:** JSON, a list, one word.
- **Data is separated from instructions:** delimiters and tags.
- **Step-by-step reasoning** helps on hard tasks.
- **A prompt is tested:** a set of cases and a metric, not one lucky impression.

## Minimal example

```python
from string import Template

PROMPT = Template(
    "You are a $role.\n"
    "Task: $task\n"
    "Answer in $fmt.\n"
    "If the answer is not in the text, reply exactly: UNKNOWN.\n"
    "<text>\n$text\n</text>"
)

print(PROMPT.substitute(role="support analyst", task="classify the ticket as bug, question or request",
                        fmt="one word", text="The export button crashes the app."))
try:
    PROMPT.substitute(role="analyst")
except KeyError as e:
    print("missing field:", e)
```

```text
You are a support analyst.
Task: classify the ticket as bug, question or request
Answer in one word.
If the answer is not in the text, reply exactly: UNKNOWN.
<text>
The export button crashes the app.
</text>
missing field: 'task'
```

The template fixes the role, the task, the format, a rule for a missing answer and a tag for the data. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| The answer format is unstable | clarify the format, add examples |
| Data the model does not have is needed | provide it in the context instead of asking it to recall |
| The task is solved by code | do not use a model |
| A format guarantee is needed | structured output and a check in code ([module 03](../03-llm-apis/overview.en.md)) |

- ❌ Do not add threats and capital letters "just in case": measure the effect.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | prompt structure, role, format, few-shot |
| [2. Advanced theory](advanced.en.md) | reasoning, delimiters, iteration, evaluation |
| [3. Expert theory](expert.en.md) | a reference of techniques, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn llm 02-prompt-engineering level 5` |
| 6. Tests | not created yet — `/learn llm 02-prompt-engineering level 6` |

## Related materials

- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md)
- Next: [03 · Working with the API](../03-llm-apis/overview.en.md)
- In the Claude track: [Prompt engineering for Claude](../../../claude/modules/03-prompt-engineering/overview.en.md)
- [02 · Prompts and structured output (.NET AI)](../../../dotnet-ai/modules/02-prompts-and-structured-output/overview.en.md)
