---
title: "Data preparation: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Data preparation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Why it is missing

| Mechanism | Meaning |
|---|---|
| MCAR | at random, depends on nothing |
| MAR | depends on other observed columns |
| MNAR | depends on the missing value itself |

With MNAR (people with high income do not state it) filling distorts; a missing flag helps.

## Different columns, different treatment

```python
prepare = ColumnTransformer([
    ("num", make_pipeline(SimpleImputer(strategy="median"), StandardScaler()), ["age", "basket"]),
    ("cat", OneHotEncoder(handle_unknown="ignore"), ["city"]),
])
model = make_pipeline(prepare, LogisticRegression())
```

## Dates

From a date one extracts what repeats or measures distance: day of week, month, days since the previous event. Periodic quantities are encoded with sine and cosine so that December is next to January.

## Text

The simple way is word frequencies (`TfidfVectorizer`); the complex one is vectors from a ready model ([LLM](../../../llm/overview.en.md)).

## Duplicates and groups

Identical rows and several rows of one buyer must not end up on different sides of a split.

## Best practices

- Check schema and ranges at every load.
- Store the pipeline together with the model.

## Common mistakes

- ❌ Treating `0` and a gap as the same.
- ❌ Target encoding without inner cross-validation.

## Related materials

- [Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)

## Sources

- [scikit-learn: ColumnTransformer](https://scikit-learn.org/stable/modules/compose.html)
- [scikit-learn: TargetEncoder](https://scikit-learn.org/stable/modules/preprocessing.html#target-encoder)
