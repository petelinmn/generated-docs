---
title: "02 · Загрузка сборок: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Загрузка сборок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [среда выполнения и IL](../01-runtime-and-il/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Сервис заказов работал на компьютере разработчика, а на сервере упал при запуске: `Could not load file or assembly…`. Чтобы понять такую ошибку, нужно знать, где программа ищет библиотеки. После модуля читатель умеет:

- объяснить назначение файлов рядом с программой;
- сказать, когда загрузится сборка;
- разобрать ошибку загрузки по шагам.

## Модель: мастерская с описью

Мастер не выкладывает все инструменты на стол с утра. Он берёт нужный, когда дошёл до операции. На стене висит опись: какой инструмент в каком ящике. Если инструмента нет в описи или ящик пуст, работа встаёт — и не утром, а в середине дня.

```mermaid
flowchart TD
  A["нужен тип из Humanizer"] --> B{"сборка уже загружена?"}
  B -->|да| Z["использовать"]
  B -->|нет| C{"есть в списке<br/>deps.json + .NET?"}
  C -->|да| D["загрузить файл"] --> Z
  C -->|нет| E["событие Resolving"]
  E -->|никто не помог| F["FileNotFoundException"]
```

## Что лежит рядом с программой

```bash
dotnet new console -o shop > log.txt
cd shop && dotnet add package Humanizer.Core --version 2.14.1 > ../log.txt && dotnet build -o out > ../log.txt
ls out
cat out/shop.runtimeconfig.json
```

```text
Humanizer.dll
shop.deps.json
shop.dll
shop.exe
shop.pdb
shop.runtimeconfig.dev.json
shop.runtimeconfig.json
{
  "runtimeOptions": {
    "tfm": "net11.0",
    "framework": {
      "name": "Microsoft.NETCore.App",
      "version": "11.0.0"
    },
    "configProperties": {
      "System.Runtime.Serialization.EnableUnsafeBinaryFormatterSerialization": false
    }
  }
}
```

- **`Humanizer.dll`** — библиотека из NuGet, скопирована сборкой.
- **`shop.deps.json`** — опись: какие пакеты, версии и файлы входят в программу.
- **`shop.runtimeconfig.json`** — нужен .NET 11.0.0. Подойдёт и 11.0.7: исправления берутся автоматически. .NET 12 по умолчанию не подойдёт.
- `runtimeconfig.dev.json` нужен только на машине разработчика.

Библиотек самого .NET здесь нет: они лежат в общей папке и называются **общей средой** (shared framework). При публикации с `--self-contained` они окажутся рядом с программой.

## Когда это происходит

Вернёмся к [примеру из обзора](overview.ru.md).

```text
before the call
  loaded System.Xml.XDocument
  ...
inside
```

Строка `loaded` идёт раньше `inside`: при входе в метод среда компилирует его целиком и по дороге загружает сборки. Отсюда два следствия:

- отсутствие библиотеки обнаружится не при запуске, а при первом вызове метода, который её использует;
- `try/catch` внутри этого же метода ошибку не поймает: метод ещё не начал работать.

## Как разбирать ошибку загрузки

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection;
using System.Runtime.Loader;

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    Console.WriteLine($"asked for {name.Name} {name.Version}");
    return null;
};
try { Assembly.Load("Shop.Reports, Version=2.0.0.0"); }
catch (FileNotFoundException error) { Console.WriteLine($"{error.GetType().Name}: {error.FileName}"); }
```

```text
asked for Shop.Reports 2.0.0.0
FileNotFoundException: Shop.Reports, Version=2.0.0.0, Culture=neutral, PublicKeyToken=null
```

Событие `Resolving` — последний шанс подсказать, где файл. Если подсказки нет, приходит исключение с полным именем: имя, версия, культура, ключ.

| Ошибка | Значит | Что проверить |
|---|---|---|
| `FileNotFoundException` | файла нет в списке или на диске | есть ли пакет в проекте программы; опубликовано ли всё |
| `FileLoadException` | файл есть, но версия не та | какие пакеты требуют разные версии |
| `BadImageFormatException` | это не сборка .NET или не та разрядность | родная `.dll`, x86 вместо x64 |
| `TypeLoadException`, `MissingMethodException` | загрузилась другая версия | версия в `deps.json` |
| «You must install or update .NET» | нет нужной среды | `dotnet --list-runtimes` |

## Когда использовать

**Знания из модуля нужны:** при ошибках после публикации, при плагинах, при конфликте версий.

**Не нужно:** вызывать `Assembly.LoadFrom` в обычном приложении.

| Способ подключить код | Когда подходит | Недостаток |
|---|---|---|
| ссылка на пакет | почти всегда | известна при сборке |
| `AssemblyLoadContext` | плагины в том же процессе | нет защиты, сложная выгрузка |
| отдельный процесс | чужой код, разные версии .NET | обмен по сети или каналу |
| [генератор кода](../../../roslyn/modules/07-source-generators/overview.ru.md) | расширение во время сборки | нельзя добавить после |

## Попробуйте сами

<details>
<summary>Удалите `Humanizer.dll` из папки `out` и запустите `dotnet shop.dll`. Что будет?</summary>


Напечатает `Hello, World!`: библиотека не понадобилась. Добавьте в `Program.cs` вызов `"case".Pluralize()` из Humanizer — и появится `FileNotFoundException` с полным именем сборки.


</details>

<details>
<summary>Удалите `shop.deps.json`. Запустится ли программа?</summary>


Да: без описи хост берёт все `.dll` из папки программы.


</details>

<details>
<summary>Поменяйте версию в `runtimeconfig.json` на `12.0.0`. Что скажет запуск?</summary>


Что нужной среды нет, и перечислит установленные.


</details>

## Ошибки новичка

- ❌ Копировать один `app.dll` на сервер → ✅ `dotnet publish` и вся папка.
- ❌ Ловить ошибку загрузки в том же методе → ✅ в вызывающем, а метод не встраивать.
- ❌ Добавить пакет в библиотеку и забыть о программе → ✅ программа ссылается на проект библиотеки, тогда пакеты приходят сами.
- ❌ `Assembly.LoadFrom` с путём от текущей папки → ✅ путь от `AppContext.BaseDirectory`.

## Итоги

- Опись (`deps.json`) и версия среды (`runtimeconfig.json`) лежат рядом с программой.
- Сборка загружается при компиляции метода, которому она нужна.
- Имя в исключении говорит, чего не хватило, а тип исключения — почему.

**Дальше:** сборка загружена, типы известны. Как выглядит объект этого типа в памяти — [модуль 03](../03-type-system-and-layout/overview.ru.md).

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Default probing](https://learn.microsoft.com/dotnet/core/dependency-loading/default-probing)
- [Managed assembly loading algorithm](https://learn.microsoft.com/dotnet/core/dependency-loading/loading-managed)
- [Select which .NET version to use](https://learn.microsoft.com/dotnet/core/versions/selection)
