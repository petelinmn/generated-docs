---
title: "Упражнения: Хуки и атрибуты"
lang: ru
track: git
kind: module
doc: exercises
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Упражнения: Хуки и атрибуты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Запретить `.env`

**Задача:** напишите `pre-commit`, который отказывает в коммите, если в индексе есть файл `.env`.

**Ожидаемый результат:** коммит с `.env` отклонён с кодом 1, с `--no-verify` проходит.

<details><summary>Подсказка</summary>

`git diff --cached --name-only` и `grep`.

</details>

<details><summary>Решение</summary>

```console
$ cat .git/hooks/pre-commit
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
$ git add .env
$ git commit -m "add env"; echo "exit $?"
pre-commit: refusing to commit a .env file
exit 1
$ git commit --no-verify -m "add env anyway"; echo "exit $?"
[main 1d56791] add env anyway
 1 file changed, 1 insertion(+)
 create mode 100644 .env
exit 0
```

</details>

## 2. 🟡 Формат сообщений

**Задача:** добавьте хук, требующий тему вида `feat: …`, `fix: …`, `docs: …` или `chore: …`.

**Ожидаемый результат:** `update` отклонён, `fix: update` принят.

<details><summary>Подсказка</summary>

`commit-msg` получает файл с сообщением в `$1`.

</details>

<details><summary>Решение</summary>

```console
$ cat .git/hooks/commit-msg
#!/bin/sh
# $1 is the file with the message
if ! grep -qE '^(feat|fix|docs|chore): ' "$1"; then
  echo "commit-msg: subject must start with feat|fix|docs|chore:" >&2
  exit 1
fi
$ git commit -am "update"; echo "exit $?"
commit-msg: subject must start with feat|fix|docs|chore:
exit 1
$ git commit -am "fix: update"; echo "exit $?"
[main 25e14ef] fix: update
 1 file changed, 1 insertion(+)
exit 0
```

</details>

## 3. 🟡 Хуки для всех

**Задача:** сделайте так, чтобы хуки команды лежали в репозитории и работали у каждого участника.

**Ожидаемый результат:** после `git config core.hooksPath .githooks` хук из репозитория срабатывает.

<details><summary>Подсказка</summary>

Нужна папка внутри репозитория и настройка пути.

</details>

<details><summary>Решение</summary>

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

</details>

## 4. 🟡 Единые концы строк

**Задача:** в репозитории файл `win.txt` с CRLF. Настройте `.gitattributes`, чтобы в индексе были `LF`, а `.sh` всегда с `LF`.

**Ожидаемый результат:** `git ls-files --eol` показывает `i/lf`.

<details><summary>Подсказка</summary>

`text=auto` и `git add --renormalize`.

</details>

<details><summary>Решение</summary>

```console
$ git ls-files --eol                       # index / working tree / attribute
i/-text w/-text attr/                 	data.bin
i/lf    w/lf    attr/                 	unix.txt
i/crlf  w/crlf  attr/                 	win.txt
$ cat .gitattributes
* text=auto
*.sh text eol=lf
*.bat text eol=crlf
*.bin binary
$ git add --renormalize . && git status -s
M  win.txt
?? .gitattributes
?? run.bat
?? run.sh
$ git ls-files --eol
i/-text w/-text attr/-text            	data.bin
i/lf    w/lf    attr/text=auto        	unix.txt
i/lf    w/crlf  attr/text=auto        	win.txt
warning: in the working copy of 'win.txt', CRLF will be replaced by LF the next time Git touches it
```

</details>

## 5. 🔴 Архив без тестов

**Задача:** соберите архив релиза без каталога `tests/` и подставьте в файл `VERSION` короткий хеш коммита.

**Ожидаемый результат:** в архиве нет `tests/`, `VERSION` содержит хеш.

<details><summary>Подсказка</summary>

`export-ignore` и `export-subst`.

</details>

<details><summary>Решение</summary>

```console
$ echo 'tests/ export-ignore' >> .gitattributes
$ git archive HEAD | tar -t | sort            # tests/ is not in the archive
.gitattributes
data.bin
f1.txt
main.py
run.bat
run.sh
unix.txt
win.txt
$ echo 'VERSION export-subst' >> .gitattributes
$ echo '$Format:%h$' > VERSION && git add -A && git commit -qm v
$ git archive HEAD VERSION | tar -xO         # substituted only in the archive
5a7d989
```

</details>
