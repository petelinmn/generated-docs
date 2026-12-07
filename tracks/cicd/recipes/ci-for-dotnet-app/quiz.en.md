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
updated: 2026-12-07
---

# Quiz: CI for a .NET application

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `actions/setup-dotnet` do?

- A) Clones the repository
- B) Installs the requested SDK
- C) Builds the project
- D) Runs tests

<details><summary>Answer</summary>

**B.** `checkout` fetches the code.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which configuration does CI usually verify?

- A) Both are always mandatory
- B) None
- C) Release
- D) Debug

<details><summary>Answer</summary>

**C.** That is what gets shipped.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 What happens on a failing test?

- A) The test retries itself
- B) Only a warning
- C) The release is published
- D) The job fails

<details><summary>Answer</summary>

**D.** A non-zero exit code.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A package version changed, the lock file did not, `--locked-mode`:

- A) Error NU1004
- B) The lock file updates itself
- C) The old version, silently
- D) A warning

<details><summary>Answer</summary>

**A.** That is the point of the mode.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Where to make warnings errors in CI only?

- A) Impossible
- B) A `CI` condition in `Directory.Build.props`
- C) In `.gitignore`
- D) In `README`

<details><summary>Answer</summary>

**B.** MSBuild reads environment variables.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Reports are needed even when tests fail. The step condition:

- A) No condition
- B) `failure()` only
- C) `!cancelled()`
- D) `success()`

<details><summary>Answer</summary>

**C.** The default is `success()`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `cache: true` cache?

- A) The `bin` folder
- B) Test results
- C) SDK
- D) NuGet packages

<details><summary>Answer</summary>

**D.** The key comes from lock files.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A test filter matched nothing. The result:

- A) Exit code 8
- B) Success
- C) Exit code 2
- D) All tests run

<details><summary>Answer</summary>

**A.** The platform treats it as an error.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why did unchanged code suddenly fail to build?

- A) It cannot happen
- B) NuGet Audit found a new vulnerability
- C) The cache expired
- D) The date changed

<details><summary>Answer</summary>

**B.** The warning became an error.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Which permission does Trusted Publishing need?

- A) `packages: delete`
- B) None
- C) `id-token: write`
- D) `contents: write`

<details><summary>Answer</summary>

**C.** An OIDC token is issued.
→ [Expert theory](expert.en.md)

</details>
