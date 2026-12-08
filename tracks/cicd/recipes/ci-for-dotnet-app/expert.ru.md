---
title: "CI для .NET-приложения: экспертная теория"
lang: ru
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

# CI для .NET-приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Матрица и обязательная проверка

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

Job `required` с `always()` даёт защите ветки одно стабильное имя: состав матрицы можно менять, не трогая настройки репозитория. Без `always()` пропущенный job считался бы выполненным требованием. `merge_group` нужен, если включена очередь слияния.

## Ноль тестов и устаревшая сборка

```console
$ dotnet test -c Release --no-build --filter-method *Nothing
tests/Pricing.Tests/bin/Release/net11.0/Pricing.Tests.dll (net11.0|x64) Zero tests ran [+0/x0/?0] (220ms)
Test run summary: Zero tests ran
  total: 0
$ echo $?
8
```

Фильтр, под который ничего не подошло, даёт код 8, а не успех. Вторая ловушка: `--no-build` запускает то, что собрано раньше. Исходник теста уже исправлен, но сборки не было:

```console
$ dotnet test -c Release --no-build
  total: 2
  failed: 1
  succeeded: 1
```

## Уязвимые зависимости

```console
$ dotnet package list --vulnerable --include-transitive
The following sources were used:
   https://api.nuget.org/v3/index.json
The given project `Pricing` has no vulnerable packages given the current sources.
The given project `Pricing.Tests` has no vulnerable packages given the current sources.
```

Кроме того, `restore` сам проверяет пакеты (NuGet Audit) и выдаёт предупреждения `NU1901`–`NU1904`; при предупреждениях как ошибках они останавливают сборку. Это может неожиданно сломать неизменённый код в день публикации уязвимости: решите заранее, блокировать ли такие коды (`WarningsNotAsErrors`).

## Публикация пакета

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

Trusted Publishing обменивает OIDC-токен на короткоживущий ключ, поэтому долгоживущий `NUGET_API_KEY` не хранится. Политику доверия настраивают на nuget.org, а `environment` позволяет требовать подтверждение.

## Альтернативы и компромиссы

| Решение | Плюс | Минус |
|---|---|---|
| Матрица по ОС | ловит различия путей и переводов строк | дороже по минутам |
| Кэш NuGet | быстрее restore | на малых проектах выигрыша может не быть |
| Центральное управление версиями | одна версия пакета на решение | ещё один файл |
| Сборка в Docker | совпадает с образом поставки | сложнее отчёты и кэш |
| Разделение на job | параллельность | каждый job заново получает код и пакеты |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем `--no-restore` и `--no-build`?</summary>

Не повторять уже сделанное.

→ [основы](basics.ru.md#сначала-локально)

</details>

<details><summary>2. Что означает код 2 у `dotnet test`?</summary>

Есть проваленные тесты.

→ [основы](basics.ru.md#провал-теста)

</details>

<details><summary>3. Что делает `--locked-mode`?</summary>

Падает, если lock-файл не соответствует проектам.

→ [продвинутая](advanced.ru.md#общие-настройки-и-lock-файл)

</details>

<details><summary>4. Почему локально предупреждение, а в CI ошибка?</summary>

Условие по `CI=true`.

→ [продвинутая](advanced.ru.md#предупреждения-только-строгие-в-ci)

</details>

<details><summary>5. Зачем `!cancelled()`?</summary>

Сохранить отчёты после провала.

→ [продвинутая](advanced.ru.md#полный-workflow)

</details>

<details><summary>6. Зачем job `required`?</summary>

Одно стабильное имя проверки.

→ [эксперт](expert.ru.md#матрица-и-обязательная-проверка)

</details>

<details><summary>7. Чем опасен `--no-build`?</summary>

Тестирует старые сборки.

→ [эксперт](expert.ru.md#ноль-тестов-и-устаревшая-сборка)

</details>

<details><summary>8. Что даёт Trusted Publishing?</summary>

Нет долгоживущего ключа.

→ [эксперт](expert.ru.md#публикация-пакета)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
