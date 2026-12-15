---
title: "Упражнения: Основы Git"
lang: ru
track: git
kind: module
doc: exercises
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Упражнения: Основы Git

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

> Решения в виде запускаемых скриптов: [`code/solutions/`](code/solutions/). Каждый печатает `OK` для выполненной проверки.

## 1. 🟢 Первый коммит

**Задача:** создайте репозиторий с `readme.md` так, чтобы файлы `*.log` не попадали в историю.

**Ожидаемый результат:** в коммите `readme.md` и `.gitignore`.

<details><summary>Подсказка</summary>

`git init`, `.gitignore`, `add`, `commit`.

</details>

<details><summary>Решение</summary>

```console
$ git init demo
Initialized empty Git repository in /lab/g/demo/.git/
$ cd demo
$ echo 'hello' > readme.md; echo '*.log' > .gitignore; echo noise > app.log
$ git status --short
?? .gitignore
?? readme.md
$ git add .
$ git status --short
A  .gitignore
A  readme.md
$ git commit -m "Add readme"
[main (root-commit) 1fab8ac] Add readme
 2 files changed, 2 insertions(+)
 create mode 100644 .gitignore
 create mode 100644 readme.md
```

</details>

## 2. 🟡 Две правки — два коммита

**Задача:** измените файл дважды так, чтобы в первый коммит попала только первая правка.

**Ожидаемый результат:** `MM` в статусе перед коммитом.

<details><summary>Подсказка</summary>

`git add` между правками.

</details>

<details><summary>Решение</summary>

```console
$ echo 'world' >> readme.md
$ git add readme.md
$ echo 'again' >> readme.md
$ git status --short
MM readme.md
$ git diff --staged
diff --git a/readme.md b/readme.md
index ce01362..94954ab 100644
--- a/readme.md
+++ b/readme.md
@@ -1 +1,2 @@
 hello
+world
$ git diff
diff --git a/readme.md b/readme.md
index 94954ab..0056b4a 100644
--- a/readme.md
+++ b/readme.md
@@ -1,2 +1,3 @@
 hello
 world
+again
```

</details>

## 3. 🟡 Перестать отслеживать конфиг

**Задача:** файл `conf.env` уже в репозитории. Прекратите его отслеживать, не удаляя с диска.

**Ожидаемый результат:** `D` в статусе, файл на месте.

<details><summary>Подсказка</summary>

`git rm` с ключом про индекс.

</details>

<details><summary>Решение</summary>

```console
$ echo secret > conf.env; git add conf.env; git commit -qm "Add config"
$ echo conf.env >> .gitignore; echo changed >> conf.env
$ git status --short
 M .gitignore
 M conf.env
$ git rm --cached conf.env
rm 'conf.env'
$ git status --short
 M .gitignore
D  conf.env
$ git commit -qam "Stop tracking config"
$ git show HEAD~1:conf.env
secret
```

</details>

## 4. 🔴 Найти «потерянный» коммит

**Задача:** исправьте последний коммит через `--amend` и найдите хеш старой версии.

**Ожидаемый результат:** в reflog видны оба коммита.

<details><summary>Подсказка</summary>

`git reflog`.

</details>

<details><summary>Решение</summary>

```console
$ echo x > x.txt; git add x.txt; git commit -qm wip
$ git log --oneline -1
641696a wip
$ git commit --amend -m "Add x"
[main a86ff5d] Add x
...
$ git log --oneline
a86ff5d Add x
c214226 Extend readme
1fab8ac Add readme
$ git reflog
a86ff5d HEAD@{0}: commit (amend): Add x
641696a HEAD@{1}: commit: wip
c214226 HEAD@{2}: commit: Extend readme
1fab8ac HEAD@{3}: commit (initial): Add readme
```

</details>
