---
title: "What machine learning is: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# What machine learning is: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Generalization

Training minimises the error on the sample (empirical risk), while what is needed is a small error over the whole distribution objects come from. The gap grows with model flexibility and shrinks with the number of examples.

## Bias and variance

A simple model errs systematically (bias), a flexible one depends strongly on the particular sample (variance). Choosing complexity is a balance. For very large neural networks the picture is more complex: past the interpolation point the error may fall again (double descent).

## The "no free lunch" theorem

Averaged over all possible problems no algorithm is better than another. Usefulness comes from assumptions that match the particular data.

## Distribution shift

| What changes | Name |
|---|---|
| feature distribution | covariate shift |
| class shares | prior shift |
| the link between features and answer | concept drift |

## Feedback loops

A prediction changes behaviour and therefore future data: buyers with a coupon return more often. A control group without the intervention is needed.

## Gotchas

- 99% accuracy with 1% positives is reached by answering "no".
- Duplicate rows on both sides of a split inflate the estimate.
- Several rows of one buyer must stay in one part (`GroupShuffleSplit`).
- `predict_proba` probabilities are not necessarily calibrated.
- A sample of "those who stayed" distorts conclusions.

## Trade-offs and alternatives

A model adds operations: retraining, monitoring, explanations. Sometimes a rule with 65% is cheaper and clearer than a model with 76%: the cost of mistakes decides.

## Code review

Bad:

```python
model.fit(X, y)
print("quality:", model.score(X, y))
```

Comments: scored on training data; no baseline; no fixed split.

Better:

```python
X_train, X_test, y_train, y_test = train_test_split(X, y, test_size=0.25, random_state=0, stratify=y)
baseline = DummyClassifier().fit(X_train, y_train)
model.fit(X_train, y_train)
print(baseline.score(X_test, y_test), model.score(X_test, y_test))
```

## Code review checklist

- Is test data separated before any computation over it?
- Is there a baseline?
- Are all features known at prediction time?
- Does the split match how the model will be used?
- Is the result reproducible?

## Interview questions

**1. How does ML differ from ordinary programming?**

<details><summary>Answer</summary>

The rule is not written but fitted from examples.

</details>

**2. What is overfitting?**

<details><summary>Answer</summary>

Memorising details of the sample: good on training, bad on new data.

</details>

**3. Why a test set?**

<details><summary>Answer</summary>

To estimate quality on data unknown to the model.

</details>

**4. Why a baseline?**

<details><summary>Answer</summary>

To see whether the model is of use.

</details>

**5. Classification versus regression?**

<details><summary>Answer</summary>

A category versus a number.

</details>

**6. What is data leakage?**

<details><summary>Answer</summary>

Training received information unavailable at prediction time.

</details>

**7. Will a model find a cause?**

<details><summary>Answer</summary>

No, only an association; causality needs an experiment.

</details>

**8. When to split by time?**

<details><summary>Answer</summary>

When the model is applied to the future.

</details>

**9. What is concept drift?**

<details><summary>Answer</summary>

The link between features and answer changed.

</details>

**10. What are bias and variance?**

<details><summary>Answer</summary>

Systematic error and sensitivity to the sample.

</details>

**11. 98% accuracy. Good?**

<details><summary>Answer</summary>

Depends on class shares and the cost of mistakes.

</details>

## Cheat sheet

- Framing → data → baseline → model → check on new data.

## Related materials

- [Model evaluation](../05-model-evaluation/overview.en.md)

## Sources

- [Google: Data dependence and shift](https://developers.google.com/machine-learning/crash-course/production-ml-systems)
- [scikit-learn: DummyClassifier](https://scikit-learn.org/stable/modules/generated/sklearn.dummy.DummyClassifier.html)
