---
title: "Trees and ensembles: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Trees and ensembles: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Choosing a split

A tree greedily tries features and thresholds and takes the split with the largest drop in impurity: Gini `1 − Σp²` or entropy, for regression variance. Greed does not guarantee the best tree.

## Histograms

Values are put into bins (up to 255) and thresholds searched over them: much faster on large data.

## Boosting as descent

Each tree approximates the negative gradient of the loss at the current predictions; for MSE it is simply the residuals.

## External libraries

XGBoost, LightGBM and CatBoost are widespread boosting implementations with their own optimizations, categorical handling and GPU support.

## Out-of-bag

Each tree of a forest does not see about a third of the rows; `oob_score=True` estimates quality on them without a separate sample.

## Gotchas

- A small change of data can rebuild a single tree completely.
- Forest probabilities are pulled towards the middle, boosting ones towards the edges with many trees.
- A tree will not continue a time trend.
- An identifier among features lets rows be memorised.
- Correlated features distort importances.

## Trade-offs

Accuracy against explainability and model size; hundreds of trees are slower than a formula and take memory.

## Code review

Bad:

```python
model = RandomForestClassifier().fit(X, y)          # X contains customer_id
top = model.feature_importances_.argmax()
```

Comments: an identifier among features; importance from training; no check.

Better:

```python
model = RandomForestClassifier(min_samples_leaf=5, random_state=0).fit(X_train.drop(columns="customer_id"), y_train)
imp = permutation_importance(model, X_test.drop(columns="customer_id"), y_test, n_repeats=10, random_state=0)
```

## Code review checklist

- No identifiers or leaks?
- Are trees limited?
- How was the number of boosting trees chosen?
- What measured the importance?

## Interview questions

**1. Why does a tree overfit?**

<details><summary>Answer</summary>

It can split down to one object in a leaf.

</details>

**2. Forest versus boosting?**

<details><summary>Answer</summary>

Parallel averaging versus sequential correction.

</details>

**3. Do trees need scaling?**

<details><summary>Answer</summary>

No.

</details>

**4. What is Gini?**

<details><summary>Answer</summary>

A measure of node impurity.

</details>

**5. Why random features in a forest?**

<details><summary>Answer</summary>

So that trees are less alike.

</details>

**6. What does `learning_rate` do?**

<details><summary>Answer</summary>

Reduces the contribution of each tree.

</details>

**7. Does a forest overfit as trees are added?**

<details><summary>Answer</summary>

No, quality levels off.

</details>

**8. What is out-of-bag?**

<details><summary>Answer</summary>

An estimate on rows not used by a tree.

</details>

**9. How to measure importance?**

<details><summary>Answer</summary>

By permutation on held-out data.

</details>

**10. Can a tree extrapolate?**

<details><summary>Answer</summary>

No.

</details>

**11. Why is the ceiling in the example about 0.9?**

<details><summary>Answer</summary>

10% of answers are flipped at random.

</details>

## Cheat sheet

- A table → boosting/forest → limit trees → permutation importance.

## Related materials

- [Model evaluation](../05-model-evaluation/overview.en.md)

## Sources

- [XGBoost: Introduction to Boosted Trees](https://xgboost.readthedocs.io/en/stable/tutorials/model.html)
- [LightGBM: Features](https://lightgbm.readthedocs.io/en/stable/Features.html)
