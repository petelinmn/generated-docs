---
title: "Git для CI/CD: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Git для CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/basics.ru.md). Вывод получен в контейнере Ubuntu 26.04 с Git 2.53.0. Чтобы хеши коммитов совпадали при повторе, автор и дата коммитов зафиксированы переменными `GIT_AUTHOR_*`/`GIT_COMMITTER_*` (дата `2026-12-01T10:00:00Z`).

## Ветки и коммиты

Ветка — подвижный указатель на коммит. Работу ведут в отдельной ветке, а `main` остаётся рабочей:

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  commit id: "fix typo"
  checkout main
  commit id: "hotfix"
  merge feature/login
```

## Слияние

Если `main` ушла вперёд, `git merge --no-ff` создаёт **коммит слияния** с двумя родителями:

```console
$ git switch -c feature/login
Switched to a new branch 'feature/login'
$ echo login > login.txt; git add .; git commit -qm "feat: add login"
$ echo "login v2" > login.txt; git commit -qam "fix: login typo"
$ git switch main
Switched to branch 'main'
$ echo hotfix > hotfix.txt; git add .; git commit -qm "fix: urgent hotfix"
$ git merge --no-ff -m "Merge feature/login" feature/login
Merge made by the 'ort' strategy.
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git log --oneline --graph
*   b242afb Merge feature/login
|\
| * aca6fa2 fix: login typo
| * ee46710 feat: add login
* | 3abe785 fix: urgent hotfix
|/
* c640514 feat: initial app
```

Если `main` не менялась, слияние — **fast-forward**: указатель просто сдвигается, новый коммит не нужен:

```console
$ git switch -c docs; echo readme > README.md; git add .; git commit -qm "docs: readme"; git switch -q main
Switched to a new branch 'docs'
$ git merge docs
Updating b242afb..1d182d1
Fast-forward
 README.md | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 README.md
```

## Конфликты

Если обе ветки изменили одни и те же строки, Git не выберет сам:

```console
$ git merge c1
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.txt
$ cat app.txt
<<<<<<< HEAD
v2 from main
=======
v2 from c1
>>>>>>> c1
```

Нужно отредактировать файл, оставить правильный вариант, затем `git add app.txt` и `git commit`. Передумали — `git merge --abort` вернёт всё как было.

## Pull request

Pull request — предложение слить ветку, вокруг которого строится CI:

1. `git push -u origin feature/login` — ветка на GitHub.
2. Открывается PR в `main`; запускаются workflow с событием `pull_request`.
3. Ревьюер смотрит изменения, CI показывает статус проверок.
4. Если проверки зелёные и есть одобрение — PR сливается выбранным способом.

Проверки PR запускаются на **тестовом коммите слияния** PR с целевой веткой, а не на голой ветке (подробнее — в [экспертной теории](expert.ru.md#внутреннее-устройство)).

## Теги

Тег — неподвижная метка на коммите, обычно версия выпуска:

```console
$ git tag v0.9.0 HEAD~3
$ git describe
fatal: No annotated tags can describe '055e575a48078f11b17293bc76fa4c1b32e5c4d7'.
However, there were unannotated tags: try --tags.
$ git describe --tags
v0.9.0-3-g055e575
$ git tag -a v1.0.0 -m "Release 1.0.0" HEAD~1
$ git describe
v1.0.0-1-g055e575
$ git cat-file -t v1.0.0; git cat-file -t v0.9.0
tag
commit
```

- **Лёгкий** тег (`git tag v0.9.0`) — просто имя для коммита.
- **Аннотированный** (`git tag -a`) — отдельный объект с автором, датой и сообщением. `git describe` без `--tags` видит только такие.
- `v1.0.0-1-g055e575` — ближайший тег, число коммитов после него и сокращённый хеш.
- Теги отправляются отдельно: `git push origin v1.0.0`.

## Типичные ошибки новичков

- ❌ Работать прямо в `main` → ✅ ветка и PR, даже для мелочей.
- ❌ Ветка живёт неделями → ✅ сливать маленькими частями.
- ❌ Решать конфликт, не глядя на обе версии → ✅ понять, зачем менялась каждая.
- ❌ Лёгкие теги для выпусков → ✅ `git tag -a`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Что такое CI/CD](../01-what-is-cicd/overview.ru.md)

## Источники

- [Pro Git: Git Branching](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-merge](https://git-scm.com/docs/git-merge)
- [git-tag](https://git-scm.com/docs/git-tag), [git-describe](https://git-scm.com/docs/git-describe)
- [GitHub Docs: About pull requests](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests)
