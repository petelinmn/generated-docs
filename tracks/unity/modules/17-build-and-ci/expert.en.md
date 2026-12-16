---
title: "Build and CI: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Build and CI: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## IL2CPP and code stripping

Managed code is **stripped**: what is called only through reflection may vanish. `link.xml` and `[Preserve]` help.

## Build size

The build report and the editor log show the largest assets.

## Signing and stores

Mobile and console builds are signed with keys; consoles require separate agreements and SDKs.

## Reference

| Flag | Purpose |
|---|---|
| `-batchmode` | without an interface |
| `-quit` | exit after the commands |
| `-projectPath` | the project |
| `-buildTarget` | the platform |
| `-executeMethod` | a static method |
| `-logFile` | the log |

## Gotchas

### Gotcha 1. `-quit` with `-runTests`

The tests will not make it.

### Gotcha 2. Works in the editor, fails in IL2CPP

Reflection code was stripped.

### Gotcha 3. `using UnityEditor` in an ordinary script

The player build does not compile: keep it in an `Editor` folder.

## Code review checklist

- [ ] The build is by script, not by hand
- [ ] The exit code reflects the result
- [ ] Secrets are not in the repository
- [ ] The `Library` cache in CI
- [ ] The player build is checked, not only the editor
- [ ] The editor version is fixed

## Interview questions

**1. Mono against IL2CPP?**

<details><summary>Answer</summary>

JIT against conversion to C++.

</details>

**2. What does `-batchmode` do?**

<details><summary>Answer</summary>

Runs without an interface.

</details>

**3. How to call your own build?**

<details><summary>Answer</summary>

`-executeMethod`.

</details>

**4. Trick: why did a method vanish in a build?**

<details><summary>Answer</summary>

Stripping.

</details>

**5. Where to keep editor code?**

<details><summary>Answer</summary>

In an `Editor` folder.

</details>

**6. How does CI learn of a failure?**

<details><summary>Answer</summary>

By the exit code.

</details>

**7. What to cache?**

<details><summary>Answer</summary>

`Library/`.

</details>

**8. Where are the license and keys?**

<details><summary>Answer</summary>

In CI secrets.

</details>

**9. Is `-quit` needed for tests?**

<details><summary>Answer</summary>

No.

</details>

**10. How to keep a type from stripping?**

<details><summary>Answer</summary>

`link.xml` or `[Preserve]`.

</details>

## Cheat sheet

```text
Unity -batchmode -quit -projectPath . -executeMethod Build.Run -logFile build.log
tests: -runTests (no -quit)
non-zero exit on failure
IL2CPP stripping: link.xml / [Preserve]
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Editor command line arguments](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor)
- [Unity: Test Framework command line](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/reference-command-line)
