---
title: "Развёртывание и интероп: базовая теория"
lang: ru
track: wpf
kind: module
doc: basics
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Развёртывание и интероп: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Первое приложение](../01-first-app/basics.ru.md), [19 · Архитектура приложения](../19-application-architecture/basics.ru.md) · **Время:** ~40 мин

## О чём этот модуль

**OrderDesk** работает на машине разработчика. На компьютерах операторов может не быть .NET, а копировать сотню файлов никто не хочет. Нужно выбрать, в каком виде отдавать приложение.

## Подготовка

Проект `OrderDesk` из [первого модуля](../01-first-app/basics.ru.md#подготовка). WPF работает только в Windows, поэтому идентификатор среды — `win-x64`, `win-x86` или `win-arm64`.

## Публикация

`dotnet publish` складывает в папку всё, что нужно для запуска. Два независимых выбора: брать ли с собой среду выполнения и сколько будет файлов.

```mermaid
flowchart TD
    A{"Is .NET Desktop Runtime<br>installed on the target?"} -->|yes| F["framework-dependent<br>small"]
    A -->|no or unknown| S["self-contained<br>large"]
    S --> O["optionally single file"]
```

```powershell
dotnet publish -c Release --self-contained false -o out
dotnet publish -c Release -r win-x64 --self-contained -o out
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o out
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o out
```

Для пустого приложения с одним окном получилось:

| Вариант | Файлов | Размер папки |
|---|---|---|
| framework-dependent | 5 | 0.18 MB |
| self-contained | 400 | 147 MB |
| self-contained, single file | 7 | 140 MB |
| …+ native libraries inside | 2 (`exe` + `pdb`) | 140 MB |

- Зависимая от среды версия крошечная, но требует установленного .NET Desktop Runtime нужной версии.
- «Один файл» без `IncludeNativeLibrariesForSelfExtract` оставляет рядом пять нативных библиотек WPF.
- С этим свойством они внутри `exe` и распаковываются при запуске.

Уменьшить размер обрезкой (trimming) нельзя: SDK отказывается собирать.

```text
error NETSDK1168: WPF is not supported or recommended with trimming enabled.
```

## Когда использовать

| Ситуация | Вариант |
|---|---|
| управляемые машины, .NET ставит администратор | framework-dependent |
| неизвестные машины | self-contained |
| переносимая утилита | один файл |
| нужны установка и обновления | MSIX или ClickOnce (экспертный уровень) |

Self-contained не получает обновлений безопасности .NET сам: его надо переиздавать.

## Попробуйте сами

<details><summary>Что увидит пользователь без .NET при framework-dependent публикации?</summary>

Окно с предложением установить .NET Desktop Runtime; приложение не запустится.

</details>

<details><summary>Почему <code>Assembly.Location</code> в однофайловом приложении пуст?</summary>

Сборки загружаются из памяти, файла на диске нет. Папку приложения берут из `AppContext.BaseDirectory`.

</details>

## Ошибки новичка

- ❌ Копировать `bin\Debug` → ✅ `dotnet publish -c Release`.
- ❌ Включать trimming → ✅ не поддерживается.
- ❌ Писать настройки рядом с `exe` в Program Files → ✅ в `%LocalAppData%`.

## Итоги

- Два выбора: среда выполнения и число файлов.
- Self-contained крупнее, но не требует установки .NET.
- Trimming для WPF не поддерживается.

**Дальше:** трек пройден; повторите слабые места по квизам и вернитесь к [обзору трека](../../overview.ru.md).

## Связанные материалы

- [Windows Forms: миграция и интероп](../../../winforms/modules/18-migration-and-interop/basics.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [.NET application publishing](https://learn.microsoft.com/en-us/dotnet/core/deploying/)
- [Single-file deployment](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview)
- [Trimming incompatibilities](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/incompatibilities)
