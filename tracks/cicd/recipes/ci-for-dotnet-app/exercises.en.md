---
title: "Exercises: CI for a .NET application"
lang: en
track: cicd
kind: recipe
doc: exercises
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: CI for a .NET application

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Package version from a tag

**Task:** build a package with version 2.0.1.

**Expected result:** a file name with the version.

<details><summary>Hint</summary>

`-p:Version=`.

</details>

<details><summary>Solution</summary>

```console
$ dotnet pack src/Pricing -c Release -o out -p:Version=2.0.1
  Restored src/Pricing/Pricing.csproj (in 65 ms).
  Successfully created package 'out/Pricing.2.0.1.nupkg'.
```

</details>

## 2. Zero tests

**Task:** run the tests with a filter that matches no method and explain the code.

**Expected result:** total: 0 and code 8.

<details><summary>Hint</summary>

`--filter-method`.

</details>

<details><summary>Solution</summary>

```console
$ dotnet test -c Release --no-build --filter-method *Missing
  total: 0
  failed: 0
  succeeded: 0
$ echo $?
8
```

</details>

## 3. A workflow for two SDK versions

**Task:** write a matrix over `10.0.x` and `11.0.x` (the project must then target `net10.0`).

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`matrix.dotnet`.

</details>

<details><summary>Solution</summary>

`.github/workflows/ci.yml`:

```yaml
on: pull_request
jobs:
  test:
    strategy:
      matrix:
        dotnet: [10.0.x, 11.0.x]
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: ${{ matrix.dotnet }}
      - run: dotnet test -c Release
```

</details>
