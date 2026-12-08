---
title: "CI для .NET-приложения: продвинутая теория"
lang: ru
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

# CI для .NET-приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Общие настройки и lock-файл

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

`RestorePackagesWithLockFile` создаёт `packages.lock.json`, который коммитится. В CI `--locked-mode` запрещает менять его:

```console
$ dotnet restore --locked-mode
tests/Pricing.Tests/Pricing.Tests.csproj : error NU1004: The package reference xunit.v3 version has changed from [4.0.3, ) to [4.0.1, ).The packages lock file is inconsi…
```

## Формат

```console
$ dotnet format --verify-no-changes
Warnings were encountered while loading the workspace. Set the verbosity option to the 'diagnostic' level to log warnings.
$ echo $?
0
```

Сдвинутая строка:

```console
$ dotnet format --verify-no-changes --no-restore
src/Pricing/Discount.cs(12,9): error WHITESPACE: Fix whitespace formatting. Delete 2 characters. [src/Pricing/Pricing.csproj]
$ echo $?
2
```

## Предупреждения только строгие в CI

GitHub Actions задаёт переменную `CI=true`, и условие в `Directory.Build.props` делает предупреждения ошибками только там. Локально неиспользуемая переменная — предупреждение:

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

`--no-incremental` здесь заставляет перекомпилировать: после успешной локальной сборки компилятор был бы пропущен и предупреждение не появилось бы.

## Отчёт и покрытие

Пакеты `TrxReport` и `CodeCoverage` добавляют ключи тестового запуска:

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

Покрыты не все ветви: исключение не тестируется. Порог проверяет скрипт:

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

Он берёт первое значение `line-rate` в файле — общее по отчёту.

## Полный workflow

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

- `permissions: contents: read` — тестам не нужна запись.
- `concurrency` отменяет устаревшие прогоны pull request, но не `main`.
- `cache: true` кэширует пакеты NuGet по lock-файлам.
- `if: ${{ !cancelled() }}` сохраняет отчёты и после провала тестов.
- `timeout-minutes` ограничивает зависший job.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md)
- [07 · Переиспользование](../../modules/07-reusable-workflows-and-actions/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [Юнит-тестирование в C#](../../../csharp/modules/16-testing-unit/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)

## Источники

- [Building and testing .NET](https://docs.github.com/en/actions/tutorials/build-and-test-code/net)
- [actions/setup-dotnet](https://github.com/actions/setup-dotnet/blob/v6/README.md)
- [dotnet test with Microsoft.Testing.Platform](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test)
- [NuGet lock files](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)
- [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
