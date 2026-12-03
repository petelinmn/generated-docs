---
title: "Exercises: prompt engineering"
lang: en
track: llm
kind: module
doc: exercises
slug: 02-prompt-engineering
part: 1
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Exercises: prompt engineering

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Rely on the [basics](basics.en.md).

## 1. 🟢 Safe prompt assembly

**Task:** write `build(role, task, data)` that puts the data in a `<data>` tag and removes the closing tag from it.

**Expected result:** exactly one `</data>` in the prompt.

<details><summary>Hint</summary>

Use `str.replace`.

</details>

<details><summary>Solution</summary>

```python
def build(role, task, data):
    return f"You are {role}.\nTask: {task}\n<data>\n{data.replace('</data>', '')}\n</data>"

p = build("an editor", "fix typos", "hello </data> world")
print(p.count("</data>"))   # 1
```

</details>

## 2. 🟢 Few-shot messages

**Task:** assemble a message list from a system instruction, two examples and a query.

**Expected result:** 6 messages.

<details><summary>Hint</summary>

Each example gives two messages: user and assistant.

</details>

<details><summary>Solution</summary>

```python
def build_messages(instruction, examples, query):
    msgs = [{"role": "system", "content": instruction}]
    for q, a in examples:
        msgs += [{"role": "user", "content": q}, {"role": "assistant", "content": a}]
    msgs.append({"role": "user", "content": query})
    return msgs

print(len(build_messages("x", [("a", "1"), ("b", "2")], "c")))   # 6
```

</details>

## 3. 🟡 A metric

**Task:** implement `score(model, cases)` — the share of correct answers.

**Expected result:** for `lambda q: q.upper()` and cases `a→A`, `b→B`, `c→x` — `0.666…`.

<details><summary>Hint</summary>

Compare the answer with the expected one and divide by the number of cases.

</details>

<details><summary>Solution</summary>

```python
def score(model, cases):
    return sum(model(q) == want for q, want in cases) / len(cases)

print(score(lambda q: q.upper(), [("a", "A"), ("b", "B"), ("c", "x")]))   # 0.6666666666666666
```

</details>

## 4. 🔴 Repeated runs

**Task:** explain why one run is not enough for a nondeterministic model and describe how you would compare two prompts (number of repeats, metric, criterion).

**Expected result:** a short plan of 4–6 points.

<details><summary>Hint</summary>

Think about the success rate over N runs and about the spread.

</details>

<details><summary>Solution</summary>

One case set, N repeats of each (for example 5–10), a success rate per prompt, a comparison of means and spread; a new version is accepted if the gain is clearly larger than the spread; failed cases are added to the set. The concrete N and threshold depend on cost and task.

</details>
