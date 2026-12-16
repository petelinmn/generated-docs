---
title: "Quiz: assets and Addressables"
lang: en
track: unity
kind: module
doc: quiz
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
status: draft
updated: 2026-12-16
---

# Quiz: assets and Addressables

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What loads assets on demand?

- A) Import
- B) A tag
- C) Addressables
- D) A direct reference

<details><summary>Answer</summary>

**C.** By address.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What after one `Release` of two?

- A) Unloaded
- B) An error
- C) Deleted from disk
- D) The asset is loaded

<details><summary>Answer</summary>

**D.** The count is 1.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How many disk reads in the model?

- A) One
- B) Two
- C) None
- D) Three

<details><summary>Answer</summary>

**A.** The second from cache.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What affects texture memory?

- A) Scene order
- B) Compression and size
- C) The file name
- D) A tag

<details><summary>Answer</summary>

**B.** Import.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is `Resources` bad?

- A) Editor only
- B) No texture support
- C) Everything gets into the build
- D) It does not load

<details><summary>Answer</summary>

**C.** No selectivity.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why `AssetReference`?

- A) Encryption
- B) A copy
- C) Compression
- D) Deferred loading

<details><summary>Answer</summary>

**D.** It does not drag at once.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a remote catalog give?

- A) Content updates without a new version
- B) Code updates
- C) Faster physics
- D) Free hosting

<details><summary>Answer</summary>

**A.** Assets only.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to group?

- A) By name length
- B) What is used together
- C) Alphabetically
- D) All in one

<details><summary>Answer</summary>

**B.** Less excess.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 When is a bundle unloaded?

- A) Never
- B) On pause
- C) When all its assets are released
- D) After the first `Release`

<details><summary>Answer</summary>

**C.** References.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does a shared texture grow the build?

- A) Compression is always off
- B) Because of code
- C) Because of the scene
- D) It is duplicated in several bundles

<details><summary>Answer</summary>

**D.** Move it into a group.
→ [Expert](expert.en.md)

</details>
