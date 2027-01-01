---
title: "NumPy"
lang: en
track: numpy
kind: track
doc: overview
slug: numpy
tags: [python, numpy, arrays, vectorization]
versions: "Python 3.12+, NumPy 2.x"
default_level: 4
status: draft
updated: 2026-12-31
---

# NumPy

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

NumPy is a library of multidimensional arrays for [Python](../python/overview.en.md): elements of one type are stored contiguously and operations apply to a whole array. [pandas](../pandas/overview.en.md) and most data analysis tools are built on it.

**Prerequisites:** Python: modules 01–04, 07–08.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is sales and stock of an online shop by product and day.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Interpreter | Python 3.12+ |
| Libraries | NumPy 2.x |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `uv run --with numpy script.py` |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Arrays](modules/01-arrays/overview.en.md) — creation, shape, element type, how they differ from a `list`
- [02 · Indexing and slicing](modules/02-indexing/overview.en.md) — axes, masks, index arrays, copies and views
- [03 · Operations and aggregations](modules/03-ufuncs-and-aggregation/overview.en.md) — universal functions, reductions along axes, `NaN`
- [04 · Broadcasting](modules/04-broadcasting/overview.en.md) — shape compatibility rules, typical mistakes

### Part 2. Advanced topics

- [05 · Reshaping and joining](modules/05-reshaping/overview.en.md) — `reshape`, transposing, concatenation, splitting
- [06 · Data types](modules/06-dtypes/overview.en.md) — overflow, precision, casting, strings, dates
- [07 · Random numbers and statistics](modules/07-random-and-statistics/overview.en.md) — `Generator`, distributions, sorting, quantiles
- [08 · Linear algebra](modules/08-linear-algebra/overview.en.md) — matrix multiplication, linear systems, `einsum`
- [09 · Input and output](modules/09-files/overview.en.md) — `npy`, `npz`, CSV, memory mapping

### Part 3. Expert topics

- [10 · Array internals](modules/10-memory-model/overview.en.md) — strides, memory order, views from the inside
- [11 · Performance](modules/11-performance/overview.en.md) — vectorization, temporaries, profiling, Numba
- [12 · Interoperability](modules/12-interop/overview.en.md) — pandas, Arrow, C extensions, the array protocol

## Related tracks

- [Python](../python/overview.en.md)
- [pandas and data analysis](../pandas/overview.en.md)
- [Machine learning basics](../machine-learning/overview.en.md)

## Sources

- [NumPy: the absolute basics](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
