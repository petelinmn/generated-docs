---
title: "Упражнения: редактор и проект"
lang: ru
track: unity
kind: module
doc: exercises
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
status: draft
updated: 2026-12-16
---

# Упражнения: редактор и проект

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. `.gitignore`

Напишите игнорирование для проекта.

<details><summary>Подсказка</summary>

Кэш и личное.

</details>

<details><summary>Решение</summary>

```gitignore
/Library/
/Temp/
/Logs/
/UserSettings/
/Builds/
```

</details>

## 2. LFS

Добавьте PNG и FBX в LFS.

<details><summary>Подсказка</summary>

`git lfs track`.

</details>

<details><summary>Решение</summary>

```bash
git lfs track "*.png" "*.fbx"
git add .gitattributes
```

</details>

## 3. Сломанная ссылка

Как починить `Missing` после переноса?

<details><summary>Подсказка</summary>

Вернуть `.meta`.

</details>

<details><summary>Решение</summary>

Восстановить исходный `.meta` из Git и переместить файл вместе с ним.

</details>
