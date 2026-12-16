---
title: "Quiz: editor and project"
lang: en
track: unity
kind: module
doc: quiz
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
status: draft
updated: 2026-12-16
---

# Quiz: editor and project

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do references between assets rely on?

- A) The GUID from `.meta`
- B) The path
- C) The file name
- D) The import order

<details><summary>Answer</summary>

**A.** The path may change.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is not committed?

- A) `ProjectSettings/`
- B) `Library/`
- C) `Assets/`
- D) `Packages/`

<details><summary>Answer</summary>

**B.** It is a cache.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the model show on moving without `.meta`?

- A) The file was deleted
- B) A compile error
- C) A broken reference
- D) Nothing changed

<details><summary>Answer</summary>

**C.** A new GUID.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens to object edits in Play?

- A) They are kept
- B) They go into the prefab
- C) They are written to Git
- D) They are lost

<details><summary>Answer</summary>

**D.** A test mode.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why Git LFS?

- A) For large binary files
- B) For `.cs`
- C) For `.meta`
- D) Instead of `.gitignore`

<details><summary>Answer</summary>

**A.** The history does not bloat.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does Force Text give?

- A) Encryption
- B) Readable scenes and merging
- C) A faster build
- D) Less memory

<details><summary>Answer</summary>

**B.** YAML.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is in `manifest.json`?

- A) Quality settings
- B) Asset GUIDs
- C) Package dependencies
- D) A list of scenes

<details><summary>Answer</summary>

**C.** Packages.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is in `Library/`?

- A) Sources
- B) Player builds
- C) Licenses
- D) Import results

<details><summary>Answer</summary>

**D.** It is rebuilt.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What changed by default in new 6.7 projects?

- A) Entering Play without a domain reload
- B) `.meta` removed
- C) Scenes became binary
- D) C# dropped

<details><summary>Answer</summary>

**A.** Fast Enter Play Mode.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why `.asmdef`?

- A) To replace packages
- B) Less recompilation and explicit dependencies
- C) To encrypt code
- D) To store scenes

<details><summary>Answer</summary>

**B.** Assemblies.
→ [Expert](expert.en.md)

</details>
