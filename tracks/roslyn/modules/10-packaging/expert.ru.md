---
title: "10 · Упаковка и распространение: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 10-packaging
part: 3
tags: [roslyn, nuget, packaging, editorconfig, analyzers]
versions: ".NET 11 (SDK 11.0.101), Microsoft.CodeAnalysis.CSharp 5.0"
status: draft
updated: 2027-01-01
---

# 10 · Упаковка и распространение: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Одно правило для нескольких версий Roslyn

Когда нужна новая возможность компилятора, а старых пользователей бросать нельзя, в пакет кладут несколько сборок:

```text
analyzers/dotnet/roslyn4.8/cs/Shop.Rules.dll
analyzers/dotnet/roslyn5.0/cs/Shop.Rules.dll
```

SDK выбирает самую новую папку, не превышающую версию своего компилятора. Сборки получают из одного исходного кода: проекты с разной версией `Microsoft.CodeAnalysis.CSharp` и символом `#if ROSLYN_5_0_OR_GREATER`. Тесты запускают для каждой.

⚠️ SDK старше 6.0 таких папок не знает. Если в пакете есть и `analyzers/dotnet/cs`, и `roslyn…`, старый компилятор увидит все сборки сразу.

## Справочник: папки пакета

| Папка | Кто получает |
|---|---|
| `analyzers/dotnet/cs` | компилятор C# |
| `analyzers/dotnet/vb` | компилятор Visual Basic |
| `analyzers/dotnet` | оба |
| `analyzers/dotnet/roslynX.Y/cs` | компилятор не старше X.Y |
| `build/<Пакет>.props`, `.targets` | проект с прямой ссылкой |
| `buildTransitive/` | и проекты, получившие пакет через другой |
| `lib/<tfm>/` | приложение: например, атрибуты для генератора |

## Генератор и библиотека в одном пакете

Генератору часто нужны атрибуты и вспомогательные классы во время работы. Варианты:

- атрибуты создаёт сам генератор — проще всего, но в нескольких сборках с `InternalsVisibleTo` возможен конфликт;
- библиотека с атрибутами в `lib`, генератор в `analyzers`: один пакет, одна версия.

Во втором случае `DevelopmentDependency` **не** ставят: библиотека нужна приложению.

## Зависимости анализатора

Компилятор не читает зависимости пакета для анализаторов. Чужую библиотеку кладут рядом:

```xml
<PackageReference Include="Some.Parser" Version="1.2.3" PrivateAssets="all" GeneratePathProperty="true" />
<None Include="$(PkgSome_Parser)/lib/netstandard2.0/Some.Parser.dll" Pack="true" PackagePath="analyzers/dotnet/cs" Visible="false" />
```

Лучше обходиться без них: другой анализатор может принести иную версию той же библиотеки, а сам код увеличивает риск. Анализатор выполняется на машине каждого разработчика и в CI со всеми их правами.

## Доверие к пакету

- Пакет с анализатором — это программа, которая запускается при сборке. Проверяйте автора и закрепляйте версию.
- `packages.lock.json` и `--locked-mode` в CI замечают подмену.
- `packageSourceMapping` не даст взять внутренний `Shop.Analyzers` из общего каталога.
- Публикуйте из CI, а не с личной машины: о самом процессе — [трек CI/CD](../../../cicd/overview.ru.md).

## Подвохи

- **Версия сборки** должна расти вместе с версией пакета: Visual Studio различает сборки по имени и версии и может оставить старую.
- **`NU5128`** сообщает об отсутствии `lib`: для такого пакета это нормально.
- **Папки языков** (`ru/Shop.Rules.resources.dll`) упаковывают тоже, иначе перевода сообщений не будет.
- **`dotnet format`** загружает правила из пакета, но ему нужен успешный `restore`.
- **Мультитаргетинг:** правило запускается для каждой целевой платформы, и одно нарушение появляется дважды.

## Вопросы с собеседований

<details>
<summary>Почему сборка правила не должна лежать в `lib`?</summary>

Из `lib` она попадёт в приложение, а компилятор её не загрузит.

</details>

<details>
<summary>Какую версию `Microsoft.CodeAnalysis.CSharp` выбрать?</summary>

Минимальную из поддерживаемых: более старый компилятор новую сборку не загрузит.

</details>

<details>
<summary>Что такое `DevelopmentDependency`?</summary>

Пакет нужен только при разработке и не передаётся дальше по зависимостям.

</details>

<details>
<summary>Как сделать правило ошибкой, не меняя код?</summary>

`.globalconfig` в пакете или `.editorconfig` в проекте.

</details>

<details>
<summary>Кто победит: `.globalconfig` пакета или `.editorconfig`?</summary>

`.editorconfig`.

</details>

<details>
<summary>Зачем `AnalyzerReleases.Shipped.md`?</summary>

История правил для пользователей; компилятор сверяет её с кодом.

</details>

<details>
<summary>Можно ли добавить новое предупреждение в исправляющем выпуске?</summary>

Не стоит: с `TreatWarningsAsErrors` сборка остановится.

</details>

<details>
<summary>Почему исправление лежит в отдельной сборке?</summary>

Ему нужен Workspaces, которого нет в компиляторе командной строки.

</details>

<details>
<summary>Как поддержать две версии Roslyn?</summary>

Папки `analyzers/dotnet/roslynX.Y/cs`.

</details>

<details>
<summary>Чем рискует команда, подключая чужой анализатор?</summary>

Он выполняет произвольный код при сборке с правами пользователя или CI.

</details>

## Чек-лист code review

- Сборки в `analyzers/dotnet/cs`, папки `lib` нет или она нужна.
- Версия Roslyn — минимальная обещанная.
- Исправление отделено, лишних зависимостей нет.
- Настройки пакета легко перекрыть.
- Журнал правил обновлён, версия соответствует изменению.
- Пакет установлен и проверен в отдельном проекте.

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [06 · Исправления кода](../06-code-fixes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [NuGet: analyzer conventions](https://learn.microsoft.com/nuget/guides/analyzers-conventions)
- [Roslyn NuGet packages and Visual Studio versions](https://learn.microsoft.com/visualstudio/extensibility/roslyn-version-support)
- [Package source mapping](https://learn.microsoft.com/nuget/consume-packages/package-source-mapping)
