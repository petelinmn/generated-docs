---
title: "Хуки и атрибуты: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Хуки и атрибуты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены на Git 2.53 в контейнере Ubuntu 26.04. Хеши у вас будут другими.

## Что такое хук

Хук — файл в `.git/hooks` с именем события, например `pre-commit`. Если файл исполняемый, Git запускает его в нужный момент. Код возврата `0` — продолжить, не ноль — отменить операцию (у хуков, которые могут отменять).

В новом репозитории в каталоге лежат образцы `*.sample`; чтобы включить хук, уберите `.sample` и сделайте файл исполняемым.

## pre-commit: остановить плохой коммит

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

Хук запускается до создания коммита и видит индекс (`git diff --cached`). Печатать причину надо в stderr и выйти с кодом `1`. Сообщение при `--no-verify` пропускает проверку — поэтому она не заменяет проверку на сервере.

## commit-msg: проверка сообщения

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

Git передаёт хуку путь к файлу с сообщением (`$1`); хук может проверить или изменить его.

## post-commit: уведомление

```console
$ cat .git/hooks/post-commit
#!/bin/sh
echo "post-commit: committed $(git rev-parse --short HEAD)"
$ git commit -qam "docs: more"
post-commit: committed 498748f
```

Хуки `post-*` запускаются после операции и **не могут её отменить**; код возврата игнорируется.

## Общие хуки для команды

`.git/hooks` не клонируется. Кладите хуки в папку внутри репозитория и подключайте её:

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

Каждый участник один раз выполняет `git config core.hooksPath .githooks` (или это делает скрипт установки/менеджер хуков).

## Если хук «не срабатывает»

```console
$ chmod -x .githooks/pre-commit
$ git commit -qam "fix: not exec"; echo "exit $?"
hint: The '.githooks/pre-commit' hook was ignored because it's not set as executable.
hint: You can disable this warning with `git config set advice.ignoredHook false`.
exit 0
```

Нужен бит исполнения (`chmod +x`) и корректная строка `#!`.

## Концы строк: самое нужное

Windows завершает строки `CRLF`, Linux и macOS — `LF`. Если в команде есть и те, и другие, Git покажет «изменения» на каждой строке. Самая надёжная защита — файл `.gitattributes` в репозитории:

```text
* text=auto
```

`text=auto` просит Git самому определять текстовые файлы и хранить их в репозитории с `LF`. Подробнее — на продвинутом уровне.

## Ошибки новичка

- ❌ Хук не исполняемый или без `#!` → ✅ `chmod +x` и первая строка `#!/bin/sh`.
- ❌ Надеяться, что хук есть у всех → ✅ `core.hooksPath` и обязательная проверка в CI.
- ❌ Долгий хук на каждый коммит → ✅ быстрые проверки в `pre-commit`, тяжёлые в `pre-push`/CI.
- ❌ Печатать в stdout и считать, что пользователь увидит → ✅ причину отказа выводить в stderr.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [Pro Git: Git Hooks](https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks)
- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
