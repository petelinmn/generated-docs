---
title: "Упражнения: сборка и CI"
lang: ru
track: unity
kind: module
doc: exercises
slug: 17-build-and-ci
part: 3
tags: [unity, build, ci-cd, il2cpp, batchmode]
status: draft
updated: 2026-12-16
---

# Упражнения: сборка и CI

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Аргумент

Прочитайте `-version` в скрипте.

<details><summary>Подсказка</summary>

`GetCommandLineArgs`.

</details>

<details><summary>Решение</summary>

```csharp
var args = System.Environment.GetCommandLineArgs();
var i = System.Array.IndexOf(args, "-version");
if (i >= 0) PlayerSettings.bundleVersion = args[i + 1];
```

</details>

## 2. Сохранить тип

Защитите тип от вырезания.

<details><summary>Подсказка</summary>

`[Preserve]`.

</details>

<details><summary>Решение</summary>

```csharp
[UnityEngine.Scripting.Preserve]
public class SaveData { }
```

</details>

## 3. Конвейер

Какие этапы у CI игры?

<details><summary>Подсказка</summary>

Порядок.

</details>

<details><summary>Решение</summary>

Проверки, EditMode-тесты, PlayMode-тесты, сборка платформ, публикация артефактов.

</details>
