---
title: "CI for a .NET application: advanced"
lang: en
track: cicd
kind: recipe
doc: advanced
slug: ci-for-dotnet-app
part: 2
tags: [cicd, github-actions, dotnet, testing, code-coverage, nuget]
versions: ".NET SDK 11.0.100, xunit.v3 4.0.3, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI for a .NET application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Production ready: reproducibility, strictness and reports.

## Shared settings and the lock file

`Directory.Build.props`:

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
    <TreatWarningsAsErrors Condition="'$(CI)' == 'true'">true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

`RestorePackagesWithLockFile` creates `packages.lock.json`, which is committed. In CI `--locked-mode` forbids changing it:

```console
$ dotnet restore --locked-mode
tests/Pricing.Tests/Pricing.Tests.csproj : error NU1004: The package reference xunit.v3 version has changed from [4.0.3, ) to [4.0.1, ).The packages lock file is inconsi…
```

## Formatting

```console
$ dotnet format --verify-no-changes
Warnings were encountered while loading the workspace. Set the verbosity option to the 'diagnostic' level to log warnings.
$ echo $?
0
```

A shifted line:

```console
$ dotnet format --verify-no-changes --no-restore
src/Pricing/Discount.cs(12,9): error WHITESPACE: Fix whitespace formatting. Delete 2 characters. [src/Pricing/Pricing.csproj]
$ echo $?
2
```

## Warnings strict in CI only

GitHub Actions sets `CI=true`, and the condition in `Directory.Build.props` turns warnings into errors only there. Locally an unused variable is a warning:

```console
$ dotnet build -c Release --no-restore
src/Pricing/Discount.cs(12,13): warning CS0219: The variable 'unused' is assigned but its value is never used [src/Pricing/Pricing.csproj]
src/Pricing/Discount.cs(12,13): warning CS0219: The variable 'unused' is assigned but its value is never used [src/Pricing/Pricing.csproj]
    1 Warning(s)
    0 Error(s)
```

```console
$ CI=true dotnet build -c Release --no-restore --no-incremental
src/Pricing/Discount.cs(12,13): error CS0219: The variable 'unused' is assigned but its value is never used [src/Pricing/Pricing.csproj]
src/Pricing/Discount.cs(12,13): error CS0219: The variable 'unused' is assigned but its value is never used [src/Pricing/Pricing.csproj]
    0 Warning(s)
    1 Error(s)
```

`--no-incremental` here forces recompilation: after a successful local build the compiler would be skipped and the warning would not reappear.

## Report and coverage

The `TrxReport` and `CodeCoverage` packages add options to the test run:

```console
$ dotnet test -c Release --no-build --report-trx --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml --results-directory TestResults
  In process file artifacts produced:
    - TestResults/coverage.cobertura.xml
    - TestResults/Pricing.Tests_net11.0_x64.trx
Test run summary: Passed!
  total: 2
  failed: 0
  succeeded: 2
  skipped: 0
```

```console
$ grep -o 'line-rate="[^"]*" branch-rate="[^"]*"' TestResults/coverage.cobertura.xml | head -1
line-rate="0.6666666666666666" branch-rate="0.5"
```

Not every branch is covered: the exception is untested. A script enforces the threshold:

`coverage.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
file=$1
min=$2
rate=$(grep -o -m1 'line-rate="[^"]*"' "$file" | cut -d'"' -f2)
percent=$(awk -v r="$rate" 'BEGIN { printf "%.0f", r * 100 }')
echo "Line coverage: ${percent}% (minimum ${min}%)" | tee -a "$GITHUB_STEP_SUMMARY"
test "$percent" -ge "$min"
```

```console
$ bash coverage.sh TestResults/coverage.cobertura.xml 60
Line coverage: 67% (minimum 60%)
$ echo $?
0
$ bash coverage.sh TestResults/coverage.cobertura.xml 80
Line coverage: 67% (minimum 80%)
$ echo $?
1
```

It takes the first `line-rate` value in the file — the total for the report.

## The full workflow

`.github/workflows/ci.yml`:

```yaml
name: ci
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
concurrency:
  group: ci-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
env:
  DOTNET_NOLOGO: true
jobs:
  build:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 11.0.x
          cache: true
          cache-dependency-path: '**/packages.lock.json'
      - run: dotnet restore --locked-mode
      - run: dotnet format --verify-no-changes --no-restore
      - run: dotnet build -c Release --no-restore
      - run: >
          dotnet test -c Release --no-build
          --report-trx
          --coverage --coverage-output-format cobertura
          --coverage-output coverage.cobertura.xml
          --results-directory TestResults
      - run: bash coverage.sh TestResults/coverage.cobertura.xml 60
      - uses: actions/upload-artifact@v7
        if: ${{ !cancelled() }}
        with:
          name: test-results
          path: TestResults/
          retention-days: 7
```

- `permissions: contents: read` — tests need no write access.
- `concurrency` cancels outdated pull request runs but not those of `main`.
- `cache: true` caches NuGet packages keyed by the lock files.
- `if: ${{ !cancelled() }}` keeps the reports even after failed tests.
- `timeout-minutes` bounds a hung job.

## Related materials

- [Expert theory](expert.en.md)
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
