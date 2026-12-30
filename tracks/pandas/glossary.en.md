---
title: "Glossary: pandas"
lang: en
track: pandas
kind: track
doc: glossary
slug: pandas
tags: [pandas, glossary]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Glossary: pandas

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## ndarray

<!-- match: `ndarray`, NumPy array, NumPy arrays -->

The NumPy multidimensional array: elements of one type in contiguous memory. [More](modules/01-numpy-arrays/basics.en.md)

## dtype

<!-- match: `dtype` -->

The type of the elements of an array or a column. [More](modules/01-numpy-arrays/basics.en.md)

## Broadcasting

<!-- match: broadcasting -->

The rule for combining arrays of different shapes without copying data. [More](modules/01-numpy-arrays/advanced.en.md)

## Vectorization

<!-- match: vectorization, vector operations -->

Replacing a Python loop with an operation on the whole array. [More](modules/01-numpy-arrays/basics.en.md)

## DataFrame

<!-- match: DataFrame, `DataFrame` -->

The pandas table: columns of different types with a shared row index. [More](modules/02-series-and-dataframe/basics.en.md)

## Series

<!-- match: `Series` -->

One labelled pandas column. [More](modules/02-series-and-dataframe/basics.en.md)

## Copy-on-write

<!-- match: copy-on-write -->

The pandas 3 rule: changing a derived object does not affect the source. [More](modules/02-series-and-dataframe/expert.en.md)

## Type inference

<!-- match: type inference -->

Deciding a column type from its contents while reading. [More](modules/03-loading-data/basics.en.md)

## Parquet

<!-- match: Parquet -->

A columnar binary file format that keeps types and compresses data. [More](modules/03-loading-data/advanced.en.md)
