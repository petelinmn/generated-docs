---
title: "Процессы работы: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Процессы работы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## Релизные ветки и перенос исправлений

Когда нужно поддерживать выпущенную версию, от тега создают ветку `release/1.0`; в основной ветке продолжается новая работа. Исправление находят в `main` и **копируют** в релизную ветку:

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

`-x` дописывает в сообщение хеш исходного коммита: позже понятно, откуда копия. Правило: исправление делают в `main` (или как можно «выше по течению») и переносят вниз, а не наоборот.

### Что уже перенесено

```console
$ git cherry -v release/1.0 main      # "-" = an equivalent patch is already there
+ 691e5b25226f3146b0b922b82902237e1758725b Add feature
- eb3c1f325032e66bc5ed70770765e5097591455f Fix crash
```

`git cherry` сравнивает патчи, а не хеши: `-` означает, что эквивалентное изменение уже есть в ветке.

### Конфликт при cherry-pick

```console
$ git cherry-pick main
Auto-merging c.txt
CONFLICT (add/add): Merge conflict in c.txt
error: could not apply 19dab95... C main
hint: After resolving the conflicts, mark them with
hint: "git add/rm <pathspec>", then run
hint: "git cherry-pick --continue".
$ git cherry-pick --abort
```

Решение — как при слиянии: правка, `git add`, `git cherry-pick --continue`; `--skip` и `--abort` тоже есть. Диапазон: `git cherry-pick A..B`, слияние: `-m 1`.

## Теги и версии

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

Аннотированные теги (`-a`) хранят автора, дату и сообщение; именно их использует `git describe`. `v1.1-1-g448c7f3` — «после `v1.1` один коммит, хеш `448c7f3`»: удобная строка версии для сборки. Теги не отправляются сами (`git push --follow-tags`).

## Патчи по почте

```console
$ git format-patch -1 HEAD -o /tmp/patches
/tmp/patches/0001-After.patch
$ cd ../other-repo
$ git am /tmp/patches/0001-After.patch   # the commit arrives with author and message
Applying: After
```

`format-patch` превращает коммиты в файлы-письма, `am` применяет их с сохранением автора и сообщения. Так работают проекты, где вклад идёт рассылкой (например, ядро Linux).

## Диапазоны для релиз-нот

```console
$ git log --oneline --no-merges v1.0..main    # what is in the release
$ git shortlog -s v1.0..main
     7	Ann
$ git merge-base main release/1.0               # where the lines diverged
21f9083cbdaf1165c47c50f02d1561ca25b41548
```

`v1.0..main` — всё, что вошло после тега; `merge-base` показывает точку расхождения двух линий.

## Лучшие практики

- Одно исправление — один коммит, пригодный для `cherry-pick`.
- Исправляйте в основной ветке и переносите в релизные с `-x`.
- Теги только на коммиты, которые прошли CI; аннотированные и подписанные для релизов.
- Договоритесь о способе слияния и закрепите его в настройках хостинга.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Удалённые репозитории](../03-remotes/advanced.ru.md)

## Источники

- [git-cherry-pick](https://git-scm.com/docs/git-cherry-pick)
- [git-describe](https://git-scm.com/docs/git-describe)
- [git-format-patch](https://git-scm.com/docs/git-format-patch)
- [git-am](https://git-scm.com/docs/git-am)
