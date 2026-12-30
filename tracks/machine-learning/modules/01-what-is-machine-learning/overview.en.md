---
title: "What machine learning is"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 01-what-is-machine-learning
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# What machine learning is

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Machine learning is getting a rule from examples. Instead of writing conditions by hand, a program is given data with known answers, it picks the numbers at which the answers match and then applies them to new cases.

## Key ideas

- A model is a function with adjustable numbers.
- Training picks those numbers from examples.
- Quality is measured only on data the model has not seen.
- There is always a simple baseline to compare with.
- No pattern in the data means no result.

## Minimal example

```python
from sklearn.linear_model import LogisticRegression

model = LogisticRegression().fit(X_train, y_train)
print(model.score(X_test, y_test))
```

## When you need it

- ✅ The rule is hard to write by hand but there are many answered examples.
- ❌ The rule is known exactly (a tax, a conditional discount) — write code.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | tasks, learning from examples, checking on new data, a baseline |
| [2. Advanced](advanced.en.md) | framing the problem, kinds of learning, the project cycle |
| [3. Expert](expert.en.md) | generalization and limits, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 01-what-is-machine-learning level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 01-what-is-machine-learning level 6` |

## Related materials

- Next: [02 · The math minimum](../02-math-minimum/overview.en.md)
- [LLM](../../../llm/overview.en.md) — ready-made large models
