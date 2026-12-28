---
title: "Практикум: хуки и атрибуты"
lang: ru
track: git
kind: module
doc: practice
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Практикум: хуки и атрибуты

🌐 **Русский** · [English](practice.en.md)

Хуки `pre-commit`, `commit-msg` и `pre-push`, общая папка хуков, переводы строк и `export-ignore`. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Настройки Git берутся из временного файла, поэтому ваш глобальный конфиг не меняется. Переменные действуют до закрытия терминала.

```bash
git --version
mkdir /tmp/git-practice-10 && cd /tmp/git-practice-10   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Часть 1. pre-commit

```bash
git init -q --bare server.git
git clone -q server.git work 2>/dev/null && cd work
echo base > app.txt && git add . && git commit -qm "Base" && git push -q origin main
cat > .git/hooks/pre-commit <<'END'
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
END
chmod +x .git/hooks/pre-commit
echo 'KEY=1' > .env && git add .env
git commit -m "Add env"; echo "exit $?"
git restore --staged .env && rm .env
```

```text
pre-commit: refusing to commit a .env file
exit 1
```

Ключ `--no-verify` обходит хуки, поэтому клиентский хук — помощь автору, а не защита репозитория.

## Часть 2. commit-msg и общая папка хуков

```bash
mkdir .githooks
cat > .githooks/commit-msg <<'END'
#!/bin/sh
# $1 is the file with the message
if ! grep -qE '^(feat|fix|docs|chore): ' "$1"; then
  echo "commit-msg: the subject must start with feat|fix|docs|chore:" >&2
  exit 1
fi
END
chmod +x .githooks/commit-msg
git config core.hooksPath .githooks          # .git/hooks is ignored from now on
echo a >> app.txt
git commit -am "update"; echo "exit $?"
git commit -qam "fix: update"; echo "exit $?"
git add .githooks && git commit -qm "chore: share the hooks"
```

```text
commit-msg: the subject must start with feat|fix|docs|chore:
exit 1
exit 0
```

## Часть 3. pre-push

```bash
cat > .githooks/pre-push <<'END'
#!/bin/sh
# stdin: "<local ref> <local sha> <remote ref> <remote sha>" per pushed ref
while read local_ref local_sha remote_ref remote_sha; do
  if git log --format=%s "$local_sha" --not --remotes | grep -qi '^fix: wip'; then
    echo "pre-push: a WIP commit would be published, squash it first" >&2
    exit 1
  fi
done
END
chmod +x .githooks/pre-push
git add .githooks && git commit -qm "chore: add pre-push"
echo b >> app.txt && git commit -qam "fix: wip, half done"
git push origin main 2>&1 | head -1
git commit -q --amend -m "feat: finish the feature"
git push -q origin main && git log --oneline -1 origin/main
```

```text
pre-push: a WIP commit would be published, squash it first
f1854a0 feat: finish the feature
```

## Часть 4. Переводы строк

```bash
printf '* text=auto eol=lf\n*.png binary\n' > .gitattributes
printf 'one\r\ntwo\r\n' > crlf.txt
git add .gitattributes crlf.txt
git ls-files --eol crlf.txt                  # i/ is what the repository stores, w/ is the file on disk
git commit -qm "chore: normalise line endings"
git check-attr -a crlf.txt
```

```text
warning: in the working copy of 'crlf.txt', CRLF will be replaced by LF the next time Git touches it
i/lf    w/crlf  attr/text=auto eol=lf 	crlf.txt
crlf.txt: text: auto
crlf.txt: eol: lf
```

## Часть 5. export-ignore: что не попадает в архив

```bash
mkdir docs-internal && echo secret > docs-internal/notes.txt
echo 'docs-internal export-ignore' >> .gitattributes
git add . && git commit -qm "docs: internal notes"
git archive HEAD | tar -t
```

```text
warning: in the working copy of 'crlf.txt', CRLF will be replaced by LF the next time Git touches it
.gitattributes
.githooks/
.githooks/commit-msg
.githooks/pre-push
app.txt
crlf.txt
```

## Убрать за собой

```bash
cd ~ && rm -rf /tmp/git-practice-10
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
