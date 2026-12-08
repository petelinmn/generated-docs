---
title: "Quiz: CI for a .NET application"
lang: en
track: cicd
kind: recipe
doc: quiz
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Quiz: CI for a .NET application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In what order do the commands run?

- A) test, restore, build
- B) restore, build, test
- C) test, build, restore
- D) build, restore, test

<details><summary>Answer</summary>

**B.** Each step relies on the previous one.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `actions/setup-dotnet` do?

- A) Runs tests
- B) Clones the repository
- C) Installs the requested SDK
- D) Builds the project

<details><summary>Answer</summary>

**C.** `checkout` fetches the code.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which configuration does CI usually verify?

- A) Debug
- B) Both are always mandatory
- C) None
- D) Release

<details><summary>Answer</summary>

**D.** That is what gets shipped.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What happens on a failing test?

- A) The job fails
- B) The test retries itself
- C) Only a warning
- D) The release is published

<details><summary>Answer</summary>

**A.** A non-zero exit code.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A package version changed, the lock file did not, `--locked-mode`:

- A) A warning
- B) Error NU1004
- C) The lock file updates itself
- D) The old version, silently

<details><summary>Answer</summary>

**B.** That is the point of the mode.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Where to make warnings errors in CI only?

- A) In `README`
- B) Impossible
- C) A `CI` condition in `Directory.Build.props`
- D) In `.gitignore`

<details><summary>Answer</summary>

**C.** MSBuild reads environment variables.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Reports are needed even when tests fail. The step condition:

- A) `success()`
- B) No condition
- C) `failure()` only
- D) `!cancelled()`

<details><summary>Answer</summary>

**D.** The default is `success()`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `cache: true` cache?

- A) NuGet packages
- B) The `bin` folder
- C) Test results
- D) SDK

<details><summary>Answer</summary>

**A.** The key comes from lock files.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A test filter matched nothing. The result:

- A) All tests run
- B) Exit code 8
- C) Success
- D) Exit code 2

<details><summary>Answer</summary>

**B.** The platform treats it as an error.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why did unchanged code suddenly fail to build?

- A) The date changed
- B) It cannot happen
- C) NuGet Audit found a new vulnerability
- D) The cache expired

<details><summary>Answer</summary>

**C.** The warning became an error.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Which permission does Trusted Publishing need?

- A) `contents: write`
- B) `packages: delete`
- C) None
- D) `id-token: write`

<details><summary>Answer</summary>

**D.** An OIDC token is issued.
→ [Expert theory](expert.en.md)

</details>
