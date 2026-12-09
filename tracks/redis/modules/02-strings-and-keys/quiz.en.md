---
title: "Quiz: strings and keys"
lang: en
track: redis
kind: module
doc: quiz
slug: 02-strings-and-keys
part: 1
tags: [redis, string, scan, counter, compare-and-set]
status: draft
updated: 2026-12-09
---

# Quiz: strings and keys

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 `MSETNX y 3 z 4` is run when `y` exists and `z` does not. What is the result?

- A) `z` is created, `y` is kept
- B) Both are written
- C) The reply is `0` and nothing is written
- D) An error

<details><summary>Answer</summary>

**C.** `MSETNX` is all or nothing: one existing key stops the whole write, and `z` is not created.
→ [Basic theory](basics.en.md#several-keys-at-once)

</details>

## 2. 🟢 What does `GETRANGE s 0 4` return for `"Hello, Redis"`?

- A) `"Hell"`
- B) `"Hello"`
- C) `"Hello,"`
- D) `"o, Re"`

<details><summary>Answer</summary>

**B.** Both indexes are inclusive: positions 0 to 4 are five characters.
→ [Basic theory](basics.en.md#working-with-the-text)

</details>

## 3. 🟢 Which command writes a value only if the key does not already exist, and gives it a 5-second life, in one step?

- A) `SETNX k v` then `EXPIRE k 5`
- B) `SET k v NX EX 5`
- C) `SET k v XX EX 5`
- D) `MSET k v EX 5`

<details><summary>Answer</summary>

**B.** One command, so no crash can leave a key without a lifetime. A uses two commands, C writes only an existing key, D is not valid.
→ [Basic theory](basics.en.md#writing-conditionally)

</details>

## 4. 🟡 A `SCAN 0 MATCH other:* COUNT 100` call returns an empty list and a non-zero cursor. What should the client do?

- A) Stop: there are no matches
- B) Continue with the returned cursor until it is `0`
- C) Retry with cursor `0`
- D) Raise `COUNT` to 1000 and stop

<details><summary>Answer</summary>

**B.** `MATCH` filters after the entries are examined, so batches can be empty. Only the cursor `0` ends the iteration. In the measurement, 8 of 10 batches were empty.
→ [Advanced theory](advanced.en.md#how-scan-behaves)

</details>

## 5. 🟡 Which statements about `SCAN` are true? Choose all.

- A) A key present for the whole iteration is returned at least once
- B) A key may be returned more than once
- C) `COUNT` is the exact number of keys returned
- D) `MATCH` makes the iteration cheaper because the server skips non-matching keys

<details><summary>Answer</summary>

**A, B.** C is wrong: `COUNT` is a hint about the work per call. D is wrong: the filter is applied after the entries are examined, so the whole keyspace is still walked.
→ [Advanced theory](advanced.en.md#how-scan-behaves)

</details>

## 6. 🟡 Why is `INCR rate:key` followed by `EXPIRE rate:key 60` risky?

- A) `EXPIRE` is slow
- B) A crash between the two commands leaves a counter that never expires
- C) `INCR` resets the TTL
- D) It is not risky

<details><summary>Answer</summary>

**B.** The two steps are not atomic. Put the time window in the key name with a TTL longer than the window, or use a transaction or script.
→ [Advanced theory](advanced.en.md#a-counter-with-a-time-window)

</details>

## 7. 🟡 When should a value be a hash rather than a string?

- A) When fields of the object change independently
- B) When the object is a cached JSON response read whole
- C) When you need a TTL per object
- D) Never: strings are always enough

<details><summary>Answer</summary>

**A.** Hash fields update without reading and rewriting the whole value. B and C fit a string.
→ [Advanced theory](advanced.en.md#strings-or-hashes-for-objects)

</details>

## 8. 🔴 What does `INCR z` return after `SET z 007`?

- A) `8`
- B) `1`
- C) An error `value is not an integer or out of range`
- D) `7`

<details><summary>Answer</summary>

**C.** Only the canonical integer form is accepted: leading zeros, `-0` and spaces are rejected.
→ [Expert theory](expert.en.md#2-incr-rejects-numbers-that-look-odd)

</details>

## 9. 🔴 `STRLEN` of the string `"héllo"` is 6, not 5. Why?

- A) A bug in Redis
- B) It counts bytes, and `é` is two bytes in UTF-8
- C) It counts the terminating zero
- D) It counts words

<details><summary>Answer</summary>

**B.** Redis strings are byte sequences; `GETRANGE u 0 1` even returns half of the character.
→ [Expert theory](expert.en.md#4-getrange-clamps-strlen-counts-bytes)

</details>

## 10. 🔴 What does `SET lst v IFEQ a` return when `lst` holds a list, and what when `lst` does not exist?

- A) An error in both cases
- B) `(nil)` in both cases
- C) `WRONGTYPE` for the list, `(nil)` for the missing key
- D) `OK` for the missing key

<details><summary>Answer</summary>

**C.** A condition on a key of the wrong type is an error; a missing key just does not match, and `IFEQ` never creates a key.
→ [Expert theory](expert.en.md#6-a-condition-on-the-wrong-type-is-an-error-on-a-missing-key-a-nil)

</details>
