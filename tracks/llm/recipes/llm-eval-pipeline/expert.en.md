---
title: "A prompt evaluation pipeline: expert"
lang: en
track: llm
kind: recipe
doc: expert
slug: llm-eval-pipeline
part: 2
tags: [evals, regression-testing, llm-as-judge, metrics, ci]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# A prompt evaluation pipeline: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## An LLM judge

```python
import json

RUBRIC = """Grade the answer. Reply with JSON {"pass": bool, "reason": str}.
Pass only if it states the refund period (5 working days) and promises nothing else."""


def judge(question, answer, model):
    raw = model(f"{RUBRIC}\n<question>{question}</question>\n<answer>{answer}</answer>")
    try:
        verdict = json.loads(raw)
        return bool(verdict["pass"]), verdict["reason"]
    except (json.JSONDecodeError, KeyError, TypeError):
        return False, "unreadable verdict"


def stub_judge(prompt):
    answer = prompt.split("<answer>")[1]
    ok = "5 working days" in answer and "free" not in answer
    return json.dumps({"pass": ok, "reason": "period stated" if ok else "period missing or extra promise"})


calibration = [("Refunds take 5 working days.", True), ("Soon.", False),
               ("5 working days, plus a free month.", False), ("It takes five business days.", True)]
agree = 0
for answer, human in calibration:
    verdict, reason = judge("When is my refund?", answer, stub_judge)
    agree += verdict == human
    print(verdict, human, answer)
print(f"agreement with humans: {agree}/{len(calibration)}")
print(judge("q", "a", lambda p: "Looks good!"))
```

```text
True True Refunds take 5 working days.
False False Soon.
False False 5 working days, plus a free month.
False True It takes five business days.
agreement with humans: 3/4
(False, 'unreadable verdict')
```

A judge is calibrated against human labels: here it rejected a correct answer worded differently (the stub matches text literally — a real model errs differently, but errs too). An unreadable verdict counts as a failure.

## A CI gate

```python
from evals import accuracy, diff, run
from models import v1, v2

baseline, candidate = run(v1), run(v2)
changes = diff(baseline, candidate)
critical = {"delete", "refund"}
reasons = []
if accuracy(candidate) < accuracy(baseline):
    reasons.append("accuracy dropped")
if critical & set(changes["broken"]):
    reasons.append(f"critical cases broke: {sorted(critical & set(changes['broken']))}")
print("BLOCK" if reasons else "PASS", reasons)
raise SystemExit(0)
```

```text
BLOCK ["critical cases broke: ['delete']"]
```

Block on regressions in critical cases, not only on the average.

## Dataset and judge rules

- Add every production failure to the dataset.
- Keep a held-out part the prompt is never tuned on.
- Version the dataset, prompt, model and parameters together with results.
- A judge rubric states concrete criteria, one per call.
- When comparing two answers swap their order: judges have position bias.
- Do not put personal data into the set unanonymised.

## Gotchas

- Optimising for the set is not the same as improving.
- A model alias may move to a new version between runs.
- A response cache saves money but hides instability.
- API errors must not silently count as wrong model answers — flag them separately.
- A metric without cost and latency is incomplete.

## Interview questions

<details><summary>1. What makes an eval?</summary>

Dataset, run, check, metric, comparison.

→ [basics](basics.en.md#the-dataset-and-the-run)

</details>

<details><summary>2. Why is average accuracy not enough?</summary>

Fixes and breakages can cancel out.

→ [basics](basics.en.md#comparing-versions)

</details>

<details><summary>3. What to check in the check itself?</summary>

That it does not reject correct answers on form.

→ [basics](basics.en.md#the-check-matters-too)

</details>

<details><summary>4. Why slices?</summary>

To see where exactly it is worse.

→ [advanced](advanced.en.md#slices)

</details>

<details><summary>5. What about a sampling model?</summary>

Repeat and account for variance.

→ [advanced](advanced.en.md#unstable-answers)

</details>

<details><summary>6. What does a wide interval show?</summary>

Too few cases to conclude.

→ [advanced](advanced.en.md#how-many-cases-are-enough)

</details>

<details><summary>7. How to check a judge?</summary>

Compare with human labels.

→ [expert](expert.en.md#an-llm-judge)

</details>

<details><summary>8. What is a held-out set?</summary>

Cases never used for tuning.

→ [expert](expert.en.md#dataset-and-judge-rules)

</details>

<details><summary>9. What is a judge's position bias?</summary>

Preferring an answer by its position.

→ [expert](expert.en.md#dataset-and-judge-rules)

</details>

<details><summary>10. How to count API errors?</summary>

Separately from quality.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [10 · Evals](../../modules/10-evals/overview.en.md)
- [02 · Prompt engineering](../../modules/02-prompt-engineering/overview.en.md)
- [15 · LLMs in production](../../modules/15-production/overview.en.md)
- [14 · Evals for Claude](../../../claude/modules/14-evals/overview.en.md)

## Sources

- [Anthropic: define success and build evaluations](https://platform.claude.com/docs/en/test-and-evaluate/develop-tests)
- [OpenAI evals guide](https://platform.openai.com/docs/guides/evals)
- [Judging LLM-as-a-Judge paper](https://arxiv.org/abs/2306.05685)
- [Binomial proportion confidence interval](https://www.itl.nist.gov/div898/handbook/prc/section2/prc241.htm)
