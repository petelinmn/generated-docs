---
title: "CI for a .NET application: expert"
lang: en
track: cicd
kind: recipe
doc: expert
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI for a .NET application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Scale, edge cases and publishing.

## Matrix and the required check

`.github/workflows/ci.yml`:

```yaml
name: ci
on:
  pull_request:
  merge_group:
jobs:
  test:
    strategy:
      fail-fast: false
      matrix:
        os: [ubuntu-latest, windows-latest]
    runs-on: ${{ matrix.os }}
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          global-json-file: global.json
          dotnet-version: 11.0.x
      - run: dotnet test -c Release
  required:
    needs: test
    if: ${{ always() }}
    runs-on: ubuntu-latest
    steps:
      - run: test "$RESULT" = success
        env:
          RESULT: ${{ needs.test.result }}
```

The `required` job with `always()` gives branch protection one stable name: the matrix can change without touching repository settings. Without `always()` a skipped job would satisfy the requirement. `merge_group` is needed when a merge queue is enabled.

## Zero tests and a stale build

```console
$ dotnet test -c Release --no-build --filter-method *Nothing
tests/Pricing.Tests/bin/Release/net11.0/Pricing.Tests.dll (net11.0|x64) Zero tests ran [+0/x0/?0] (220ms)
Test run summary: Zero tests ran
  total: 0
$ echo $?
8
```

A filter that matches nothing yields code 8, not success. A second trap: `--no-build` runs whatever was built earlier. The test source is already fixed, but nothing was rebuilt:

```console
$ dotnet test -c Release --no-build
  total: 2
  failed: 1
  succeeded: 1
```

## Vulnerable dependencies

```console
$ dotnet package list --vulnerable --include-transitive
The following sources were used:
   https://api.nuget.org/v3/index.json
The given project `Pricing` has no vulnerable packages given the current sources.
The given project `Pricing.Tests` has no vulnerable packages given the current sources.
```

`restore` also audits packages by itself (NuGet Audit) and reports `NU1901`–`NU1904` warnings; with warnings as errors they stop the build. That can suddenly break unchanged code on the day a vulnerability is published: decide up front whether those codes should block (`WarningsNotAsErrors`).

## Publishing a package

```console
$ dotnet pack src/Pricing -c Release -o out -p:Version=1.2.0
  Successfully created package 'out/Pricing.1.2.0.nupkg'.
```

`.github/workflows/ci.yml`:

```yaml
name: publish
on:
  push:
    tags: ['v*']
permissions:
  contents: read
jobs:
  nuget:
    runs-on: ubuntu-latest
    environment: nuget
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 11.0.x
      - run: dotnet pack src/Pricing -c Release -o out -p:Version="${GITHUB_REF_NAME#v}"
      - uses: NuGet/login@v1
        id: login
        with:
          user: ${{ secrets.NUGET_USER }}
      - run: >
          dotnet nuget push out/*.nupkg
          --source https://api.nuget.org/v3/index.json
          --api-key "$KEY" --skip-duplicate
        env:
          KEY: ${{ steps.login.outputs.NUGET_API_KEY }}
```

Trusted Publishing exchanges an OIDC token for a short-lived key, so no long-lived `NUGET_API_KEY` is stored. The trust policy is configured on nuget.org, and `environment` can require approval.

## Alternatives and trade-offs

| Choice | Gain | Cost |
|---|---|---|
| OS matrix | catches path and line-ending differences | more billed minutes |
| NuGet cache | faster restore | may gain nothing on small projects |
| Central package management | one version per package per solution | one more file |
| Building in Docker | matches the delivered image | harder reports and caching |
| Splitting into jobs | parallelism | each job fetches code and packages again |

> ⚠️ Check: the workflows were not run on GitHub; Trusted Publishing, `NuGet/login`, merge queue behaviour and the `setup-dotnet` cache follow the documentation.

## Interview questions

<details><summary>1. Why `--no-restore` and `--no-build`?</summary>

To avoid repeating work.

→ [basics](basics.en.md#locally-first)

</details>

<details><summary>2. What does exit code 2 of `dotnet test` mean?</summary>

Tests failed.

→ [basics](basics.en.md#a-failing-test)

</details>

<details><summary>3. What does `--locked-mode` do?</summary>

Fails when the lock file does not match the projects.

→ [advanced](advanced.en.md#shared-settings-and-the-lock-file)

</details>

<details><summary>4. Why a warning locally and an error in CI?</summary>

The `CI=true` condition.

→ [advanced](advanced.en.md#warnings-strict-in-ci-only)

</details>

<details><summary>5. Why `!cancelled()`?</summary>

To keep reports after a failure.

→ [advanced](advanced.en.md#the-full-workflow)

</details>

<details><summary>6. Why a `required` job?</summary>

One stable check name.

→ [expert](expert.en.md#matrix-and-the-required-check)

</details>

<details><summary>7. What is risky about `--no-build`?</summary>

It tests old binaries.

→ [expert](expert.en.md#zero-tests-and-a-stale-build)

</details>

<details><summary>8. What does Trusted Publishing give?</summary>

No long-lived key.

→ [expert](expert.en.md#publishing-a-package)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [07 · Reusable workflows](../../modules/07-reusable-workflows-and-actions/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Unit testing in C#](../../../csharp/modules/16-testing-unit/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)

## Sources

- [Building and testing .NET](https://docs.github.com/en/actions/tutorials/build-and-test-code/net)
- [actions/setup-dotnet](https://github.com/actions/setup-dotnet/blob/v6/README.md)
- [dotnet test with Microsoft.Testing.Platform](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)
- [NuGet lock files](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)
- [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
