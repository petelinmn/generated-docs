---
title: "Основы Git: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 01-basics
part: 1
tags: [git, version-control, commit, staging-area, gitignore]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Основы Git: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/03-objects.sh`](code/examples/03-objects.sh), [`examples/06-rename-detection.sh`](code/examples/06-rename-detection.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Git — это хранилище объектов «ключ — значение», где ключ вычисляется из содержимого: заголовок `тип размер\0` плюс данные, затем SHA-1 (репозиторий можно создать и с SHA-256). Отсюда два следствия: одинаковые файлы хранятся один раз, а изменение любого коммита меняет хеши всех его потомков.

```console
$ echo hello | git hash-object --stdin
ce013625030ba8dba906f756967f9e9ca394464a
$ git ls-files -s
100644 397b4a7624e35fa60563a9c03b1213d93f7b6546 0	.gitignore
100644 94954abda49de8615a048f8d2e64b5de848e27a1 0	readme.md
```

Индекс (`.git/index`) — отсортированный список путей с хешами и сведениями о файлах на диске; по ним `status` быстро понимает, что не менялось. Новые объекты пишутся по одному файлу (loose), позже `git gc` складывает их в **packfile** с дельта-сжатием. Снимок на уровне модели и дельты на уровне хранения не противоречат друг другу.

## Справочник

### Состояние и изменения

| Команда | Смысл |
|---|---|
| `git status -sb` | кратко, с веткой |
| `git diff`, `--staged`, `HEAD` | рабочий каталог и индекс; индекс и HEAD; всё против HEAD |
| `git diff A B`, `A...B` | два коммита; от общего предка A и B до B |
| `--stat`, `--name-only`, `--word-diff` | формы вывода |

### История

| Команда | Смысл |
|---|---|
| `git log --oneline --graph --all` | весь граф |
| `git log -p`, `--stat` | с изменениями |
| `git log --author=Ann --since="2 weeks"` | фильтры |
| `git log -S'строка'` | где менялось число вхождений строки |
| `git log --follow -- путь` | с учётом переименований |
| `git blame файл` | кто менял каждую строку |

### Адресация коммитов

| Запись | Значение |
|---|---|
| `HEAD~2` | дед по первой линии |
| `HEAD^2` | второй родитель слияния |
| `main@{1}`, `@{yesterday}` | по reflog |
| `:/текст` | свежий коммит с таким сообщением |
| `HEAD~1:conf.env` | файл из коммита |

### Отмена

| Нужно | Команда |
|---|---|
| Отменить правки файла | `git restore файл` |
| Убрать из индекса | `git restore --staged файл` |
| Вернуть файл из коммита | `git restore --source=HEAD~1 файл` |
| Исправить последний коммит | `git commit --amend` |
| Отменить опубликованный коммит | `git revert <хеш>` |
| Передвинуть ветку назад | `git reset --soft`, `--mixed` (по умолчанию), `--hard` |

`--soft` оставляет изменения в индексе, `--mixed` — только в рабочем каталоге, `--hard` удаляет и их.

### Настройки

Уровни: system, global, local (`.git/config`); ближайший к репозиторию выигрывает. `git config --list --show-origin` показывает, откуда взято значение. Переводы строк на Windows управляются `core.autocrlf` и файлом `.gitattributes` (`* text=auto`).

## Подвохи

### Индекс хранит старую версию файла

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

После `git add` файл изменили снова — в коммит попадёт то, что было в момент `add`.

### Пустые каталоги не отслеживаются

```console
$ mkdir empty
$ git status --short
$
```

Git хранит файлы, а не каталоги. Обычный приём — пустой `.gitkeep`.

### ignore не действует на отслеживаемое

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

### amend меняет хеш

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

### Секрет остаётся в истории

Удаление файла новым коммитом ничего не стирает: `git show <старый>:файл` его вернёт. Переписывание истории (`git filter-repo`) не отзывает чужие копии, поэтому секрет всегда меняют.

## Компромиссы и альтернативы

| Система | Сильная сторона | Цена |
|---|---|---|
| Git | скорость, дешёвые ветки, работа без сети | большие файлы и гигантские репозитории требуют ухищрений |
| Mercurial | простой интерфейс | маленькая экосистема |
| Subversion, Perforce | большие бинарные файлы, блокировки | нужен сервер почти для всего |
| Jujutsu (`jj`) | удобная работа с историей поверх Git-репозитория | молодой инструмент |

## Вопросы с собеседований

**1. Что хранит коммит: изменения или снимок?**

<details><summary>Ответ</summary>

Снимок: ссылку на дерево всех файлов. Различия вычисляются при показе.

</details>

**2. Зачем нужен индекс?**

<details><summary>Ответ</summary>

Чтобы собрать коммит из выбранных изменений и видеть его до фиксации.

</details>

**3. Что такое HEAD?**

<details><summary>Ответ</summary>

Ссылка на то, где вы сейчас: обычно на ветку, в detached-состоянии — прямо на коммит.

</details>

**4. Чем reset --soft, --mixed и --hard отличаются?**

<details><summary>Ответ</summary>

Все двигают ветку. `--soft` не трогает индекс и файлы, `--mixed` сбрасывает индекс, `--hard` — индекс и отслеживаемые файлы.

</details>

**5. Чем revert отличается от reset?**

<details><summary>Ответ</summary>

`revert` добавляет обратный коммит и безопасен для общей истории, `reset` переписывает положение ветки.

</details>

**6. Почему файл из .gitignore всё равно попадает в коммиты?**

<details><summary>Ответ</summary>

Он уже отслеживается. Нужен `git rm --cached`.

</details>

**7. Как вернуть коммит после reset --hard?**

<details><summary>Ответ</summary>

Найти его в `git reflog` и создать ветку или выполнить `reset` на него, пока объекты не удалены сборщиком.

</details>

**8. Как Git понимает, что файл переименован?**

<details><summary>Ответ</summary>

Сравнивает содержимое удалённых и добавленных файлов; порог похожести по умолчанию 50%.

</details>

**9. Подвох: сколько копий файла хранится, если он одинаков в 100 коммитах?**

<details><summary>Ответ</summary>

Один blob: имя объекта зависит только от содержимого.

</details>

**10. Чем HEAD~2 отличается от HEAD^2?**

<details><summary>Ответ</summary>

`~2` — два шага назад по первым родителям, `^2` — второй родитель коммита слияния.

</details>

## Шпаргалка

```bash
git status -sb
git add -p
git diff --staged
git commit
git log --oneline --graph --all
git restore --staged file
git reflog
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Ветки и слияния](../02-branching-and-merging/expert.ru.md)

## Источники

- [gitrevisions](https://git-scm.com/docs/gitrevisions)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-diff](https://git-scm.com/docs/git-diff)
- [Git Internals: Packfiles](https://git-scm.com/book/en/v2/Git-Internals-Packfiles)
