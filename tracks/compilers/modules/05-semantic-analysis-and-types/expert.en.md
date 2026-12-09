---
title: "Semantic Analysis and Types: Expert Theory"
lang: en
track: compilers
kind: module
doc: expert
slug: 05-semantic-analysis-and-types
part: 3
tags: [semantic-analysis, symbol-table, type-checking, type-inference, unification, constant-folding, scope, static-typing]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Semantic Analysis and Types: Expert Theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: tasks of semantic analysis

| Task | What is checked | Result |
|---|---|---|
| Name resolution | every use is linked to a declaration | a "use → declaration" link |
| Declaration checks | no duplicate declarations in one scope | an "already declared" error |
| Type checking | types of operands, arguments, assignments | the type of every expression |
| Control-flow checks | `return` in a function, `break` in a loop, unreachable code | errors and warnings |
| Definite assignment | a variable received a value before being read | a "use of unassigned" error |
| Modifier checks | `const`, visibility, abstract members | access errors |

## Reference: type systems

| Property | Options | Example |
|---|---|---|
| When checked | static / dynamic | C# / Python |
| Strictness | strong (no unsafe implicit conversions) / weak | Python / JavaScript |
| Inference | none / local / full | Java 8 / `var` in C# / Haskell, OCaml |
| Type equality | nominal (by name) / structural (by shape) | C# / TypeScript |
| Polymorphism | parametric (generics), subtyping, ad hoc (overloading) | `List<T>` / inheritance / overloading |
| `null` values | any reference type / a separate nullable type | Java / C# with nullable reference types |

> ⚠️ Check: the language examples in the table are given from general knowledge and were not verified against documentation; the "strong/weak" classification is informal.

## Internals

- **Analysis passes**: often split into separate passes — building the symbol table, name resolution, type checking, control-flow checking; each pass adds annotations to the tree.
- **The annotated tree**: types and links to declarations are written into nodes or into side tables (`node → type`), so that the parser classes stay unchanged.
- **Error positions**: a node stores a range of source text; a message gives the line and column, and often underlines the fragment.
- **Hindley–Milner inference**: handles `let`-polymorphism through generalization at `let` and instantiation at use; in the mini version from the [advanced theory](advanced.en.md) the variables are monomorphic.
- **Bidirectional typing** combines "bottom-up" inference with "top-down" checking against an expected type; it is used in languages with subtyping and generics.
- **Declaration order**: for mutually recursive functions, first collect all signatures, then check the bodies.

## Gotchas

### Widening int → float loses precision

Implicit widening of an integer to a float is allowed in this mini-language, but it can change the value:

```python
big = 2 ** 53 + 1
print(big, float(big), int(float(big)) == big)           # implicit int -> float widening can lose precision
print(float(2 ** 53) == float(2 ** 53 + 1))
```

```text
9007199254740993 9007199254740992.0 False
True
```

`2**53 + 1` becomes `2**53`, and the comparison after converting back is false. That is why languages either forbid such implicit conversion for large integers (`long` → `float` needs an explicit cast in C#) or document the loss.

> ⚠️ Check: the statement about the explicit `long` → `float` cast in C# is given from the specification from memory.

### Constant folding must reproduce run-time arithmetic

```python
x, y = 0.1, 0.2
at_runtime = x + y
at_compile_time = 0.1 + 0.2                              # what a constant-folding compiler would store
print(at_compile_time, at_runtime == at_compile_time)    # folding must use the same arithmetic as the runtime
print(at_compile_time == 0.3)
```

```text
0.30000000000000004 True
False
```

The result of `0.1 + 0.2` at compile time must match the result at run time (and it is not `0.3`), otherwise the optimization changes program behavior. If the compiler computes in a different precision (for example an extended one), behavior diverges.

### Side effects and simplifications

Simplifying `x * 0` → `0` is correct only if `x` has no side effects (a function call that prints). For `NaN` and infinity it is wrong even for pure floating-point `x`: `NaN * 0` is `NaN`, not `0`. In the [exercise](exercises.en.md) the rule is applied only to pure subexpressions.

### An avalanche of errors

Without a poison type, one wrong statement produces dozens of messages about dependent expressions. The user wastes time and misses the root cause.

### Scope and declaration order

Use before declaration in the same scope must be told apart from use inside a function declared above: the first is an error, the second (mutual recursion) is allowed. That is why signatures are collected before the bodies are checked.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| Explicit type annotations | simple messages, fast checking | verbosity |
| Local inference (`var`) | less noise, predictable | works inside functions |
| Full Hindley–Milner | almost no annotations | complex error messages, limits with subtyping |
| Gradual typing | compatible with dynamic code | the boundary between typed and untyped is unpredictable |

## Interview questions

1. **What does semantic analysis check and how does it differ from syntactic analysis?** <details><summary>Answer</summary>Syntactic analysis checks the shape against a grammar; semantic analysis checks meaning: declarations, types, scopes, control flow.</details>
2. **What is a symbol table?** <details><summary>Answer</summary>A structure mapping names to information about them (type, scope, declaration); for nested scopes, a stack of dictionaries.</details>
3. **How does static typing differ from dynamic typing?** <details><summary>Answer</summary>Static checks types before running, dynamic at run time.</details>
4. **Strong vs weak typing: what is the difference?** <details><summary>Answer</summary>Strong does not allow implicit unsafe conversions; the boundary is fuzzy, it is not a formal property.</details>
5. **What is type inference?** <details><summary>Answer</summary>Automatic discovery of types from how values are used, without annotations.</details>
6. **What does unification do?** <details><summary>Answer</summary>It solves equations between types by substituting types for type variables; on a contradiction it reports an error.</details>
7. **Why is the occurs check needed?** <details><summary>Answer</summary>To avoid creating infinite types like `a = a -> b` (for example for `x x`).</details>
8. **What is a poison (error) type?** <details><summary>Answer</summary>A special type for an erroneous expression: it suppresses repeated messages about the same problem.</details>
9. **Nominal vs structural typing?** <details><summary>Answer</summary>Nominal compares types by name (C#), structural by the shape of members (TypeScript).</details>
10. **What is constant folding?** <details><summary>Answer</summary>Evaluating constant expressions at compile time; it must reproduce run-time arithmetic.</details>
11. **Why can't `x * 0` always be replaced by `0`?** <details><summary>Answer</summary>Because of the side effects of `x` and `NaN`/infinity values for floats.</details>
12. **What is let-polymorphism?** <details><summary>Answer</summary>The ability to use a value defined with `let` at different types, through generalization at definition and instantiation at use.</details>
13. **How do you check mutually recursive functions?** <details><summary>Answer</summary>First collect the signatures of all functions, then check the bodies.</details>

## Cheat sheet

- The grammar checks shape, semantics checks meaning: names, types, control flow.
- A symbol table is a stack of scopes; accumulate errors, a poison type suppresses the avalanche.
- Type inference = type variables + unification + the occurs check.
- Constant folding: the same arithmetic, do not fold run-time errors, do not lose side effects.
- Explicit type conversions are safer than implicit ones.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [Tree-walking interpreter: expert theory](../04-tree-walking-interpreter/expert.en.md)

## Sources

- [Python: Floating Point Arithmetic: Issues and Limitations](https://docs.python.org/3/tutorial/floatingpoint.html)
- [Python: PEP 484 — Type Hints](https://peps.python.org/pep-0484/)
- [Wikipedia: Hindley–Milner type system](https://en.wikipedia.org/wiki/Hindley%E2%80%93Milner_type_system)
- [Crafting Interpreters: Resolving and Binding](https://craftinginterpreters.com/resolving-and-binding.html)
