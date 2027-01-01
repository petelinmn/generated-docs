---
title: "Квиз: 12 · Инструменты над решением"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 12-tooling
part: 3
tags: [roslyn, msbuild, workspaces, refactoring, tooling]
versions: ".NET 11, Microsoft.CodeAnalysis.Workspaces.MSBuild 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 12 · Инструменты над решением

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что открывает `MSBuildWorkspace`?

- A) только отдельные `.cs`
- B) настоящие решения и проекты
- C) пакеты NuGet
- D) собранные `.dll`

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда изменения попадают на диск?

- A) сразу после `RenameSymbolAsync`
- B) при закрытии программы
- C) после `TryApplyChanges`
- D) после `GetChanges`

<details>
<summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что сделать перед запуском инструмента?

- A) удалить `obj`
- B) `dotnet restore`
- C) закрыть редактор
- D) `dotnet publish`

<details>
<summary>Ответ</summary>

**B.** Без него не найдутся пакеты. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 У метода ноль ссылок. Можно ли удалять?

<details>
<summary>Ответ</summary>

Не сразу: его могут вызывать отражение, разметка, тесты или другое решение. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Одно переименование в небольшом проекте. Что проще?

- A) свой инструмент
- B) редактор
- C) анализатор
- D) генератор

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 После правки десяти файлов сохранился только последний. Почему?

<details>
<summary>Ответ</summary>

Каждый документ брали из первоначального `Solution`. Нужен текущий снимок. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Проект открыт без исключений. Достаточно ли этого?

- A) да
- B) нет: проверить `Workspace.Diagnostics` и ошибки компиляции
- C) да, если есть файлы
- D) нет: нужен перезапуск

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Каким коммитом оформить механическую правку?

- A) вместе с новой функцией
- B) отдельным, с указанием инструмента
- C) по одному на файл
- D) без коммита

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какой метод найдёт реализации интерфейса?

- A) `FindReferencesAsync`
- B) `FindImplementationsAsync`
- C) `FindCallersAsync`
- D) `GetMembers`

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему опасно открывать чужое решение инструментом?

<details>
<summary>Ответ</summary>

Пробная сборка выполняет цели MSBuild из проекта, то есть чужой код. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Проект собран для двух платформ. Сколько документов у файла?

- A) один
- B) два
- C) ни одного
- D) зависит от размера

<details>
<summary>Ответ</summary>

**B.** И правка нужна в обоих. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Правка не затронула код под `#if NETSTANDARD2_0`. Почему?

<details>
<summary>Ответ</summary>

В загруженном проекте эта ветка неактивна и хранится как trivia, узлов в ней нет. Нужен проект для второй платформы. → [Экспертная теория](expert.ru.md)

</details>
