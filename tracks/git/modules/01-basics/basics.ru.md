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
updated: 2026-12-28
---

# Основы Git: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Код:** [`examples/01-first-repo.sh`](code/examples/01-first-repo.sh), [`examples/02-three-areas.sh`](code/examples/02-three-areas.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## О чём этот модуль

Система контроля версий (version control system) хранит историю изменений проекта: кто, когда и что изменил, и позволяет вернуться к любому состоянию. Git — распределённая система: полная история лежит у каждого разработчика. Это первый модуль трека; по нему остальные модули строят работу с ветками, удалёнными репозиториями и историей. К концу модуля читатель умеет:

- создать репозиторий и сделать коммиты;
- объяснить три области (рабочее дерево, индекс, репозиторий) и читать `git status --short`;
- смотреть историю и отменять неподготовленные изменения;
- исключать файлы через `.gitignore` и исправлять случайно добавленные.

## Модель: три области и снимки

Коммит (commit) — снимок всего проекта с сообщением, автором и ссылкой на предыдущий коммит. Git хранит не разницу между версиями, а снимки, соединённые в цепочку. Чтобы собрать снимок, файлы проходят три **области**. **Рабочее дерево (working tree)** — файлы на диске, которые вы правите. **Индекс (index, staging area)** — «подготовленный» следующий снимок: в него `git add` кладёт нужные изменения. **Репозиторий (repository)** — история коммитов в папке `.git`. Аналогия: фотосъёмка. Рабочее дерево — сцена, индекс — кадр, который выбрали, репозиторий — альбом.

```mermaid
flowchart LR
  W["working tree"] -->|"git add"| I["index (next snapshot)"]
  I -->|"git commit"| R["repository (history)"]
  R -->|"git restore"| W
```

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

## Сценарий: лог-файл попал в репозиторий

Частая ситуация: файл `app.log` закоммичен, а потом его решили игнорировать. Правило в `.gitignore` на уже отслеживаемый файл не действует: Git продолжает следить за ним, пока файл не убран из индекса.

```bash
git init -q shop && cd shop
echo 'order-1' > orders.txt
echo 'debug=1' > app.log
git add . && git commit -qm "Add orders and a log by mistake"
echo '*.log' > .gitignore
git status --short
echo "--- the ignore rule does not touch a tracked file"
echo 'debug=2' >> app.log
git status --short
git check-ignore -v app.log || echo "app.log is tracked, so no ignore rule applies"
echo "--- stop tracking, keep the file"
git rm --cached -q app.log
git add .gitignore
git status --short
git commit -qm "Stop tracking app.log"
git status --short
git check-ignore -v app.log
git log --oneline --stat
```

```text
?? .gitignore
--- the ignore rule does not touch a tracked file
 M app.log
?? .gitignore
app.log is tracked, so no ignore rule applies
--- stop tracking, keep the file
A  .gitignore
D  app.log
.gitignore:1:*.log	app.log
df8080c Stop tracking app.log
 .gitignore | 1 +
 app.log    | 1 -
 2 files changed, 1 insertion(+), 1 deletion(-)
a8667c4 Add orders and a log by mistake
 app.log    | 1 +
 orders.txt | 1 +
 2 files changed, 2 insertions(+)
```

### Разбор

- После добавления `.gitignore` статус показывает только `?? .gitignore`. Но после `echo 'debug=2' >> app.log` появляется ` M app.log`: файл по-прежнему отслеживается, правило его не скрывает, а `git check-ignore -v` ничего не находит.
- `git rm --cached app.log` убирает файл **только из индекса**: на диске он остаётся. Статус показывает `D  app.log` (удалён из индекса) и `A  .gitignore`; после коммита файл становится неотслеживаемым и скрывается правилом.
- Теперь `git check-ignore -v app.log` указывает правило и строку: `.gitignore:1:*.log`. В истории старые версии `app.log` остаются: если в файле были секреты, одного `rm --cached` недостаточно ([модуль 12](../12-rewriting-history/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| история изменений кода и текстов | Git | копии папок `v1`, `v2_final` |
| коммит только части изменений | `git add file` (индекс) | `git commit -a` без просмотра |
| файлы сборки и логи не нужны в истории | `.gitignore` | удаление вручную перед коммитом |
| большие бинарные файлы (видео, образы) | Git LFS или хранилище артефактов ([модуль 13](../13-large-repositories/basics.ru.md)) | обычные коммиты |
| секреты (пароли, ключи) | менеджер секретов и `.gitignore` для локальных файлов | коммит «на время» |

Сравнение с аналогами: Git сравнивают с централизованными системами (SVN, TFS): там история на сервере, а локальный коммит невозможен без сети. В Git коммит локален и мгновенен, а синхронизация с сервером — отдельный шаг ([модуль 03](../03-remotes/basics.ru.md)). Аналоги по назначению — Mercurial и Perforce; практически Git стал стандартом. Плата за гибкость — более сложная модель с индексом и ветками. Подробнее — в [продвинутой теории](advanced.ru.md); основы командной строки — в [модуле о командной строке Linux](../../../linux/modules/03-shell-basics/overview.ru.md).

## Попробуйте сами

1. Что покажет `git status --short` после изменения файла, который уже в индексе, ещё раз?
2. Почему правило `*.log` в `.gitignore` не скрыло `app.log` в сценарии?
3. Чем `git restore file` отличается от `git restore --staged file`?

<details>
<summary>Ответы</summary>

1. `MM file`: одно изменение уже в индексе, второе только в рабочем дереве; `git diff --staged` показывает первое, `git diff` — второе.
2. Файл уже отслеживался: `.gitignore` действует только на неотслеживаемые файлы. Нужно `git rm --cached app.log` и коммит.
3. `git restore file` откатывает файл в рабочем дереве к индексу (изменения пропадают); `git restore --staged file` убирает файл из индекса, оставляя изменения на диске.

</details>

## Ошибки новичка

- ❌ `git commit -m "fix"` → ✅ сообщение отвечает, **что и зачем** изменено.
- ❌ `git add .` не глядя → ✅ сначала `git status`.
- ❌ `git restore` без раздумий: незакоммиченные правки восстановить нечем.

## Итоги

- Коммит — снимок проекта; история — цепочка коммитов.
- Три области: рабочее дерево → индекс (`git add`) → репозиторий (`git commit`).
- `git status --short` показывает две колонки: индекс и рабочее дерево; `git diff` и `git diff --staged` сравнивают соответствующие пары.
- `.gitignore` скрывает только неотслеживаемые файлы; отслеживаемый убирают `git rm --cached`.
- `git restore` откатывает изменения в рабочем дереве безвозвратно: проверяйте перед использованием.

**Дальше:** как вести параллельные линии работы — ветки и слияние — в [модуле 02](../02-branching-and-merging/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Командная строка Linux](../../../linux/modules/03-shell-basics/overview.ru.md)

## Источники

- [Pro Git: Git Basics](https://git-scm.com/book/en/v2/Git-Basics-Recording-Changes-to-the-Repository)
- [git-status](https://git-scm.com/docs/git-status)
- [git-restore](https://git-scm.com/docs/git-restore)
