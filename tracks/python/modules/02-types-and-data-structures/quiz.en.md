---
title: "Quiz: types and data structures"
lang: en
track: python
kind: module
doc: quiz
slug: 02-types-and-data-structures
part: 1
tags: [types, mutability, identity, equality, list, tuple, dict, set]
versions: "Python 3.12+"
status: verified
updated: 2027-01-02
---

# Quiz: types and data structures

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which operator checks that two variables refer to one object?

- A) `==`
- B) `is`
- C) `===`
- D) `in`

<details>
<summary>Answer</summary>

**B.** `is` compares identity. `==` compares values, Python has no `===`, and `in` checks membership.

→ [Basics](basics.en.md#references-copies-and-identity)

</details>

## 2. 🟢 Which type is mutable?

- A) `tuple`
- B) `str`
- C) `list`
- D) `frozenset`

<details>
<summary>Answer</summary>

**C.** A list is changed by `append`, `pop`, and assignment by index or slice. String methods return a new string; a tuple and a `frozenset` have no mutating methods.

→ [Basics](basics.en.md#how-data-is-organised-in-python)

</details>

## 3. 🟢 What does `{"a": 1}.get("b", "unknown")` return?

- A) `None`
- B) Nothing: it raises `KeyError`
- C) `"unknown"`
- D) `False`

<details>
<summary>Answer</summary>

**C.** `get` returns its second argument when the key is absent; without it the result would be `None`. `KeyError` comes from `d["b"]`.

→ [Basics](basics.en.md#dictionary)

</details>

## 4. 🟢 What does this code print?

```python
a = [1, 2]
b = a
b.append(3)
print(a)
```

- A) `[1, 2]`
- B) `[1, 2, 3]`
- C) `[3]`
- D) It raises an error

<details>
<summary>Answer</summary>

**B.** The assignment `b = a` does not copy the list: both variables refer to one object. Option A would be right for `b = a.copy()`.

→ [Basics](basics.en.md#references-copies-and-identity)

</details>

## 5. 🟡 How does a deep copy differ from a shallow one?

- A) It does not, they are synonyms
- B) A deep copy also copies nested mutable objects
- C) A shallow copy copies the whole object graph
- D) A deep copy returns the very same object

<details>
<summary>Answer</summary>

**B.** `copy()` and a slice create a new outer container with the old references inside, `deepcopy` walks the whole graph.

→ [Advanced](advanced.en.md#changing-a-copy-without-touching-the-original)

</details>

## 6. 🟡 The orders `[("Ann", 30), ("Bob", 50), ("Cid", 30)]` are sorted with `key=lambda o: o[1]`. In what order will Ann and Cid be?

- A) Ann, Cid, as in the original list
- B) Cid, Ann
- C) The order is undefined
- D) An error: the keys are equal

<details>
<summary>Answer</summary>

**A.** Sorting is stable: elements with equal keys keep their original order. Equal keys are not an error.

→ [Advanced](advanced.en.md#sorting-by-a-key)

</details>

## 7. 🟡 A loop over 100,000 records runs `if record_id in known_ids`, where `known_ids` is a list of 50,000 numbers. What speeds the code up most?

- A) Sorting the list
- B) Replacing `in` with `known_ids.index(...)`
- C) Building `set(known_ids)` once before the loop
- D) Building `set(known_ids)` inside the condition

<details>
<summary>Answer</summary>

**C.** A set lookup is O(1) on average instead of O(n). Sorting does not help the `in` operator, `index` walks the list just the same, and building a set on every iteration costs O(n) by itself.

→ [Advanced](advanced.en.md#what-operations-cost)

</details>

## 8. 🟡 Which statements about money are true? Choose all

- [ ] A) `Decimal("0.1") * 3 == Decimal("0.3")`
- [ ] B) `Decimal(0.1)` is exactly one tenth
- [ ] C) An amount can be stored as a whole number of cents
- [ ] D) `quantize` lets you choose the rounding rule

<details>
<summary>Answer</summary>

**A, C, D.** B is false: `Decimal(0.1)` reproduces the binary approximation exactly, `0.1000000000000000055…`. Create a `Decimal` from a string.

→ [Advanced](advanced.en.md#money-and-fractions)

</details>

## 9. 🟡 Find the mistake

```python
stock = {"mouse": 9, "cable": 0}
for name in stock:
    if stock[name] == 0:
        del stock[name]
```

<details>
<summary>Answer</summary>

Removing a key during iteration raises `RuntimeError: dictionary changed size during iteration`. The fix is a new dictionary:

```python
stock = {"mouse": 9, "cable": 0}
stock = {name: qty for name, qty in stock.items() if qty}
print(stock)
```

```text
{'mouse': 9}
```

→ [Advanced](advanced.en.md#dictionaries-merging-iterating-views)

</details>

## 10. 🔴 How many elements does the dictionary `{1: "a", 1.0: "b", True: "c"}` have?

- A) 3
- B) 2
- C) 1
- D) It raises `TypeError`

<details>
<summary>Answer</summary>

**C.** `1 == 1.0 == True` and the hashes are equal too, so this is one key. The result is `{1: 'c'}`: the first key, the last value.

→ [Expert](expert.en.md#4-different-literals-one-key)

</details>

## 11. 🔴 What happens to `record` after this code?

```python
record = (["mouse"], 2)
record[0] += ["cable"]
```

- A) Nothing changes
- B) The inner list grows, but `TypeError` is raised
- C) The list grows without an error
- D) The tuple turns into a list

<details>
<summary>Answer</summary>

**B.** `+=` first extends the list in place, then tries to write the result into the tuple. The first step succeeds, the second raises `TypeError`.

→ [Expert](expert.en.md#1--with-an-element-of-a-tuple)

</details>

## 12. 🔴 Open question

An object of your own class was put into a dictionary as a key, and then the field its hash is computed from was changed. Why can the entry no longer be found, and how do you fix it?

<details>
<summary>Key points of a good answer</summary>

- The slot is chosen by the hash at the time of insertion; the new hash points to another slot.
- With the old value the slot is found, but the `==` comparison returns `False`.
- The entry stays in the dictionary and takes memory, `len` does not change.
- Make keys immutable: a tuple, a `frozenset`, `@dataclass(frozen=True)`.

→ [Expert](expert.en.md#the-dictionary-and-the-set)

</details>
