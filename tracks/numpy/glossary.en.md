---
title: "Glossary: NumPy"
lang: en
track: numpy
kind: track
doc: glossary
slug: numpy
tags: [numpy, glossary]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Glossary: NumPy

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## ndarray

<!-- match: `ndarray`, NumPy array, NumPy arrays -->

The NumPy multidimensional array: a grid of values of one type. [More](modules/01-arrays/basics.en.md)

## dtype

<!-- match: `dtype` -->

The type of the array elements, one for the whole array. [More](modules/01-arrays/basics.en.md)

## shape

<!-- match: `shape`, `.shape` -->

The tuple of array sizes along every axis. [More](modules/01-arrays/basics.en.md)

## Vector operation

<!-- match: vector operation, vector operations -->

An operation on the whole array in one expression, without a Python loop. [More](modules/01-arrays/basics.en.md)

## NumPy scalar

<!-- match: NumPy scalar, NumPy scalars -->

A single value from an array with its own type, such as `np.int64`. [More](modules/01-arrays/expert.en.md)

## Array slice

<!-- match: slice, slices -->

A part of an array given by a range `start:stop:step`; it looks at the same data. [More](modules/02-indexing/basics.en.md)

## Mask

<!-- match: mask, masks, boolean mask -->

An array of `True` and `False` that selects the elements of another array. [More](modules/02-indexing/basics.en.md)

## View

<!-- match: view, views -->

An array that uses the memory of another array: changes are visible in both. [More](modules/02-indexing/advanced.en.md)

## Index array

<!-- match: index array, index arrays -->

An array of positions by which elements are selected; the result is a copy. [More](modules/02-indexing/advanced.en.md)

## ufunc

<!-- match: ufunc, ufuncs, `ufunc`, universal function, universal functions -->

A NumPy function that applies to every element of an array. [More](modules/03-ufuncs-and-aggregation/basics.en.md)

## Aggregate

<!-- match: aggregate, aggregates -->

A function that folds many values into one: a sum, a mean, a maximum. [More](modules/03-ufuncs-and-aggregation/basics.en.md)

## axis

<!-- match: `axis` -->

The axis along which an operation runs; it disappears in aggregation. [More](modules/03-ufuncs-and-aggregation/basics.en.md)

## NaN

<!-- match: `nan`, `NaN`, `np.nan` -->

The fractional value "not a number": marks a gap or an undefined result. [More](modules/03-ufuncs-and-aggregation/basics.en.md)

## Pairwise summation

<!-- match: pairwise summation, pairwise addition -->

Adding the halves of an array separately: the rounding error grows slowly. [More](modules/03-ufuncs-and-aggregation/expert.en.md)

## Broadcasting

<!-- match: broadcasting -->

The rule for combining arrays of different shapes: an axis of length 1 is repeated without copying. [More](modules/04-broadcasting/basics.en.md)

## newaxis

<!-- match: `np.newaxis`, `newaxis` -->

An alias of `None` in an index: adds an axis of length 1. [More](modules/04-broadcasting/basics.en.md)

## Gufunc signature

<!-- match: signature, `signature` -->

A description of which last axes a function treats as a matrix or a vector. [More](modules/04-broadcasting/expert.en.md)

## reshape

<!-- match: `reshape` -->

A new layout of the same numbers: the sizes change, the order stays. [More](modules/05-reshaping/basics.en.md)

## Transposition

<!-- match: transposition, transposed, `.T` -->

Rearranging the axes: rows become columns. [More](modules/05-reshaping/basics.en.md)

## Sliding window

<!-- match: sliding window, sliding windows, `sliding_window_view` -->

All neighboring segments of a given length in a row. [More](modules/05-reshaping/advanced.en.md)

## C and F order

<!-- match: C and F order, C and F orders -->

Placing a table in memory by rows (C) or by columns (F). [More](modules/05-reshaping/expert.en.md)

## Overflow

<!-- match: overflow, overflows -->

The result does not fit the type; NumPy integers then wrap around without an error. [More](modules/06-dtypes/basics.en.md)

## astype

<!-- match: `astype` -->

A method that creates an array of another type from the same values. [More](modules/06-dtypes/basics.en.md)

## Type promotion

<!-- match: type promotion, promotion rules -->

Choosing a common type for an operation on different types. [More](modules/06-dtypes/advanced.en.md)

## datetime64

<!-- match: `datetime64` -->

A type of dates and times with a given unit, such as `datetime64[D]`. [More](modules/06-dtypes/advanced.en.md)

## Byte order

<!-- match: byte order, big-endian -->

Which byte of a number is stored first: the high one or the low one. [More](modules/06-dtypes/expert.en.md)

## Seed

<!-- match: seed, `seed` -->

The initial number of a generator: the same one gives the same sequence. [More](modules/07-random-and-statistics/basics.en.md)

## Quantile

<!-- match: quantile, quantiles, `quantile` -->

The value below which a given share of the data lies. [More](modules/07-random-and-statistics/basics.en.md)

## Median

<!-- match: median, medians, `median` -->

The middle of an ordered row, resistant to outliers. [More](modules/07-random-and-statistics/basics.en.md)

## Bootstrap

<!-- match: bootstrap -->

An estimate of uncertainty from many samples with replacement. [More](modules/07-random-and-statistics/advanced.en.md)

## Monte Carlo method

<!-- match: Monte Carlo -->

Answering a question through many random runs of a model. [More](modules/07-random-and-statistics/advanced.en.md)

## argsort

<!-- match: `argsort` -->

Returns the positions of elements in sorted order. [More](modules/07-random-and-statistics/basics.en.md)

## Matrix multiplication

<!-- match: matrix multiplication, `@` -->

The sum of products of a row and a column for every pair. [More](modules/08-linear-algebra/basics.en.md)

## Norm

<!-- match: norm, norms -->

The length of a vector; the norm of a difference is a distance. [More](modules/08-linear-algebra/basics.en.md)

## Least squares

<!-- match: least squares, `lstsq` -->

Fitting coefficients with the smallest sum of squared errors. [More](modules/08-linear-algebra/advanced.en.md)

## einsum

<!-- match: `einsum` -->

Writing a sum of products with letters of axes. [More](modules/08-linear-algebra/advanced.en.md)

## Condition number

<!-- match: condition number, conditioning -->

How many times an input error is amplified in the solution of a system. [More](modules/08-linear-algebra/expert.en.md)

## BLAS

<!-- match: BLAS, OpenBLAS -->

A library of fast matrix operations used by NumPy. [More](modules/08-linear-algebra/expert.en.md)

## .npy

<!-- match: `.npy`, `.npz` -->

The binary format of NumPy: an array with its type and shape; `.npz` is an archive of several arrays. [More](modules/09-files/basics.en.md)

## memmap

<!-- match: `memmap`, `mmap_mode`, `open_memmap` -->

An array whose data lies in a file and is loaded on access. [More](modules/09-files/advanced.en.md)

## pickle

<!-- match: pickle, `allow_pickle` -->

Serialization of Python objects; reading someone else's file can execute code. [More](modules/09-files/expert.en.md)

## Strides

<!-- match: strides, stride, `strides` -->

How many bytes to pass in memory to the next element along every axis. [More](modules/10-memory-model/basics.en.md)

## Cache line

<!-- match: cache line, cache lines -->

The minimal portion of memory the processor loads at once, usually 64 bytes. [More](modules/10-memory-model/advanced.en.md)

## Vectorization

<!-- match: vectorization -->

Replacing a loop over elements with one operation on the whole array. [More](modules/11-performance/basics.en.md)

## Temporary array

<!-- match: temporary array, temporary arrays -->

An intermediate result of a formula for which memory is allocated. [More](modules/11-performance/advanced.en.md)

## bincount

<!-- match: `bincount` -->

A count or a sum by group numbers in one pass. [More](modules/11-performance/advanced.en.md)

## Numba

<!-- match: Numba, `njit`, `prange` -->

A compiler of Python functions with numbers and arrays to machine code. [More](modules/11-performance/expert.en.md)

## Apache Arrow

<!-- match: Arrow, PyArrow -->

A format of columns in memory common for different languages; numbers without gaps pass to NumPy without a copy. [More](modules/12-interop/advanced.en.md)

## Buffer protocol

<!-- match: buffer protocol -->

A way for Python objects to share memory without copying. [More](modules/12-interop/advanced.en.md)

## Sparse matrix

<!-- match: sparse matrix, sparse matrices, `scipy.sparse` -->

A matrix where only the non-zero values and their places are stored. [More](modules/12-interop/advanced.en.md)

## Array API

<!-- match: Array API -->

A standard of a common set of functions that lets one code work with different array libraries. [More](modules/12-interop/expert.en.md)

## DLPack

<!-- match: DLPack, `from_dlpack` -->

A protocol for passing an array between libraries without a copy, including on a GPU. [More](modules/12-interop/expert.en.md)
