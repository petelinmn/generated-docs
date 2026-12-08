---
title: "Quiz: string algorithms"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: string algorithms

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Complexity of KMP?

- A) `O(n·m)`
- B) `O(n + m)`
- C) `O(m log n)`

<details><summary>Answer</summary>

**B.** The table in `O(m)`, the pass in `O(n)`. A is naive search, C is suffix array lookup.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a trie give?

- A) fast prefix lookup
- B) compression of any text
- C) sorting in `O(1)`

<details><summary>Answer</summary>

**A.** The prefix path leads to all continuations. Neither compression nor constant-time sorting is promised.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print("banana".count("ana"))
```

<details><summary>Answer</summary>

```text
1
```

`count` counts non-overlapping occurrences.

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is `pi[i]`?

<details><summary>Answer</summary>

The length of the longest proper prefix equal to a suffix of `s[:i+1]`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Find the bug: Rabin–Karp reports a match on equal hashes

<details><summary>Answer</summary>

Different strings may share a hash; compare the substring.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you search a thousand words in a large text?

<details><summary>Answer</summary>

Build an Aho–Corasick automaton and traverse the text once.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why can `"é" == "é"` be `False`?

<details><summary>Answer</summary>

One is a single code point, the other a letter plus a combining mark.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does `casefold` differ from `lower`?

<details><summary>Answer</summary>

It is more aggressive and meant for caseless comparison.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why a suffix array if there is KMP?

<details><summary>Answer</summary>

KMP reads the whole text each time; the array answers a new pattern in `O(m log n)`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you build autocomplete for a search box?

<details><summary>Key points of a good answer</summary>

- A trie or a sorted array with binary search by prefix.
- Keep the most frequent suggestions in nodes.
- Normalize case and Unicode.
- Consider memory and updates.

→ [Expert](expert.en.md)

</details>
