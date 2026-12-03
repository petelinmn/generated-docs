---
title: "Evals: advanced"
lang: en
track: llm
kind: module
doc: advanced
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-03
---

# Evals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## An LLM judge

For free text a judge model scores the answer by a rubric (a scale, criteria). It is cheap and scalable, but judges have biases: preference for longer answers, for the first position, for their own style. A check for positional bias is to run the comparison twice with the positions swapped:

```python
def judge_longer(question, a, b):
    # stand-in judge that prefers the longer text (a known bias of real judges)
    return "A" if len(a) >= len(b) else "B"

def judge_first(question, a, b):
    # stand-in judge with position bias: always picks the first answer
    return "A"

def compare(judge, question, a, b):
    # run twice with swapped positions; disagreement exposes position bias
    w1 = a if judge(question, a, b) == "A" else b
    w2 = b if judge(question, b, a) == "A" else a
    return w1 if w1 == w2 else "inconsistent"

print(compare(judge_longer, "q", "short", "a much longer answer"))
print(compare(judge_first, "q", "short", "a much longer answer"))
```

```text
a much longer answer
inconsistent
```

The "longer" judge is consistent but biased toward length; the "always first" judge gives `inconsistent`. These are stubs, not real judges; the point is the checking technique. Make the rubric concrete, calibrate the judge on examples scored by people and compare agreement.

## Regression thresholds

Save the metrics of the baseline version and block changes that worsen them by more than a tolerance:

```python
def regression_gate(baseline, candidate, max_drop=0.02):
    # fail the build if any metric drops by more than max_drop
    problems = []
    for metric, base in baseline.items():
        drop = base - candidate.get(metric, 0.0)
        if drop > max_drop:
            problems.append(f"{metric}: {base:.2f} -> {candidate.get(metric, 0.0):.2f}")
    return problems

base = {"exact": 0.80, "format_ok": 0.95}
print(regression_gate(base, {"exact": 0.79, "format_ok": 0.96}))
print(regression_gate(base, {"exact": 0.70, "format_ok": 0.96}))
print(regression_gate(base, {"exact": 0.80}))
```

```text
[]
['exact: 0.80 -> 0.70']
['format_ok: 0.95 -> 0.00']
```

A drop of `exact` from 0.80 to 0.70 is caught; a missing metric is counted as 0 and is also caught, which is intentionally strict.

## Statistics

A small set gives a noisy estimate: a difference of 1–2 cases may be random. Repeat runs with a nondeterministic model ([module 01](../01-how-llms-work/advanced.en.md#nondeterminism)), look at the spread, do not decide on a difference smaller than the noise.

## Evaluation by component

For RAG, retrieval recall and answer faithfulness separately ([module 07](../07-rag/advanced.en.md#evaluating-retrieval)); for agents, the trajectory ([module 08](../08-agents/advanced.en.md#evaluation)). That shows which node is broken.

## Best practices

- Version the dataset together with the prompts.
- Turn every found error into a case.
- Keep a held-out set.
- Run evals in CI.

## Common mistakes

- ❌ Trusting a judge without calibration → ✅ compare with people.
- ❌ Deciding on a one-case difference → ✅ account for noise.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Judging LLM-as-a-Judge with MT-Bench and Chatbot Arena (Zheng et al., 2023)](https://arxiv.org/abs/2306.05685)
- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
