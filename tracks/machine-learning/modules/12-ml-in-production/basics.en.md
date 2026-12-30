---
title: "ML in production: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 12-ml-in-production
part: 3
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 08](../08-feature-engineering-and-pipelines/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop model runs on an analyst's laptop. A month later nobody remembers what data it was trained on, a server with another library version cannot load it, and buyers have started behaving differently.

By the end you can save a model with a passport, choose a way of serving and measure whether the input data changed.

## The model

A model is like perishable goods: it has ingredients (code and data), a date of manufacture and a shelf life that is unknown in advance — it has to be watched.

```mermaid
flowchart LR
  D["data"] --> T["train"] --> R["registry: model + card"] --> S["serve"] --> M["monitor"]
  M -->|drift or worse metrics| T
```

## Key concepts

**An artifact** is the file of a trained model.

**A model card** is a description: library versions, data, features, metrics, purpose.

**Batch serving** is predictions for everyone at once on a schedule. **Online serving** is on request through a service.

**Data drift** — the distribution of inputs changed. **Concept drift** — the link between inputs and answer changed.

**PSI** (population stability index) is a number showing how much the shares over bins differ from the training ones.

## Save and describe

```python
import hashlib, json, tempfile
from pathlib import Path
import numpy as np
import joblib, sklearn
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import StandardScaler

rng = np.random.default_rng(12)
X = rng.normal([3, 60], [1, 20], (1000, 2))
y = (rng.random(1000) < 1 / (1 + np.exp(-(X[:, 0] - 3) * 2 + (X[:, 1] - 60) / 20))).astype(int)
model = make_pipeline(StandardScaler(), LogisticRegression()).fit(X, y)

folder = Path(tempfile.mkdtemp())
joblib.dump(model, folder / "model.joblib")
card = {
    "sklearn": sklearn.__version__,
    "data_sha256": hashlib.sha256(np.round(X, 6).tobytes() + y.tobytes()).hexdigest()[:12],
    "features": ["orders", "days"],
    "train_accuracy": round(float(model.score(X, y)), 3),
}
(folder / "card.json").write_text(json.dumps(card))
loaded = joblib.load(folder / "model.joblib")
print("same predictions after loading:", bool((loaded.predict(X) == model.predict(X)).all()))
print("files:", sorted(p.name for p in folder.iterdir()))
print("card keys:", list(card))
```

```text
same predictions after loading: True
files: ['card.json', 'model.joblib']
card keys: ['sklearn', 'data_sha256', 'features', 'train_accuracy']
```

Reading it:

- The whole pipeline is saved: scaling together with the model.
- Predictions match after loading.
- The card keeps the library version, a data fingerprint and the list of features. Without this the model cannot be reproduced or its errors explained.

`joblib` and `pickle` execute arbitrary code on loading: foreign files are not loaded. A model saved by one scikit-learn version may not work in another.

## Noticing changes

```python
import numpy as np

def psi(expected, actual, bins=10):
    """Population stability index: how far the new distribution moved."""
    edges = np.quantile(expected, np.linspace(0, 1, bins + 1))
    edges[0], edges[-1] = -np.inf, np.inf
    e = np.histogram(expected, edges)[0] / len(expected)
    a = np.histogram(actual, edges)[0] / len(actual)
    a = np.clip(a, 1e-6, None)
    return float(np.sum((a - e) * np.log(a / e)))

rng = np.random.default_rng(13)
train_days = rng.exponential(30, 5000)
print(f"same source:     PSI {psi(train_days, rng.exponential(30, 5000)):.3f}")
print(f"slightly slower: PSI {psi(train_days, rng.exponential(36, 5000)):.3f}")
print(f"new behaviour:   PSI {psi(train_days, rng.exponential(60, 5000)):.3f}")
```

```text
same source:     PSI 0.006
slightly slower: PSI 0.034
new behaviour:   PSI 0.357
```

Reading it:

- Two samples from one source give almost zero.
- A slight slowdown — 0.034.
- Buyers started coming half as often — 0.357.

A common rule: below 0.1 stable, 0.1–0.25 look closer, above 0.25 investigate. A guideline, not a law.

Drift of inputs does not mean the model got worse, and vice versa. Real quality is visible when answers arrive — often weeks later.

## Serving: batch or online

| Criterion | Batch | Online |
|---|---|---|
| example | score all buyers once a night | check an order at payment |
| delay | hours | milliseconds |
| complexity | low | a service, availability |
| features | from a store | at the moment of the request |

If batch will do, batch is used.

## What to watch

Technical (latency, errors), data (gaps, ranges, PSI), predictions (share of positives), quality once answers arrive, the business figure.

## Try it yourself

<details>
<summary>Change the column order at the input of the loaded model.</summary>

With a NumPy array there is no error, but predictions become wrong: check the order yourself or pass a `DataFrame` with names.

</details>

<details>
<summary>Shift the new data by 5 days: <code>train_days + 5</code>.</summary>

PSI grows noticeably: small values disappear and the first bins empty.

</details>

<details>
<summary>Take 100 objects in the check instead of 5000.</summary>

PSI of the same source gets larger by chance: on small samples the threshold is unreliable.

</details>

## Beginner mistakes

- ❌ Saving only the model without preparation.
- ❌ Not pinning versions.
- ❌ Loading `pickle` from an unverified source.
- ❌ Watching only that the service answers.

## Summary

- An artifact plus a passport.
- Batch is simpler than online.
- Drift is measured, quality confirmed by answers.
- Retraining is a repeatable process with a check.

This is the last module of the track: from framing a task to the life of a model in use. A registry and safe release are in [advanced theory](advanced.en.md).

## Related materials

- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [scikit-learn: Model persistence](https://scikit-learn.org/stable/model_persistence.html)
- [Google: Rules of Machine Learning](https://developers.google.com/machine-learning/guides/rules-of-ml)
- [Model Cards for Model Reporting](https://arxiv.org/abs/1810.03993)
