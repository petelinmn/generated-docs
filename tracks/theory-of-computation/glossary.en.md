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

## Euclidean algorithm

<!-- match: алгоритм Евклида, алгоритма Евклида, euclidean algorithm, euclid's algorithm -->

Finds the GCD of two numbers by replacing (a, b) with (b, a mod b); takes O(log n) steps. [More](modules/05-number-theory/basics.en.md)

## Coprime numbers

<!-- match: взаимно простые, взаимно простых, взаимно простыми, coprime, relatively prime -->

Numbers whose greatest common divisor is 1. [More](modules/05-number-theory/basics.en.md)

## Congruence modulo

<!-- match: сравнение по модулю, сравнения по модулю, сравнений по модулю, модульная арифметика, модульной арифметики, modular arithmetic, congruence -->

The notation a ≡ b (mod m): a and b leave the same remainder when divided by m. [More](modules/05-number-theory/basics.en.md)

## Modular inverse

<!-- match: обратный элемент по модулю, обратного элемента по модулю, обратный по модулю, modular inverse, modular multiplicative inverse -->

A number x with a·x ≡ 1 (mod m); exists only when GCD(a, m) = 1. [More](modules/05-number-theory/basics.en.md)

## Chinese remainder theorem

<!-- match: китайская теорема об остатках, китайской теоремы об остатках, китайскую теорему об остатках, chinese remainder theorem -->

A system of congruences with pairwise coprime moduli has a unique solution modulo their product. [More](modules/05-number-theory/basics.en.md)

## Euler's totient function

<!-- match: функция Эйлера, функции Эйлера, функцию Эйлера, euler's totient, totient function -->

φ(n) is the count of numbers from 1 to n that are coprime to n. [More](modules/05-number-theory/basics.en.md)

## Fermat's little theorem

<!-- match: малая теорема Ферма, малой теоремы Ферма, малую теорему Ферма, fermat's little theorem -->

For prime p and p ∤ a, a^(p−1) ≡ 1 (mod p). [More](modules/05-number-theory/basics.en.md)

## Miller–Rabin test

<!-- match: тест миллера — рабина, теста миллера — рабина, тест миллера-рабина, miller-rabin, miller–rabin -->

A probabilistic primality test that tells primes from composites quickly, including Carmichael numbers. [More](modules/05-number-theory/basics.en.md)

## Finite automaton

<!-- match: конечный автомат, конечного автомата, конечные автоматы, конечных автоматов, finite automaton, finite automata, finite-state machine -->

A model of computation with a finite number of states and no other memory; it reads a string and accepts or rejects it. [More](modules/06-finite-automata/basics.en.md)

## Regular language

<!-- match: регулярный язык, регулярного языка, регулярные языки, регулярных языков, regular language, regular languages -->

A language recognized by a finite automaton or described by a regular expression. [More](modules/06-finite-automata/basics.en.md)

## Pumping lemma

<!-- match: лемма о накачке, леммы о накачке, pumping lemma -->

A property of regular languages used to prove that a language is not regular. [More](modules/06-finite-automata/basics.en.md)

## Subset construction

<!-- match: построение подмножеств, построения подмножеств, subset construction, powerset construction -->

Turns an NFA into an equivalent DFA; DFA states are sets of NFA states. [More](modules/06-finite-automata/basics.en.md)

## ReDoS

<!-- match: redos -->

Denial of service through a regular expression: exponential time of a backtracking engine on a crafted input. [More](modules/06-finite-automata/basics.en.md)

## Context-free grammar

<!-- match: контекстно-свободная грамматика, контекстно-свободной грамматики, контекстно-свободные грамматики, кс-грамматика, кс-грамматики, context-free grammar, context-free grammars, cfg -->

A set of rules “nonterminal → string of symbols” where a nonterminal is replaced independently of its surroundings; allows nesting. [More](modules/07-context-free-languages/basics.en.md)

## Pushdown automaton

<!-- match: автомат с магазином, автомата с магазином, стековый автомат, стекового автомата, pushdown automaton, pushdown automata -->

A finite automaton with a stack of unbounded depth; recognizes context-free languages. [More](modules/07-context-free-languages/basics.en.md)

## Parse tree

<!-- match: дерево разбора, дерева разбора, деревья разбора, деревьев разбора, parse tree, parse trees -->

A tree showing how a string is derived from the start symbol of a grammar. [More](modules/07-context-free-languages/basics.en.md)

## Ambiguous grammar

<!-- match: неоднозначная грамматика, неоднозначной грамматики, неоднозначность грамматики, неоднозначность, ambiguous grammar, ambiguity -->

A grammar in which some string has several parse trees. [More](modules/07-context-free-languages/basics.en.md)

## Chomsky normal form

<!-- match: нормальная форма хомского, нормальной формы хомского, нормальную форму хомского, chomsky normal form -->

A grammar form in which every rule is `A → BC` or `A → a`. [More](modules/07-context-free-languages/basics.en.md)

## CYK algorithm

<!-- match: cyk, алгоритм кока — янгера — касами, cyk algorithm -->

Dynamic programming that checks whether a string belongs to the language of a grammar in Chomsky normal form, `O(n³)`. [More](modules/07-context-free-languages/basics.en.md)

## Chomsky hierarchy

<!-- match: иерархия хомского, иерархии хомского, chomsky hierarchy -->

Four nested classes of languages: regular, context-free, context-sensitive and unrestricted. [More](modules/07-context-free-languages/basics.en.md)

## Left recursion

<!-- match: левая рекурсия, левой рекурсии, левую рекурсию, left recursion, left-recursive -->

A rule in which a nonterminal begins its own right-hand side (`E → E + n`); makes top-down parsers loop forever. [More](modules/07-context-free-languages/basics.en.md)

## Turing machine

<!-- match: машина тьюринга, машины тьюринга, машину тьюринга, машиной тьюринга, turing machine, turing machines -->

A model of an algorithm: an infinite tape, a head and a finite set of states with a transition table. [More](modules/08-turing-machines/basics.en.md)

## Halting problem

<!-- match: проблема остановки, проблемы остановки, проблему остановки, halting problem -->

Whether a program halts on a given input; undecidable (Turing, 1936). [More](modules/08-turing-machines/basics.en.md)

## Decidable language

<!-- match: разрешимый язык, разрешимого языка, разрешимые языки, разрешимая задача, неразрешимая задача, неразрешима, decidable, undecidable -->

A language (or problem) for which an algorithm always halts with the correct answer. [More](modules/08-turing-machines/basics.en.md)

## Church–Turing thesis

<!-- match: тезис чёрча — тьюринга, тезиса чёрча — тьюринга, тезис чёрча-тьюринга, church-turing thesis, church–turing thesis -->

Everything computable by an algorithm is computable by a Turing machine; a thesis, not a theorem. [More](modules/08-turing-machines/basics.en.md)

## Rice's theorem

<!-- match: теорема райса, теоремы райса, теорему райса, rice's theorem -->

Any nontrivial property of a program's behavior is undecidable. [More](modules/08-turing-machines/basics.en.md)

## Reduction

<!-- match: редукция, редукции, редукцию, сведение задачи, сводимость, reduction, reductions -->

An algorithmic transformation of one problem into another preserving the answer; carries over undecidability or hardness. [More](modules/08-turing-machines/basics.en.md)

## Universal Turing machine

<!-- match: универсальная машина тьюринга, универсальной машины тьюринга, универсальная мт, universal turing machine -->

A machine that takes the description of another machine and an input and simulates it. [More](modules/08-turing-machines/basics.en.md)

## Class P

<!-- match: class p, the class p, p ≠ np, p = np, p versus np -->

Decision problems solvable in polynomial time; in theory, "efficiently solvable". [More](modules/09-complexity-classes/basics.en.md)

## Class NP

<!-- match: class np, the class np, np-complete, np-completeness, np-hard, np-hardness -->

Problems whose "yes" answers have a short certificate verifiable in polynomial time. It does not mean "non-polynomial". [More](modules/09-complexity-classes/basics.en.md)

## Certificate

<!-- match: certificate, certificates -->

A short proof of a "yes" answer (for example, the subset itself for subset sum) that is verified quickly. [More](modules/09-complexity-classes/basics.en.md)

## Cook–Levin theorem

<!-- match: cook–levin theorem, cook-levin theorem, cook–levin, cook-levin, cook's theorem -->

SAT is NP-complete: the first problem proved NP-complete; the others are proved by reduction. [More](modules/09-complexity-classes/advanced.en.md)

## Pseudo-polynomial time

<!-- match: pseudo-polynomial, pseudo-polynomially -->

Time polynomial in the magnitude of the numbers but exponential in the length of their encoding (dynamic programming for subset sum). [More](modules/09-complexity-classes/advanced.en.md)

## Approximation algorithm

<!-- match: approximation algorithm, approximation algorithms, approximation ratio -->

A fast algorithm with a proved guarantee: the answer is no worse than `ρ·OPT` on every input. [More](modules/10-coping-with-hardness/basics.en.md)

## Parameterized algorithm (FPT)

<!-- match: fpt, parameterized algorithm, parameterized algorithms, fixed-parameter tractable -->

Time `f(k)·nᶜ`: the exponential depends only on a small parameter `k`, not on the input size. [More](modules/10-coping-with-hardness/advanced.en.md)

## Kernel

<!-- match: kernelization, kernel of a problem, problem kernel -->

A polynomial transformation that shrinks the input to a size depending only on the parameter `k`, with the same answer. [More](modules/10-coping-with-hardness/advanced.en.md)

## Approximation scheme (PTAS, FPTAS)

<!-- match: ptas, fptas, approximation scheme, approximation schemes -->

A `(1 + ε)` approximation for any `ε`; for an FPTAS the time is polynomial in both `n` and `1/ε`. [More](modules/10-coping-with-hardness/advanced.en.md)

## DPLL and CDCL

<!-- match: dpll, cdcl, sat solver, sat solvers -->

The algorithms of SAT solvers: backtracking with unit propagation (DPLL), extended with conflict-driven learning (CDCL). [More](modules/10-coping-with-hardness/advanced.en.md)
