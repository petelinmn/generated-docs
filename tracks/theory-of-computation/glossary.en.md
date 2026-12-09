---
title: "Glossary: Theory of computation"
lang: en
track: theory-of-computation
kind: track
doc: glossary
slug: theory-of-computation
tags: [theory-of-computation, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Theory of computation

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are lightly highlighted in the text; click one to see the explanation. Turn the highlighting off with the “Hints” switch in the site header.

## Implication

<!-- match: импликация, импликации, импликацию, implication -->

The statement “if A then B”: false only when A is true and B is false. [More](modules/01-logic-and-proofs/basics.en.md)

## Contrapositive

<!-- match: контрапозиция, контрапозиции, контрапозицию, contrapositive -->

The statement “if not B then not A”, equivalent to “if A then B”. [More](modules/01-logic-and-proofs/basics.en.md)

## Tautology

<!-- match: тавтология, тавтологии, тавтологию, tautology -->

A formula that is true under every assignment of its variables. [More](modules/01-logic-and-proofs/basics.en.md)

## Satisfiability (SAT)

<!-- match: выполнимость, выполнимости, satisfiability, `sat`, =SAT -->

The question of whether some assignment of variables makes a formula true. [More](modules/01-logic-and-proofs/basics.en.md)

## Mathematical induction

<!-- match: математическая индукция, математической индукции, математическую индукцию, mathematical induction -->

Proving a claim for all n: a base case and a step “n implies n+1”. [More](modules/01-logic-and-proofs/basics.en.md)

## Loop invariant

<!-- match: инвариант цикла, инварианта цикла, loop invariant -->

A condition true before every loop iteration; used to prove correctness. [More](modules/01-logic-and-proofs/basics.en.md)

## Equivalence relation

<!-- match: отношение эквивалентности, отношения эквивалентности, equivalence relation, equivalence class -->

A reflexive, symmetric, transitive relation; it partitions a set into classes. [More](modules/02-sets-relations-functions/basics.en.md)

## Pigeonhole principle

<!-- match: принцип Дирихле, принципа Дирихле, pigeonhole principle -->

If n+1 objects go into n boxes, some box holds at least two. [More](modules/02-sets-relations-functions/basics.en.md)

## Countable set

<!-- match: счётное множество, счётного множества, счётные множества, countable set, countably infinite -->

A set whose elements can be numbered by the natural numbers. [More](modules/02-sets-relations-functions/basics.en.md)

## Diagonal argument

<!-- match: диагональный аргумент, диагонального аргумента, diagonal argument, diagonalization -->

Cantor’s technique: build an object differing from the n-th at position n. [More](modules/02-sets-relations-functions/basics.en.md)

## Binomial coefficient

<!-- match: биномиальный коэффициент, биномиального коэффициента, биномиальные коэффициенты, binomial coefficient -->

C(n, k): the number of ways to choose k of n elements, order ignored. [More](modules/03-combinatorics-and-probability/basics.en.md)

## Bayes' formula

<!-- match: формула Байеса, формулы Байеса, формулу Байеса, bayes' formula, bayes formula, bayes' theorem -->

Updates the probability of a hypothesis after new evidence. [More](modules/03-combinatorics-and-probability/basics.en.md)

## Expected value

<!-- match: математическое ожидание, математического ожидания, матожидание, expected value -->

The average of a random variable weighted by probabilities. [More](modules/03-combinatorics-and-probability/basics.en.md)

## Birthday paradox

<!-- match: парадокс дней рождения, парадокса дней рождения, birthday paradox, birthday problem -->

A collision among n random values from d is likely already near n ≈ √d. [More](modules/03-combinatorics-and-probability/basics.en.md)

## Handshake lemma

<!-- match: лемма о рукопожатиях, леммы о рукопожатиях, handshake lemma, handshaking lemma -->

The sum of vertex degrees equals twice the number of edges, so the number of odd vertices is even. [More](modules/04-graph-theory/basics.en.md)

## Euler path

<!-- match: эйлеров путь, эйлерова пути, эйлеров цикл, эйлерова цикла, euler path, euler circuit, eulerian path -->

A path through every edge exactly once; it exists by a degree-parity criterion. [More](modules/04-graph-theory/basics.en.md)

## Hamiltonian cycle

<!-- match: гамильтонов цикл, гамильтонова цикла, гамильтоновы циклы, hamiltonian cycle, hamiltonian path -->

A cycle visiting every vertex exactly once; finding one is NP-complete. [More](modules/04-graph-theory/basics.en.md)

## Bipartite graph

<!-- match: двудольный граф, двудольного графа, двудольные графы, bipartite graph, bipartite -->

A graph whose vertices split into two parts with edges only between parts; no odd cycles. [More](modules/04-graph-theory/basics.en.md)

## Chromatic number

<!-- match: хроматическое число, хроматического числа, chromatic number, раскраска графа, graph coloring -->

The smallest number of colors in a proper vertex coloring of a graph. [More](modules/04-graph-theory/basics.en.md)

## Planar graph

<!-- match: планарный граф, планарного графа, планарные графы, planar graph -->

A graph that can be drawn in the plane without crossing edges. [More](modules/04-graph-theory/basics.en.md)

## Cayley's formula

<!-- match: формула Кэли, формулы Кэли, cayley's formula, cayley formula -->

The number of labeled trees on n vertices is n^(n−2). [More](modules/04-graph-theory/basics.en.md)
