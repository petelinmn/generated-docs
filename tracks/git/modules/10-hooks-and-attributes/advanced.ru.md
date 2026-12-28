---
title: "Хуки и атрибуты: продвинутая теория"
lang: ru
track: git
kind: module
doc: advanced
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Хуки и атрибуты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## pre-push

```console
$ cat .githooks/pre-push
#!/bin/sh
# stdin: <local ref> <local sha> <remote ref> <remote sha>
while read lref lsha rref rsha; do echo "pre-push: $lref -> $rref"; done
echo "pre-push: remote=$1"
exit 1
$ git push origin main; echo "exit $?"
pre-push: refs/heads/main -> refs/heads/main
pre-push: remote=origin
error: failed to push some refs to '../srv.git'
exit 1
$ git push --no-verify -q origin main; echo "exit $?"
exit 0
```

`pre-push` получает имя удалённого репозитория (`$1`), адрес (`$2`) и по stdin — строки `<локальная ссылка> <хеш> <удалённая ссылка> <хеш>`. По ним можно, например, запретить отправку в `main` или прогнать тесты только для отправляемых коммитов. `--no-verify` его пропускает.

## Конфликт названий: .git/hooks и core.hooksPath

С `core.hooksPath` Git смотрит **только** в указанную папку, а не в `.git/hooks`. Путь может быть относительным (от корня рабочего дерева) или абсолютным; общую папку для всех репозиториев можно задать в глобальной конфигурации.

## Концы строк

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

Столбцы `git ls-files --eol`: `i/` — как хранится в индексе, `w/` — в рабочем каталоге, `attr/` — какой атрибут действует. `i/crlf` значит, что в репозиторий попали `CRLF`.

- `text=auto` — Git сам определяет текст и нормализует его в `LF` при добавлении;
- `eol=lf` / `eol=crlf` — какие концы строк писать в рабочий каталог (скрипты `.sh` всегда с `LF`, `.bat` — с `CRLF`);
- `binary` — не трогать и не сравнивать построчно;
- `git add --renormalize .` пересчитывает уже закоммиченные файлы по новым правилам.

### Что показывает check-attr

```console
$ git check-attr -a run.sh win.txt data.bin
run.sh: text: set
run.sh: eol: lf
win.txt: text: auto
data.bin: binary: set
data.bin: diff: unset
data.bin: merge: unset
data.bin: text: unset
$ git check-attr text eol -- run.bat
run.bat: text: set
run.bat: eol: crlf
```

### Защита: safecrlf

```console
$ git -c core.safecrlf=true -c core.autocrlf=input add f1.txt   # f1.txt has CRLF
fatal: CRLF would be replaced by LF in f1.txt
$ git -c core.autocrlf=input add f1.txt
warning: in the working copy of 'f1.txt', CRLF will be replaced by LF the next time Git touches it
$ git ls-files --eol f1.txt
i/lf    w/crlf  attr/text=auto        	f1.txt
```

`core.safecrlf=true` останавливает операцию, которая необратимо изменила бы концы строк; `warn` лишь предупреждает.

## export-ignore и export-subst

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

`export-ignore` исключает пути из `git archive` (и из архивов, которые строит хостинг); `export-subst` подставляет плейсхолдеры вроде `$Format:%h$` — удобно, чтобы зашить хеш релиза.

## Лучшие практики

- Коммитьте `.gitattributes` в первый же день проекта с `* text=auto` и явными `eol` для скриптов.
- После изменения правил: `git add --renormalize .` и отдельный коммит.
- Хуки держите быстрыми и дублируйте в CI: хук можно обойти.
- Не кладите в хуки секреты и сетевые вызовы.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Удалённые репозитории](../03-remotes/advanced.ru.md)

## Источники

- [githooks: pre-push](https://git-scm.com/docs/githooks#_pre_push)
- [gitattributes: Checking-out and checking-in](https://git-scm.com/docs/gitattributes#_checking_out_and_checking_in)
- [git-ls-files: --eol](https://git-scm.com/docs/git-ls-files)
- [git-check-attr](https://git-scm.com/docs/git-check-attr)
