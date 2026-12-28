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
updated: 2026-12-28
---

# Хуки и атрибуты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

Договорённости команды («не коммитить `.env`», «сообщение начинается с `feat:`», «не публиковать черновики») без проверки нарушаются. Из [модуля 03](../03-remotes/basics.ru.md) известно, что `push` отправляет коммиты на сервер. Хуки (hooks) позволяют встроить проверку прямо в команды Git. К концу модуля читатель умеет:

- написать хуки `pre-commit`, `commit-msg`, `post-commit`, `pre-push`;
- раздавать хуки команде через `core.hooksPath`;
- диагностировать «не срабатывающий» хук;
- настроить окончания строк через `.gitattributes`.

## Модель: контрольные пункты на пути команды

Хук — это скрипт-«контролёр», который Git вызывает в точках своей работы. Имя файла задаёт событие: `pre-commit` (до создания коммита), `commit-msg` (проверка сообщения), `pre-push` (до отправки), `post-commit` (после коммита). Правило одно: у хука с приставкой `pre-` код выхода не ноль означает **отмену** операции; хуки `post-` ничего не отменяют. Хук получает данные через аргументы и стандартный ввод и видит репозиторий. Файл `.gitattributes` — другой механизм: он задаёт **атрибуты путей** (как обрабатывать концы строк, что считать бинарным), а не запускает код.

```mermaid
flowchart LR
  C["git commit"] --> P1["pre-commit"] --> P2["commit-msg"] --> OK["commit created"] --> P3["post-commit"]
  PU["git push"] --> P4["pre-push"] -->|"exit 0"| S["server"]
  P4 -->|"exit 1"| X["push cancelled"]
```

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

## Сценарий: не пустить WIP-коммит на сервер

Команда договорилась не публиковать черновые коммиты. Договорённость нужно проверять машиной: хук `pre-push` смотрит на коммиты, которых ещё нет на сервере, и отклоняет отправку, если сообщение начинается с `wip`. Хук лежит в папке `.githooks` внутри репозитория, потому что `.git/hooks` не клонируется; `core.hooksPath` указывает на эту папку. В конце — правило концов строк в `.gitattributes`.

```bash
git init -q --bare server.git
git clone -q server.git work 2>/dev/null && cd work
mkdir .githooks
cat > .githooks/pre-push <<'EOF'
#!/bin/sh
# stdin: "<local ref> <local sha> <remote ref> <remote sha>" per pushed ref
while read local_ref local_sha remote_ref remote_sha; do
  if git log --format=%s "$local_sha" --not --remotes 2>/dev/null | grep -qi '^wip'; then
    echo "pre-push: a WIP commit would be published, squash it first" >&2
    exit 1
  fi
done
EOF
chmod +x .githooks/pre-push
git config core.hooksPath .githooks
echo base > app.txt && git add . && git commit -qm "Base"
git push -q origin main
echo "--- a WIP commit is blocked"
echo a >> app.txt && git commit -qam "wip: half done"
git push origin main 2>&1 | tail -2; echo "exit ${PIPESTATUS[0]}"
echo "--- fix the history, push again"
git commit -q --amend -m "feat: finish the feature"
git push origin main 2>&1 | tail -1
echo "--- line endings: one rule for everyone"
printf '* text=auto eol=lf\n*.png binary\n' > .gitattributes
printf 'one\r\ntwo\r\n' > crlf.txt
git add .gitattributes crlf.txt 2>&1 | head -2
git ls-files --eol crlf.txt
```

```text
--- a WIP commit is blocked
pre-push: a WIP commit would be published, squash it first
error: failed to push some refs to '/lab/server.git'
exit 1
--- fix the history, push again
   4090e83..ce494d1  main -> main
--- line endings: one rule for everyone
warning: in the working copy of 'crlf.txt', CRLF will be replaced by LF the next time Git touches it
i/lf    w/crlf  attr/text=auto eol=lf 	crlf.txt
```

### Разбор

- Хук `pre-push` получает на стандартном вводе по строке на каждую отправляемую ссылку: локальная ссылка, её хеш, удалённая ссылка и хеш на сервере. `git log … --not --remotes` отбирает только коммиты, которых ещё нет ни в одной удалённой ветке.
- Для коммита `wip: half done` хук печатает причину в stderr и выходит с кодом 1: `push` отменён (`error: failed to push some refs`), в сервер ничего не ушло.
- После `commit --amend` с нормальным сообщением отправка проходит. Хук можно обойти (`git push --no-verify`), поэтому серьёзное правило дублируют проверкой на сервере или в CI ([трек CI/CD](../../../cicd/overview.ru.md)).
- `* text=auto eol=lf` просит Git хранить текстовые файлы с `LF`: `git ls-files --eol` показывает `i/lf` (в индексе `LF`) при `w/crlf` (в рабочей копии `CRLF`); Git предупреждает, что заменит окончания при следующем обращении.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| быстрая проверка перед коммитом (форматирование, секреты) | `pre-commit` | запуск полного набора тестов |
| единый формат сообщений | `commit-msg` | замечания в ревью |
| не публиковать черновые коммиты, прогон тестов перед отправкой | `pre-push` | `pre-commit` (слишком часто) |
| обязательная проверка для всех | CI и защита ветки на сервере | только локальный хук (обходится `--no-verify`) |
| хуки для всей команды | `core.hooksPath .githooks` или менеджер хуков | копирование в `.git/hooks` вручную |
| одинаковые окончания строк в смешанной команде | `.gitattributes` (`* text=auto`) | `core.autocrlf` у каждого отдельно |

Сравнение с аналогами: Локальные хуки — подсказка разработчику: они быстрые, но их можно обойти. Серверные проверки (серверные хуки, CI, правила ветки на GitHub и GitLab) обязательны для всех, но обратная связь медленнее. Практика: быстрые проверки — в `pre-commit`/`pre-push`, полные и обязательные — в CI ([трек CI/CD](../../../cicd/overview.ru.md)). Менеджеры хуков (pre-commit, Husky, Lefthook) упрощают распространение. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему хуки в `.git/hooks` не попадают к коллегам при `git clone`?
2. Что произойдёт, если хук `pre-commit` не имеет права на исполнение?
3. Почему проверка только в локальном хуке не гарантирует соблюдения правила?

<details>
<summary>Ответы</summary>

1. Папка `.git` — служебная и не входит в историю; поэтому общие хуки хранят в обычной папке репозитория и подключают `core.hooksPath`.
2. Git его пропустит: выведет подсказку `hook was ignored because it's not set as executable`, а коммит пройдёт без проверки. Нужен `chmod +x` и строка `#!`.
3. Хук можно обойти `--no-verify` или не установить: правило нужно продублировать проверкой на сервере или в CI.

</details>

## Ошибки новичка

- ❌ Хук не исполняемый или без `#!` → ✅ `chmod +x` и первая строка `#!/bin/sh`.
- ❌ Надеяться, что хук есть у всех → ✅ `core.hooksPath` и обязательная проверка в CI.
- ❌ Долгий хук на каждый коммит → ✅ быстрые проверки в `pre-commit`, тяжёлые в `pre-push`/CI.
- ❌ Печатать в stdout и считать, что пользователь увидит → ✅ причину отказа выводить в stderr.

## Итоги

- Хук — исполняемый файл с именем события; у `pre-*` ненулевой код выхода отменяет операцию, `post-*` ничего не отменяет.
- Причину отказа печатают в stderr и выходят с кодом 1.
- `.git/hooks` не клонируется: общие хуки лежат в репозитории, а `core.hooksPath` указывает на них.
- Хук без права на исполнение молча не срабатывает; Git лишь подсказывает.
- Локальные хуки обходятся: обязательные правила дублируют на сервере и в CI. `.gitattributes` настраивает окончания строк и бинарные файлы.

**Дальше:** как устроен сам Git — объекты, хеши и ссылки — в [модуле 11](../11-internals/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Удалённые репозитории](../03-remotes/basics.ru.md)

## Источники

- [Pro Git: Git Hooks](https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks)
- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
