---
title: "Основы Git: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Основы Git: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/01-first-repo.sh`](code/examples/01-first-repo.sh), [`examples/02-three-areas.sh`](code/examples/02-three-areas.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

Примеры проверены на Git 2.53. Даты коммитов в стенде зафиксированы; у вас хеши будут другими.

## Настройка

```bash
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
```

Имя и адрес записываются в каждый коммит.

## Первый репозиторий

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

В `git status --short` первая колонка — индекс, вторая — рабочий каталог: `??` — файл не отслеживается, `A` — добавлен в индекс. `app.log` не показан: он в `.gitignore`.

## Три области

```mermaid
flowchart LR
    W[рабочий каталог] -- git add --> I[индекс]
    I -- git commit --> R[репозиторий]
    R -- git restore --> W
```

Индекс — это будущий коммит. Он позволяет зафиксировать не всё, что изменено.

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

`MM` значит: одна правка уже в индексе, другая ещё нет. `git diff` сравнивает рабочий каталог с индексом, `git diff --staged` — индекс с последним коммитом.

## История

```console
$ git commit -m "Extend readme"
[main c214226] Extend readme
 1 file changed, 1 insertion(+)
$ git log --oneline
c214226 Extend readme
1fab8ac Add readme
$ git restore readme.md          # discard the uncommitted "again"
```

| Команда | Что показывает или делает |
|---|---|
| `git status` | что изменено и что попадёт в коммит |
| `git log --oneline --graph` | история |
| `git show c214226` | один коммит с изменениями |
| `git restore файл` | отменить незакоммиченные правки файла |
| `git restore --staged файл` | убрать из индекса, сохранив правки |

`HEAD` — текущий коммит, `HEAD~1` — его родитель.

## Ошибки новичка

- ❌ `git commit -m "fix"` → ✅ сообщение отвечает, **что и зачем** изменено.
- ❌ `git add .` не глядя → ✅ сначала `git status`.
- ❌ `git restore` без раздумий: незакоммиченные правки восстановить нечем.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Командная строка Linux](../../../linux/modules/03-shell-basics/overview.ru.md)

## Источники

- [Pro Git: Git Basics](https://git-scm.com/book/en/v2/Git-Basics-Recording-Changes-to-the-Repository)
- [git-status](https://git-scm.com/docs/git-status)
- [git-restore](https://git-scm.com/docs/git-restore)
