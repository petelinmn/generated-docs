---
title: "Evals: basics"
lang: en
track: llm
kind: module
doc: basics
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-24
---

# Evals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 02](../02-prompt-engineering/advanced.en.md#iteration-and-evaluation). The code was run on Python 3.15; the predictions in the examples are set by hand.

## What this module is about

A prompt was changed and three examples started answering better. But did it get better overall or did other requests get worse? Without measurement this is decided by eye. Evaluation (evals) is a set of examples with an expected result, a metric and a run that turns "seems better" into a number and a list of failures. The module shows a dataset, the metrics of exact match and containment, a split into a tuning set and a held-out set, and a comparison of two versions of a system. The running example is the ticket classifier from [module 02](../02-prompt-engineering/basics.en.md). It builds on [module 02](../02-prompt-engineering/basics.en.md) (a prompt is changed in iterations and its versions must be compared) and [module 04](../04-structured-output/basics.en.md) (an answer format can be checked by code); dictionaries and functions are from the [Python track](../../../python/modules/03-control-flow-and-functions/basics.en.md).

By the end of the module the reader can:

- assemble a dataset from real queries and edge cases;
- choose a metric for the answer type and name its weak spots;
- compute the share of correct answers and the list of failures;
- split data into a tuning set and a held-out set;
- compare two versions of a system and see a regression.

## The dataset

Each case is an input and an expected result (or a criterion). Take real queries, edge cases and previously found errors. 20–50 cases are enough to start; grow as you find more.

## Metrics

| Metric | When it fits |
|---|---|
| Exact match | short answers, classes |
| Containment | the answer may be inside a sentence |
| Format check | JSON, schema ([module 04](../04-structured-output/overview.en.md)) |
| Rules and code | numbers, links, forbidden words |
| An LLM judge | free text ([advanced theory](advanced.en.md)) |

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower())

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"q": "capital of France", "gold": "Paris"},
    {"q": "2+2", "gold": "4"},
    {"q": "largest planet", "gold": "Jupiter"},
]
PREDS = ["paris", "The answer is 4.", "Saturn"]

for name, fn in (("exact", exact), ("contains", contains)):
    hits = [fn(p, d["gold"]) for p, d in zip(PREDS, DATASET)]
    print(name, hits, round(sum(hits) / len(hits), 2))
```

```text
exact [True, False, False] 0.33
contains [True, True, False] 0.67
```

The answer "The answer is 4." is correct in meaning, but strict matching rejected it; `Saturn` is wrong under any metric. Normalization (case, whitespace) removes false failures.

## A run

1. For each case get the system's answer.
2. Score it with the metric.
3. Reduce to a number and a list of failures.
4. Look at the failures by eye: is the error in the system or in the dataset?

## Common beginner mistakes

- ❌ One metric for everything → ✅ a metric for the task.
- ❌ Not looking at failures → ✅ review them manually.
- ❌ The same set for tuning and for final evaluation → ✅ a separate held-out set.

## An analogy: a test instead of "he seems to have learned"

A teacher who judges a class by two top students at the board will be wrong. A test with the same tasks for everybody gives a number and a list of those who did not cope. But if students saw the tasks in advance the result is worthless: the final check needs tasks that were absent during preparation. An evaluation dataset is a test for a system; the held-out set is tasks hidden until the end.

```mermaid
flowchart LR
    D[dataset] --> S1[split]
    S1 --> DEV[dev: tune the prompt]
    S1 --> TEST[test: report only]
    DEV --> R[run the system]
    TEST --> R
    R --> M[metric per case]
    M --> N[number + failures]
    N -->|inspect by eye| F[fix system or dataset]
```

## A scenario: comparing two versions of a classifier

The dataset has six requests with an expected category. The first three are the tuning set (`DEV`) and the rest the held-out set (`TEST`). `system_v1` and `system_v2` are two versions of a system which use rules instead of a model (so the output is reproducible); in reality a model call with different prompts would stand here. Two metrics: `exact` (after normalization the answer matched fully) and `contains` (the expected word is contained in the answer). The script `evals.py` uses only the standard library (Python 3.13):

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower().rstrip("."))

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"id": 1, "q": "Where is my parcel?", "gold": "delivery"},
    {"id": 2, "q": "I want my money back", "gold": "refund"},
    {"id": 3, "q": "Cannot log in", "gold": "account"},
    {"id": 4, "q": "Parcel arrived broken, refund please", "gold": "refund"},
    {"id": 5, "q": "Reset my password", "gold": "account"},
    {"id": 6, "q": "When will it arrive?", "gold": "delivery"},
]
DEV, TEST = DATASET[:3], DATASET[3:]      # tune on DEV, report on TEST

# two stand-ins for "the system" (prompt v1 and v2); real ones would call a model
def system_v1(q):
    q = q.lower()
    if "parcel" in q or "arrive" in q: return "The category is delivery."
    if "money" in q or "refund" in q:   return "refund"
    return "account"

def system_v2(q):
    q = q.lower()
    if "refund" in q or "money" in q:   return "refund"
    if "parcel" in q or "arrive" in q:  return "delivery"
    return "account"

def run(system, cases, metric):
    results = [(c["id"], metric(system(c["q"]), c["gold"])) for c in cases]
    score = sum(ok for _, ok in results) / len(results)
    failures = [i for i, ok in results if not ok]
    return round(score, 2), failures

for name, system in (("v1", system_v1), ("v2", system_v2)):
    for metric in (exact, contains):
        print(f"{name} {metric.__name__:8} dev={run(system, DEV, metric)} test={run(system, TEST, metric)}")

print("normalize:", repr(normalize("  Refund. ")), exact("Refund.", "refund"))
print("change v1 -> v2, contains on all cases:", round(run(system_v2, DATASET, contains)[0] - run(system_v1, DATASET, contains)[0], 2))
```

```text
v1 exact    dev=(0.67, [1]) test=(0.33, [4, 6])
v1 contains dev=(1.0, []) test=(0.67, [4])
v2 exact    dev=(1.0, []) test=(1.0, [])
v2 contains dev=(1.0, []) test=(1.0, [])
normalize: 'refund' True
change v1 -> v2, contains on all cases: 0.17
```

### Walkthrough

- Version 1 on the tuning set: by `exact` 0.67, the failure is case 1: the system answered "The category is delivery." while "delivery" was expected. By `contains` the same case is counted: 1.0. The same system gets different scores depending on the metric so the metric is chosen by the answer format (or the format is achieved in the prompt — [module 04](../04-structured-output/basics.en.md)).
- On the held-out set version 1 is worse: `contains` 0.67, the failure is case 4 ("Parcel arrived broken, refund please"): the rule with the word `parcel` fired before the refund rule. On the tuning set this error was not visible — that is why a separate held-out set is kept. Evaluation on the same examples that were used for tuning overstates the result.
- Version 2 swapped the rules and answers in one word: 1.0 by both metrics on both sets. The line "change v1 -> v2" shows the growth on the whole dataset: 0.17. Exactly such a number and not a feeling decides whether to roll out a change; growth on one set with a drop on another would be a regression.
- The metric `contains` is softer but also coarser: the answer "no refund possible" also contains the word `refund` (see "Try it yourself"). So after a run the lists of failures and successes are looked at by eye: the error can be in the system, in the dataset or in the metric. Normalization (`normalize`) removes false failures caused by case, spaces and a final period.

## When to use what

| Metric | Suits | Weak spot |
|---|---|---|
| exact match | classes, short answers | rejects a correct answer in another form |
| containment | an answer inside a sentence | counts an answer with a negation |
| format and schema check | JSON, fields | does not check meaning |
| rules and code | numbers, links, forbidden words | do not cover nuances |
| a model judge ([advanced level](advanced.en.md)) | free text | itself errs, costs money |
| manual review | small sets, disputed cases | does not scale |

Comparison: a set of evals for a system with a model is the same as a set of autotests for code. It catches regressions at each prompt change or model change but unlike unit tests a model's answer is non-deterministic so the share of correct answers is evaluated and not "green/red". Code tests are in the [Python track](../../../python/modules/12-testing-pytest/basics.en.md).

## Try it yourself

1. Check `contains("no refund possible", "refund")`. What is returned and what does it say about the metric?
2. Compute `run(system_v1, DATASET, exact)` and `run(system_v2, DATASET, exact)` on the whole dataset.
3. Call `run(system_v1, [], exact)`. What happens?

<details>
<summary>Answers</summary>

1. `True`: the word is there although the meaning is opposite. The containment metric does not understand a negation so such answers need a stricter check or a judge.
2. `(0.5, [1, 4, 6])` and `(1.0, [])`: version 1 gives the right answer only in three cases of six under strict match, version 2 in all.
3. `ZeroDivisionError`: division by the number of cases. An empty dataset is a configuration error and it is better to check it explicitly than to get an accidental result.

</details>

## Summary

- An evaluation is a dataset, a metric and a run; the result is a number and a list of failures.
- A metric is chosen for the answer type and its weak spots are known.
- Tuning is done on one set and the result is checked on another.
- Each prompt or model change is compared with the previous version on the same set.
- Failures are viewed by eye: the error may be in the dataset or the metric.

**Next:** evaluation works with a ready-made model over an API but data sometimes cannot be sent outside and costs grow. Running models on your own machines is in the module [Local models](../11-local-models/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- In the Claude track: [Evals](../../../claude/modules/14-evals/overview.en.md)

## Sources

- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
- [re — Python documentation](https://docs.python.org/3/library/re.html)
