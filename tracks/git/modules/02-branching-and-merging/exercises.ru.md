---
title: "Упражнения: Ветки и слияния"
lang: ru
track: git
kind: module
doc: exercises
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Упражнения: Ветки и слияния

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

> Решения в виде запускаемых скриптов: [`code/solutions/`](code/solutions/). Каждый печатает `OK` для выполненной проверки.

## 1. 🟢 Ветка и перемотка

**Задача:** сделайте изменение в ветке `feature` и влейте его в `main`.

**Ожидаемый результат:** `Fast-forward` в выводе слияния.

<details><summary>Подсказка</summary>

`switch -c`, коммит, `switch main`, `merge`.

</details>

<details><summary>Решение</summary>

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

</details>

## 2. 🟡 Коммит слияния

**Задача:** добавьте по коммиту в `main` и `search` и слейте ветки.

**Ожидаемый результат:** граф с двумя линиями.

<details><summary>Подсказка</summary>

`git log --oneline --graph`.

</details>

<details><summary>Решение</summary>

```console
$ # "Add search" committed on branch search, "Add docs" on main
$ git merge --no-edit search
Merge made by the 'ort' strategy.
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git log --oneline --graph
*   3cb0fa7 Merge branch 'search'
|\
| * 13231f6 Add search
* | ede722a Add docs
|/
* 907322b Add login
* 25ecb04 Initial
```

</details>

## 3. 🟡 Разрешить конфликт

**Задача:** измените одну строку `app.cfg` по-разному в двух ветках, слейте и выберите третье значение.

**Ожидаемый результат:** коммит слияния с `color = teal`.

<details><summary>Подсказка</summary>

Отредактируйте файл, затем `add` и `commit`.

</details>

<details><summary>Решение</summary>

```console
$ # branch green sets color = green, main sets color = red
$ git merge green
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.cfg
$ cat app.cfg
title
<<<<<<< HEAD
color = red
=======
color = green
>>>>>>> green
end
```

```console
$ printf "title\ncolor = teal\nend\n" > app.cfg && git add app.cfg && git commit --no-edit
[main eea6bc4] Merge branch 'green'
```

</details>

## 4. 🔴 Увидеть предка

**Задача:** повторите конфликт так, чтобы в файле было видно исходное значение.

**Ожидаемый результат:** блок `|||||||` со строкой `color = blue`.

<details><summary>Подсказка</summary>

`merge.conflictStyle`.

</details>

<details><summary>Решение</summary>

```console
$ git config merge.conflictStyle zdiff3; git merge --abort; git merge green >/dev/null; cat app.cfg
title
<<<<<<< HEAD
color = red
||||||| 3cb0fa7
color = blue
=======
color = green
>>>>>>> green
end
```

</details>
