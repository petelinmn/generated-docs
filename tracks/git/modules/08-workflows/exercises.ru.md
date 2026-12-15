---
title: "Упражнения: Процессы работы"
lang: ru
track: git
kind: module
doc: exercises
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Процессы работы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Слить без шума

**Задача:** слейте ветку `t3` в `main` так, чтобы остался коммит слияния, и посмотрите граф.

**Ожидаемый результат:** в `git log --graph` видно ответвление.

<details><summary>Подсказка</summary>

Ключ против перемотки.

</details>

<details><summary>Решение</summary>

```console
$ git merge --no-ff t3 -m "Merge t3"  # a merge commit even when a fast-forward is possible
Merge made by the 'ort' strategy.
$ git log --oneline --graph -4
*   8d5de8f Merge t3
|\
| * 10a9452 T3
|/
* 95b72e6 Add topic (squashed)
```

</details>

## 2. 🟡 Исправление в релиз

**Задача:** в `main` два коммита, один из них — исправление. Перенесите только исправление в `release/1.0` с пометкой источника.

**Ожидаемый результат:** в сообщении «(cherry picked from commit …)», второй коммит не перенесён.

<details><summary>Подсказка</summary>

`cherry-pick` с ключом `-x`.

</details>

<details><summary>Решение</summary>

```console
$ git log --oneline --graph --all     # main has two new commits, release/1.0 is at the tag
* eb3c1f3 Fix crash
* 691e5b2 Add feature
* 21f9083 Initial
$ git switch release/1.0
$ git cherry-pick -x eb3c1f3          # copy only the fix
[release/1.0 2e29f05] Fix crash
 1 file changed, 1 insertion(+)
$ git log --oneline --graph --all
* eb3c1f3 Fix crash
* 691e5b2 Add feature
| * 2e29f05 Fix crash
|/
* 21f9083 Initial
$ git log -1 --format=%B
Fix crash

(cherry picked from commit eb3c1f325032e66bc5ed70770765e5097591455f)
```

</details>

## 3. 🟡 Что уже перенесено

**Задача:** проверьте, какие коммиты `main` ещё не попали в `release/1.0`.

**Ожидаемый результат:** `+` у `Add feature`, `-` у `Fix crash`.

<details><summary>Подсказка</summary>

Команда сравнивает патчи.

</details>

<details><summary>Решение</summary>

```console
$ git cherry -v release/1.0 main      # "-" = an equivalent patch is already there
+ 691e5b25226f3146b0b922b82902237e1758725b Add feature
- eb3c1f325032e66bc5ed70770765e5097591455f Fix crash
```

</details>

## 4. 🟡 Почему ветку нельзя удалить

**Задача:** после `merge --squash` удалите ветку `topic` и объясните ошибку.

**Ожидаемый результат:** понимание, почему нужен `-D`.

<details><summary>Подсказка</summary>

Что считает «слитым» Git?

</details>

<details><summary>Решение</summary>

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

Git считает ветку слитой, только если её коммиты достижимы из текущей ветки; squash создаёт новый коммит, не связанный с `topic`.

</details>

## 5. 🔴 Версия сборки

**Задача:** получите строку версии для коммита, который находится через один после аннотированного тега `v1.1`.

**Ожидаемый результат:** `v1.1-1-g…`.

<details><summary>Подсказка</summary>

Нужен аннотированный тег и команда, описывающая коммит.

</details>

<details><summary>Решение</summary>

```console
$ git tag -a v1.1 -m "Release 1.1"
$ git describe
v1.1
$ git commit -m "After"
$ git describe                        # tag, commits since, g + short hash
v1.1-1-g448c7f3
$ git tag --contains HEAD~1
v1.1
$ git tag -l "v1.*" --sort=-version:refname
v1.1
v1.0
```

</details>
