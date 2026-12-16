---
title: "Quiz: moving to CoreCLR"
lang: en
track: unity
kind: module
doc: quiz
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
status: draft
updated: 2026-12-16
---

# Quiz: moving to CoreCLR

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens to statics without a domain reload?

- A) They are zeroed
- B) They become an error
- C) They move into an asset
- D) They survive between runs

<details><summary>Answer</summary>

**D.** A reset is needed.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many subscribers on the second run in the model?

- A) 2
- B) 1
- C) 0
- D) 3

<details><summary>Answer</summary>

**A.** They accumulated.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did `Reset` give back?

- A) Nothing
- B) A clean state
- C) An error
- D) The old score

<details><summary>Answer</summary>

**B.** Score 10, one subscriber.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is CoreCLR?

- A) Physics
- B) A shader language
- C) A .NET runtime
- D) A renderer

<details><summary>Answer</summary>

**C.** An execution environment.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Was the context with a reference unloaded?

- A) Yes
- B) Unloaded twice
- C) It crashed
- D) No

<details><summary>Answer</summary>

**D.** The object holds it.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to mark a deliberately kept field?

- A) `[NoAutoStaticsCleanup]`
- B) `[SerializeField]`
- C) `[Preserve]`
- D) `[Range]`

<details><summary>Answer</summary>

**A.** An explicit choice.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What holds old code?

- A) `.meta`
- B) A live thread or subscription
- C) A local variable after exit
- D) A comment

<details><summary>Answer</summary>

**B.** Roots.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with GC measurements?

- A) Do not measure
- B) Delete the Profiler
- C) Measure again
- D) Consider them the same

<details><summary>Answer</summary>

**C.** A different collector.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A static constructor on a second Play without reload?

- A) Runs
- B) Runs twice
- C) Causes an error
- D) Does not run again

<details><summary>Answer</summary>

**D.** Once per load.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does 6.7 give for preparation?

- A) A Project Auditor view of Mono behavior
- B) An automatic port of everything
- C) Removal of C#
- D) Nothing

<details><summary>Answer</summary>

**A.** By the announcement.
→ [Expert](expert.en.md)

</details>
