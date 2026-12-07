---
title: "Упражнения: CI для .NET-приложения"
lang: ru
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

# Упражнения: CI для .NET-приложения

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Версия пакета из тега

**Задача:** соберите пакет версии 2.0.1.

**Ожидаемый результат:** имя файла с версией.

<details><summary>Подсказка</summary>

`-p:Version=`.

</details>

<details><summary>Решение</summary>

```console
$ dotnet pack src/Pricing -c Release -o out -p:Version=2.0.1
  Restored src/Pricing/Pricing.csproj (in 65 ms).
  Successfully created package 'out/Pricing.2.0.1.nupkg'.
```

</details>

## 2. Нулевые тесты

**Задача:** запустите тесты с фильтром, не подходящим ни под один метод, и объясните код.

**Ожидаемый результат:** total: 0 и код 8.

<details><summary>Подсказка</summary>

`--filter-method`.

</details>

<details><summary>Решение</summary>

```console
$ dotnet test -c Release --no-build --filter-method *Missing
  total: 0
  failed: 0
  succeeded: 0
$ echo $?
8
```

</details>

## 3. Workflow для двух версий SDK

**Задача:** напишите матрицу по `10.0.x` и `11.0.x` (для этого проекту нужен `net10.0`).

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`matrix.dotnet`.

</details>

<details><summary>Решение</summary>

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
