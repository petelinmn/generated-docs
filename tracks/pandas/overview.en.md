---
title: "pandas and data analysis"
lang: en
track: pandas
kind: track
doc: overview
slug: pandas
tags: [pandas, numpy, polars, data-analysis, python]
versions: "pandas 3.1, NumPy 2.6, Polars 2.2"
default_level: 4
status: draft
updated: 2026-12-30
---

# pandas and data analysis

🌐 [Русский](overview.ru.md) · **English**

## In short

pandas is a [Python](../python/overview.en.md) library for tabular data: loading, cleaning, joins, grouping, time series. NumPy arrays lie underneath, and Polars with lazy queries stands next to it. The track serves reports, exploratory analysis and data preparation for [machine learning](../machine-learning/overview.en.md). [Module 21 of the Python track](../python/modules/21-data-analysis/overview.en.md) surveys the three libraries.

**Prerequisites:** Python: modules 01–08.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is the sales of the "Tea Shop" online store.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Python | 3.12+, uv |
| Libraries | pandas 3.1, NumPy 2.6, Polars 2.2 |
| Charts | Matplotlib |
| Tests | pytest, `pandas.testing` |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · NumPy arrays](modules/01-numpy-arrays/overview.en.md) — dtypes, shapes, vectorisation, broadcasting
- [02 · Series and DataFrame](modules/02-series-and-dataframe/overview.en.md) — indexes, alignment, column types
- [03 · Loading and saving](modules/03-loading-data/overview.en.md) — CSV, JSON, Excel, Parquet, SQL
- [04 · Selecting and filtering](modules/04-selecting-and-filtering/overview.en.md) — `loc`, `iloc`, masks, copy-on-write
- [05 · Data cleaning](modules/05-cleaning/overview.en.md) — missing values, duplicates, strings, type conversion

### Part 2. Advanced topics

- [06 · Grouping](modules/06-groupby/overview.en.md) — `groupby`, aggregates, `transform`, pivot tables
- [07 · Joins and reshaping](modules/07-joins-and-reshaping/overview.en.md) — `merge`, `concat`, `melt`, `pivot`
- [08 · Time series](modules/08-time-series/overview.en.md) — dates, time zones, `resample`, windows
- [09 · Visualisation](modules/09-visualization/overview.en.md) — choosing a chart, Matplotlib, styling

### Part 3. Expert topics

- [10 · Performance and memory](modules/10-performance-and-memory/overview.en.md) — dtypes, Arrow, chunks, profiling
- [11 · Polars](modules/11-polars/overview.en.md) — expressions, lazy queries, comparison with pandas
- [12 · Reliable pipelines](modules/12-reliable-pipelines/overview.en.md) — schema checks, tests, reproducibility

## Related tracks

- [Python](../python/overview.en.md)
- [SQL](../sql/overview.en.md)
- [Machine learning fundamentals](../machine-learning/overview.en.md)
- [Data engineering](../data-engineering/overview.en.md)
- [NumPy](../numpy/overview.en.md)

## Sources

- [pandas documentation](https://pandas.pydata.org/docs/)
- [NumPy documentation](https://numpy.org/doc/stable/)
- [Polars user guide](https://docs.pola.rs/)
