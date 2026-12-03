---
title: "Exercises: RAG"
lang: en
track: llm
kind: module
doc: exercises
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# Exercises: RAG

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers.

## 1. 🟢 A prompt with sources

**Task:** write `build_prompt(question, sources)` that puts sources into tags with identifiers.

**Expected result:** the text contains `[d1] ...` and `<sources>`.

<details><summary>Hint</summary>

Use `join`.

</details>

<details><summary>Solution</summary>

```python
def build_prompt(question, sources):
    body = "\n".join(f"[{i}] {t}" for i, t in sources.items())
    return f"<sources>\n{body}\n</sources>\nQuestion: {question}"

print(build_prompt("Why?", {"d1": "Because."}))
```

</details>

## 2. 🟢 Recall

**Task:** implement `recall_at_k(results, gold, k)`.

**Expected result:** `0.5` for two queries where the correct document is in the top 1 for only one.

<details><summary>Hint</summary>

Count hits and divide by the number of queries.

</details>

<details><summary>Solution</summary>

```python
def recall_at_k(results, gold, k):
    return sum(g in r[:k] for r, g in zip(results, gold)) / len(gold)

print(recall_at_k([["a", "b"], ["c", "a"]], ["a", "a"], 1))   # 0.5
print(recall_at_k([["a", "b"], ["c", "a"]], ["a", "a"], 2))   # 1.0
```

</details>

## 3. 🟡 Refusal on empty retrieval

**Task:** make `answer(question, ids, model)` not call the model if `ids` is empty.

**Expected result:** `I do not know` and the model is not called.

<details><summary>Hint</summary>

Check `if not ids` before the call.

</details>

<details><summary>Solution</summary>

```python
calls = []

def answer(question, ids, model):
    if not ids:
        return "I do not know"
    return model(question, ids)

def model(q, ids):
    calls.append(q)
    return "answer"

print(answer("q", [], model), calls)       # I do not know []
print(answer("q", ["d1"], model), calls)   # answer ['q']
```

</details>

## 4. 🔴 Source deduplication

**Task:** remove duplicate chunks while keeping the order.

**Expected result:** `['a', 'b', 'c']` for `['a', 'b', 'a', 'c', 'b']`.

<details><summary>Hint</summary>

Python dicts keep insertion order.

</details>

<details><summary>Solution</summary>

```python
def dedupe(items):
    return list(dict.fromkeys(items))

print(dedupe(["a", "b", "a", "c", "b"]))   # ['a', 'b', 'c']
```

</details>
