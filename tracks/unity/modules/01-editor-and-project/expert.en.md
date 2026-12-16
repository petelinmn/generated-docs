---
title: "Editor and project: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Editor and project: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Import

The source file (`.png`, `.fbx`) stays in `Assets/`, and the editor builds its internal representation in `Library/` with settings from `.meta`. A deleted `Library/` is rebuilt when the project is opened, but that takes long.

## Packages

`Packages/manifest.json` lists the dependencies, `packages-lock.json` fixes versions. Core packages (in 6.x they include the Input System) have the editor's version.

## Fast Enter Play Mode

In new Unity 6.7 projects entering Play does not reload the domain by default: static fields are not reset by themselves (see [the life cycle](../03-scripting-and-lifecycle/expert.en.md)).

## Reference

| Asset type | Extension |
|---|---|
| scene | `.unity` |
| prefab | `.prefab` |
| material | `.mat` |
| script | `.cs` |
| assembly | `.asmdef` |

An **assembly definition** splits scripts into assemblies: less recompilation and explicit dependencies.

## Gotchas

### Gotcha 1. A file moved in Explorer without `.meta`

The GUID changes and references become `Missing`.

### Gotcha 2. An object was tuned in Play

After stopping everything is rolled back.

### Gotcha 3. `Library/` in the repository

A huge repository and constant conflicts.

## Code review checklist

- [ ] `.meta` is committed with its file
- [ ] `Library/` and `Temp/` are ignored
- [ ] Force Text is on
- [ ] Large binaries are in LFS
- [ ] The editor version is fixed for the team
- [ ] There are no `Missing` references

## Interview questions

**1. What is `.meta`?**

<details><summary>Answer</summary>

A file with the GUID and import settings of an asset.

</details>

**2. What to commit?**

<details><summary>Answer</summary>

`Assets`, `Packages`, `ProjectSettings`.

</details>

**3. What not to commit?**

<details><summary>Answer</summary>

`Library`, `Temp`, `Logs`, `UserSettings`.

</details>

**4. Trick: can `Library` be deleted?**

<details><summary>Answer</summary>

Yes, it is rebuilt at the next opening.

</details>

**5. Why do references break on moving?**

<details><summary>Answer</summary>

`.meta` is lost: a new GUID.

</details>

**6. Why Force Text?**

<details><summary>Answer</summary>

Comparing and merging files.

</details>

**7. What is a prefab?**

<details><summary>Answer</summary>

An object template stored as an asset.

</details>

**8. Why `.asmdef`?**

<details><summary>Answer</summary>

Separate assemblies and dependencies.

</details>

**9. Where are project settings?**

<details><summary>Answer</summary>

`ProjectSettings/`.

</details>

**10. What happens to changes in Play?**

<details><summary>Answer</summary>

Changes to scene objects are rolled back.

</details>

## Cheat sheet

```text
commit: Assets/ (+ .meta), Packages/, ProjectSettings/
ignore: Library/ Temp/ Logs/ UserSettings/ Builds/
references = GUID from .meta, not the path
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
