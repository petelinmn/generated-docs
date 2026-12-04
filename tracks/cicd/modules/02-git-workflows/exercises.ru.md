---
title: "Упражнения: Git для CI/CD"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Упражнения: Git для CI/CD

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Ветка и слияние

**Задача:** создайте репозиторий, ветку `feature/login` с коммитом, коммит в `main` и слейте ветку с коммитом слияния.

**Ожидаемый результат:** в `git log --oneline --graph` видно развилку и `Merge feature/login`.

<details><summary>Подсказка</summary>

`git merge --no-ff`.

</details>

<details><summary>Решение</summary>

```bash
git init -q -b main app && cd app
echo v1 > app.txt && git add . && git commit -qm "feat: initial app"
git switch -c feature/login
echo login > login.txt && git add . && git commit -qm "feat: add login"
git switch main
echo hotfix > hotfix.txt && git add . && git commit -qm "fix: urgent hotfix"
git merge --no-ff -m "Merge feature/login" feature/login
git log --oneline --graph
```

</details>

## 2. 🟡 Squash

**Задача:** слейте ветку с двумя «wip»-коммитами squash-ом и объясните, почему `git branch -d` её не удаляет.

**Ожидаемый результат:** в `main` один коммит `feat: search (#12)`; `-d` отказывает, `-D` удаляет.

<details><summary>Подсказка</summary>

`git merge --squash` не создаёт коммит сам.

</details>

<details><summary>Решение</summary>

```bash
git switch -c feature/search
echo s1 > search.txt && git add . && git commit -qm "wip 1"
echo s2 > search.txt && git commit -qam "wip 2"
git switch main
git merge --squash feature/search && git commit -qm "feat: search (#12)"
git branch --merged main      # feature/search is not listed
git branch -d feature/search  # error: not fully merged
git branch -D feature/search
```

</details>

## 3. 🟡 Теги выпуска

**Задача:** поставьте лёгкий тег и аннотированный, сравните `git describe` и тип объектов.

**Ожидаемый результат:** без аннотированного тега `describe` падает; с ним — `v1.0.0`; `cat-file -t` → `tag`.

<details><summary>Подсказка</summary>

`git tag -a`.

</details>

<details><summary>Решение</summary>

```bash
git tag v0.9.0 HEAD~1
git describe                  # fatal: No annotated tags ... try --tags
git describe --tags
git tag -a v1.0.0 -m "Release 1.0.0"
git describe                  # v1.0.0
git cat-file -t v1.0.0        # tag
```

</details>

## 4. 🔴 Неглубокий клон

**Задача:** воспроизведите поломку `git describe` в клоне `--depth 1` (как в CI) и почините её двумя способами: в Git и в workflow.

**Ожидаемый результат:** сначала `No names found`, после дозагрузки — имя тега.

<details><summary>Подсказка</summary>

`git fetch --unshallow --tags`; у `actions/checkout` есть `fetch-depth`.

</details>

<details><summary>Решение</summary>

```bash
git clone -q --depth 1 "file://$PWD/app" shallow && cd shallow
git describe                  # fatal: No names found
git fetch -q --unshallow --tags
git describe
```

В GitHub Actions:

```yaml
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0   # full history and tags
```

</details>
