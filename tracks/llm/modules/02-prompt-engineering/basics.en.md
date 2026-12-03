---
title: "Prompt engineering: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Prompt engineering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md). The fragments were run on Python 3.15 without a network; a stub stands in for the model.

## What a prompt consists of

| Part | Purpose |
|---|---|
| Role | sets the point of view and tone |
| Task | what exactly to do |
| Context | data and constraints the model does not have |
| Examples | show the desired input and output |
| Format | how to shape the answer |
| A rule for uncertainty | what to do if there is no answer |

The template from the overview assembles these parts; a missing field raises an error at once instead of sending an incomplete prompt.

## Clear instructions

- Say **what** to do, not only what not to do.
- State the audience, length and format.
- One task per prompt; complex ones as a chain of steps.
- Give criteria: "answer in one word from the list: bug, question, request".

## Examples (few-shot)

A few "input — output" pairs convey the format and the category boundaries. The pairs go into the message history:

```python
EXAMPLES = [
    ("The app crashes on login", "bug"),
    ("How do I change my password?", "question"),
    ("Please add dark mode", "request"),
]

def build_messages(instruction, examples, query):
    messages = [{"role": "system", "content": instruction}]
    for text, label in examples:
        messages.append({"role": "user", "content": text})
        messages.append({"role": "assistant", "content": label})
    messages.append({"role": "user", "content": query})
    return messages

msgs = build_messages("Classify the ticket: bug, question or request. One word.", EXAMPLES, "Export fails with error 500")
for m in msgs:
    print(f'{m["role"]:9} {m["content"]}')
print("messages:", len(msgs))
```

```text
system    Classify the ticket: bug, question or request. One word.
user      The app crashes on login
assistant bug
user      How do I change my password?
assistant question
user      Please add dark mode
assistant request
user      Export fails with error 500
messages: 8
```

Examples should be varied and cover edge cases; identical examples "train" the model toward one answer.

## System message and user message

The system message sets permanent rules and the role, the user message is the concrete request. How exactly the system part is passed depends on the API ([module 03](../03-llm-apis/overview.en.md)).

## Common beginner mistakes

- ❌ A vague "do it well" → ✅ criteria and a format.
- ❌ Everything in one paragraph → ✅ sections and tags.
- ❌ Checking on one example → ✅ a set of cases.
- ❌ Asking the model to recall facts → ✅ provide them in the context.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md)

## Sources

- [Prompt engineering overview — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview)
- [Language Models are Few-Shot Learners (Brown et al., 2020)](https://arxiv.org/abs/2005.14165)
