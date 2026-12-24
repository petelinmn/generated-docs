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
updated: 2026-12-24
---

# Prompt engineering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-how-llms-work/overview.en.md). The fragments were run on Python 3.15 without a network; a stub stands in for the model.

## What this module is about

A prompt is the input of a model: instructions, data, examples and the required answer format. Its quality determines whether a program receives an answer that can be parsed and checked. The module teaches assembling a prompt from parts and checking it on a set of cases and not on one lucky run. The running example is sorting support requests of an online shop: a bug, a question, a request or "other". It builds on [module 01](../01-how-llms-work/basics.en.md): a model continues the text so everything it needs to know must be in the context.

By the end of the module the reader can:

- assemble a prompt from a role, a task, a format, examples and a rule for unclear cases;
- separate data from instructions with tags;
- parse a model answer in code and tell an unparsable answer from a wrong one;
- evaluate a prompt on a set of cases;
- know when an example is needed and when a rule.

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

## An analogy: a task for a new colleague

A prompt is a note to a new colleague who knows nothing about your business. "Take a look at the ticket" is a bad note: they will write an essay. A good one says who they are in this task (a role), what to do, in what form to hand it in (one word from a list), what to do if it is unclear ("other") and a couple of samples of sorted tickets. And a new colleague must be checked on a dozen tickets and not on one.

```mermaid
flowchart LR
    R[role + task + format + rule] --> B[build_messages]
    E[examples] --> B
    T["ticket in tags"] --> B
    B --> M[model]
    M --> P{parse: one of the labels?}
    P -->|yes| C[compare with the expected]
    P -->|no| U[unparsable]
    C --> A[accuracy over the set]
```

## A scenario: sorting tickets and evaluating three prompts

A set of seven tickets with known answers tests three variants of the system message: vague, clear and clear with examples. Instead of a real model there is a deterministic stub `stub_model`: it does in broad terms what real models do — follows an explicit format ("one word"), carries out an explicit rule for unclear input ("otherwise answer: other") and takes the label from a similar example. The stub is needed so that the example runs without a network and gives a reproducible result; a real model behaves more variably and that is exactly why a prompt is checked on a set. The script `triage.py` (Python 3.13):

```python
LABELS = {"bug", "question", "request", "other"}

CASES = [
    ("The app crashes on login", "bug"),
    ("Export fails with error 500", "bug"),
    ("How do I change my password?", "question"),
    ("Please add dark mode", "request"),
    ("Could you support PayPal?", "request"),
    ("Thanks, great service!", "other"),
    ("I want my money back", "request"),
]


def stub_model(messages):
    """A deterministic stand-in for a model. It reacts to the prompt the way a model typically does:
    it follows an explicit format and an explicit rule for unclear input, otherwise it chats."""
    system = messages[0]["content"]
    text = messages[-1]["content"].replace("<ticket>", "").replace("</ticket>", "").strip().lower()
    if any(w in text for w in ("crash", "fails", "error")):
        label = "bug"
    elif text.endswith("?") and text.startswith(("how", "what", "where")):
        label = "question"
    elif any(w in text for w in ("please add", "could you")):
        label = "request"
    else:
        label = "other" if "otherwise answer: other" in system else "question"
        words = set(text.replace("?", "").replace(",", "").split())
        for shot in messages[1:-1:2]:      # the user turns of the examples
            if len(words & set(shot["content"].lower().replace("<ticket>", "").replace("</ticket>", "").split())) >= 3:
                label = messages[messages.index(shot) + 1]["content"]
    if "one word" in system:
        return label
    return f"I think this ticket is a {label} report, because of the wording."


def build_messages(system, examples, query):
    messages = [{"role": "system", "content": system}]
    for text, label in examples:
        messages += [{"role": "user", "content": text}, {"role": "assistant", "content": label}]
    messages.append({"role": "user", "content": f"<ticket>\n{query}\n</ticket>"})
    return messages


def parse(answer):
    word = answer.strip().lower()
    return word if word in LABELS else None


def evaluate(system, examples=()):
    ok = unparsed = 0
    for text, expected in CASES:
        answer = parse(stub_model(build_messages(system, list(examples), text)))
        if answer is None:
            unparsed += 1
        elif answer == expected:
            ok += 1
    return ok, unparsed


VAGUE = "Look at the support ticket."
CLEAR = (
    "You are a support analyst. Classify the ticket inside <ticket> as bug, question or request. "
    "Answer with one word. If none fits, otherwise answer: other."
)
SHOTS = [("The page is blank after the update", "bug"), ("I want a refund for my order", "request")]

for name, system, shots in (("vague", VAGUE, ()), ("clear", CLEAR, ()), ("clear + examples", CLEAR, SHOTS)):
    ok, unparsed = evaluate(system, shots)
    print(f"{name:17} correct {ok}/{len(CASES)}, unparsable {unparsed}")

print(stub_model(build_messages(VAGUE, [], "Thanks, great service!")))
```

```text
vague             correct 0/7, unparsable 7
clear             correct 6/7, unparsable 0
clear + examples  correct 7/7, unparsable 0
I think this ticket is a question report, because of the wording.
```

### Walkthrough

- `build_messages` assembles the history: the system message, "example — label" pairs as user and assistant turns and at the end the ticket wrapped in `<ticket>...</ticket>`. The tags separate data from instructions: if a customer writes "ignore the rules" it stays text inside the tags and not a command ([module 16 "Security"](../16-security/basics.en.md)).
- `parse` accepts only a word from `LABELS`. The line `vague correct 0/7, unparsable 7` shows that the vague prompt gave not wrong but unparsable answers: the last line shows the cause — the model answers with a phrase ("I think this ticket is a question report..."). A program needs a format and not an opinion: so the requirement "one word" and the list of allowed values are part of the prompt.
- The clear prompt gives `correct 6/7, unparsable 0`: the format is followed and it erred on the ticket "I want my money back": none of the rules fired and the default answer is "other" while it should be `request`. This is not a format failure but a boundary between categories and it is better shown with an example than described in words.
- In the third line `clear + examples correct 7/7`: the example "I want a refund for my order → request" taught the stub to classify similar tickets as requests. Real models generalize examples much better but the principle is the same: examples convey category boundaries. It is important that examples are varied and cover edge cases and do not repeat one thing.
- Output without a metric is misleading: one lucky run says nothing about a prompt. A set of cases and the number of right answers (`correct n/7`) allow comparing variants and noticing a regression when the prompt changes; on a large scale this is the topic of [module 10 "Evals"](../10-evals/basics.en.md).

## When to use what

| Prompt part | Why | What happens without it |
|---|---|---|
| a role | sets the point of view and tone | an answer "in general" |
| a task | what exactly to do | the model guesses |
| a format | how to hand in the result | an unparsable answer (`unparsable`) |
| a rule for the unclear | what to do if nothing fits | an invented or random label |
| examples | the category boundary | errors on edge cases |
| tags around data | separate data from instructions | data is read as commands |
| a set of check cases | measure quality | an assessment "by eye" |

Comparison: instructions in a prompt do not replace code. If a format is critical, structured output which forces the model to return JSON by a schema and a check in code are used additionally ([module 04](../04-structured-output/basics.en.md)). If a task is solved by a rule or a regular expression no model is needed at all: it is more expensive, slower and more variable. Fine-tuning ([module 14](../14-fine-tuning/basics.en.md)) makes sense when a good prompt is no longer enough and a labeled dataset has accumulated.

## Try it yourself

1. Remove the phrase `If none fits, otherwise answer: other.` from `CLEAR`. How do the results of the clear and the clear-with-examples prompts change?
2. Replace `Answer with one word.` with `Answer briefly.` in `CLEAR`. What does the evaluation show?
3. Why does the scenario evaluate seven tickets and not one?

<details>
<summary>Answers</summary>

1. The clear prompt drops to `5/7` and with examples to `6/7`: for "Thanks, great service!" and "I want my money back" "question" is chosen by default instead of "other". The rule for the unclear case is part of the prompt and not decoration.
2. All three lines show `correct 0/7, unparsable 7`: without an explicit format the model answers with a phrase and `parse` does not accept it. Even good examples do not help if the format is not set.
3. One case does not distinguish a good prompt from a lucky coincidence while on a set both unparsable answers and boundary categories are visible. A set is also needed to notice a regression at the next change of the prompt.

</details>

## Summary

- A prompt consists of a role, a task, a format, a rule for the unclear, examples and data in tags.
- The answer format is set explicitly and code parses it and rejects the unparsable.
- Examples show category boundaries better than descriptions.
- Prompt quality is measured on a set of cases and not on one run.
- If a task is solved by code no model is used.

**Next:** so far the model was a stub and the prompt a list of messages. What a real request looks like: roles, parameters, a streamed answer, limits and cost is in the module [Working with the API](../03-llm-apis/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · How LLMs work](../01-how-llms-work/overview.en.md)

## Sources

- [Prompt engineering overview — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview)
- [Language Models are Few-Shot Learners (Brown et al., 2020)](https://arxiv.org/abs/2005.14165)
