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

## Clustering

<!-- match: clustering -->

Splitting objects into groups of similar ones without given answers. [More](modules/07-unsupervised-learning/basics.en.md)

## PCA

<!-- match: =PCA -->

Replacing many correlated columns with a few principal directions. [More](modules/07-unsupervised-learning/basics.en.md)

## Pipeline

<!-- match: pipeline, pipelines -->

Preparation and model combined into one object. [More](modules/08-feature-engineering-and-pipelines/basics.en.md)

## Hyperparameter

<!-- match: hyperparameter, hyperparameters -->

A setting given before training. [More](modules/08-feature-engineering-and-pipelines/basics.en.md)

## Backpropagation

<!-- match: backpropagation -->

Computing the gradients of all weights from output to input. [More](modules/09-neural-networks/basics.en.md)

## Activation function

<!-- match: activation function -->

A non-linearity after the weighted sum in a neuron. [More](modules/09-neural-networks/basics.en.md)

## Convolution

<!-- match: convolution, convolutions -->

A small filter sliding over the input. [More](modules/10-convolutions-and-sequences/basics.en.md)

## Attention

<!-- match: attention -->

An element's new vector is a similarity-weighted sum of the others. [More](modules/10-convolutions-and-sequences/basics.en.md)

## Cold start

<!-- match: cold start -->

There is no history for a new user or item. [More](modules/11-recommendations-and-time-series/basics.en.md)

## Time series

<!-- match: time series -->

Values ordered by time. [More](modules/11-recommendations-and-time-series/basics.en.md)

## Data drift

<!-- match: data drift -->

A change of the input distribution compared with training. [More](modules/12-ml-in-production/basics.en.md)
