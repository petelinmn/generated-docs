---
title: "Exercises: editor and project"
lang: en
track: unity
kind: module
doc: exercises
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
status: draft
updated: 2026-12-16
---

# Exercises: editor and project

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. `.gitignore`

Write ignores for a project.

<details><summary>Hint</summary>

Cache and personal files.

</details>

<details><summary>Solution</summary>

```gitignore
/Library/
/Temp/
/Logs/
/UserSettings/
/Builds/
```

</details>

## 2. LFS

Add PNG and FBX to LFS.

<details><summary>Hint</summary>

`git lfs track`.

</details>

<details><summary>Solution</summary>

```bash
git lfs track "*.png" "*.fbx"
git add .gitattributes
```

</details>

## 3. A broken reference

How to fix `Missing` after a move?

<details><summary>Hint</summary>

Bring `.meta` back.

</details>

<details><summary>Solution</summary>

Restore the original `.meta` from Git and move the file together with it.

</details>
