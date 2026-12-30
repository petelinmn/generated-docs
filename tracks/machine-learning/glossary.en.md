---
title: "Glossary: machine learning"
lang: en
track: machine-learning
kind: track
doc: glossary
slug: machine-learning
tags: [machine-learning, glossary]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Glossary: machine learning

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## Machine learning

<!-- match: machine learning -->

Getting a rule from examples instead of writing it by hand. [More](modules/01-what-is-machine-learning/basics.en.md)

## Feature

<!-- match: feature, features -->

A measurable property of an object fed into a model. [More](modules/01-what-is-machine-learning/basics.en.md)

## Target

<!-- match: target variable -->

What the model predicts. [More](modules/01-what-is-machine-learning/basics.en.md)

## Baseline

<!-- match: baseline -->

The simplest way to answer, against which a model is compared. [More](modules/01-what-is-machine-learning/basics.en.md)

## Overfitting

<!-- match: overfitting -->

The model memorised the examples: good on training, poor on new data. [More](modules/01-what-is-machine-learning/basics.en.md)

## Dot product

<!-- match: dot product -->

The sum of products of corresponding numbers of two vectors. [More](modules/02-math-minimum/basics.en.md)

## Gradient

<!-- match: gradient -->

The set of derivatives of the loss by all parameters; the direction of growth. [More](modules/02-math-minimum/basics.en.md)

## Loss function

<!-- match: loss function -->

A number showing how wrong the model is. [More](modules/02-math-minimum/basics.en.md)

## Median

<!-- match: median -->

The value in the middle of a sorted row; robust to outliers. [More](modules/02-math-minimum/basics.en.md)

## Data leakage

<!-- match: data leakage -->

Information unavailable at prediction time got into training. [More](modules/03-data-preparation/basics.en.md)

## One-hot encoding

<!-- match: one-hot, One-hot -->

A separate 0/1 column for each category value. [More](modules/03-data-preparation/basics.en.md)

## Outlier

<!-- match: outlier, outliers -->

A value far from the rest: an error or a real rarity. [More](modules/03-data-preparation/basics.en.md)

## Regularization

<!-- match: regularization -->

A penalty on large weights that restrains overfitting. [More](modules/04-linear-models/basics.en.md)

## Logistic regression

<!-- match: logistic regression -->

A linear classifier: a weighted sum through a sigmoid gives a probability. [More](modules/04-linear-models/basics.en.md)

## Precision and recall

<!-- match: precision, recall -->

The share of right ones among the flagged and the share found among all wanted. [More](modules/05-model-evaluation/basics.en.md)

## Cross-validation

<!-- match: cross-validation -->

Repeated training and checking on different parts of the data. [More](modules/05-model-evaluation/basics.en.md)

## ROC AUC

<!-- match: ROC AUC -->

The quality of ordering objects by score: 0.5 is guessing, 1 is perfect. [More](modules/05-model-evaluation/basics.en.md)

## Random forest

<!-- match: random forest -->

An average of many trees trained on random samples. [More](modules/06-trees-and-ensembles/basics.en.md)

## Gradient boosting

<!-- match: gradient boosting, boosting -->

Trees that take turns correcting the errors of previous ones. [More](modules/06-trees-and-ensembles/basics.en.md)
