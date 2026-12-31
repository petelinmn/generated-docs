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

## Boolean mask

<!-- match: mask, masks -->

A set of `True`/`False` values that picks rows. [More](modules/04-selecting-and-filtering/basics.en.md)

## Missing value (pandas)

<!-- match: missing value, missing values -->

An absent value: `NaN`, `NaT` or `pd.NA`. [More](modules/05-cleaning/basics.en.md)

## Aggregate

<!-- match: aggregate, aggregates -->

A function turning many values of a group into one. [More](modules/06-groupby/basics.en.md)

## Pivot table

<!-- match: pivot table, pivot tables -->

A grouping by two keys laid out over rows and columns. [More](modules/06-groupby/basics.en.md)

## resample

<!-- match: `resample` -->

Grouping rows by intervals of time: days, weeks, months. [More](modules/08-time-series/basics.en.md)

## Rolling window

<!-- match: moving average, rolling window, `rolling` -->

A calculation over the last several rows or days for every row. [More](modules/08-time-series/basics.en.md)

## NaT

<!-- match: `NaT` -->

A missing value for dates (Not a Time). [More](modules/08-time-series/basics.en.md)

## merge

<!-- match: `merge` -->

A join of two tables by a key, the counterpart of `JOIN` in SQL. [More](modules/07-joins-and-reshaping/basics.en.md)

## Long form

<!-- match: long form, long table, `melt` -->

One row is one observation; convenient for calculations and charts. [More](modules/07-joins-and-reshaping/basics.en.md)

## Wide form

<!-- match: wide form, wide one -->

The values of one feature are spread over columns; convenient for reading. [More](modules/07-joins-and-reshaping/basics.en.md)

## merge_asof

<!-- match: `merge_asof` -->

A join with the nearest record in order, for example with the price on a date. [More](modules/07-joins-and-reshaping/advanced.en.md)

## Figure and Axes

<!-- match: `Figure`, `Axes`, `axes`, `figure` -->

`Figure` is a sheet with a size and a file, `Axes` one drawing with axes on it. [More](modules/09-visualization/basics.en.md)

## Histogram

<!-- match: histogram -->

A chart of a distribution: how many values fell into every interval. [More](modules/09-visualization/advanced.en.md)

## Heat map

<!-- match: heat map -->

A table where a magnitude is shown by the depth of one colour. [More](modules/09-visualization/advanced.en.md)

## Polars

<!-- match: =Polars -->

A table library in Rust: expressions, lazy queries, all cores. [More](modules/11-polars/basics.en.md)

## Lazy query

<!-- match: lazy query, lazy mode, `LazyFrame`, `scan_parquet` -->

A plan of calculations that is optimized and run only on `collect()`. [More](modules/11-polars/basics.en.md)

## Polars expression

<!-- match: `pl.col`, `pl.lit`, `pl.when` -->

A description of a calculation over columns and not a ready result. [More](modules/11-polars/basics.en.md)

## Data schema

<!-- match: `DataFrameSchema`, data schema, `pandera` -->

A description of expectations from a table: columns, types, limits; checked before calculations. [More](modules/12-reliable-pipelines/basics.en.md)

## Pipeline idempotency

<!-- match: idempotency, idempotent -->

A repeated run gives the same state: the result is replaced and not added to. [More](modules/12-reliable-pipelines/advanced.en.md)

## Quarantine

<!-- match: quarantine -->

Bad rows are put aside with the reason, the others are processed further. [More](modules/12-reliable-pipelines/advanced.en.md)

## category (pandas)

<!-- match: `category`, `Categorical` -->

A column type: every value is stored once, and rows contain short numbers. [More](modules/10-performance-and-memory/basics.en.md)

## Reading in chunks

<!-- match: `chunksize`, in portions -->

Processing a file in parts so as not to keep it in memory whole. [More](modules/10-performance-and-memory/advanced.en.md)
