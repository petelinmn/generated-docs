---
title: "Переписывание истории: базовая теория"
lang: ru
track: git
kind: module
doc: basics
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Переписывание истории: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

## О чём этот модуль

[Модуль 11](../11-internals/basics.ru.md) показал, что коммиты неизменны и их хеши зависят от содержимого и родителей. Значит, «исправить старый коммит» — это создать новую цепочку. Иногда это необходимо: случайно закоммичен секрет, неверный автор, огромный файл. К концу модуля читатель умеет:

- объяснить, что значит «переписать историю» и почему меняются хеши потомков;
- пользоваться `git filter-branch` и знать, почему лучше `git filter-repo`;
- исправлять автора в небольшой серии коммитов через `rebase --exec`;
- оставлять комментарий к коммиту без переписывания (`git notes`).

## Модель: копирование цепочки с правкой

История — цепочка коммитов, где каждый хранит хеш родителя. Изменить коммит нельзя, можно **построить копию цепочки** с исправлением: правится нужный коммит, а все его потомки пересоздаются с новыми родителями, и их хеши меняются. Старая цепочка остаётся в базе, пока ветка на неё не ссылается и сборка мусора не удалит её. Поэтому после переписывания «чужие» копии продолжают жить у коллег, а копия на сервере расходится с новой. Это действие уместно только пока история не опубликована, либо по договорённости со всей командой.

```mermaid
flowchart LR
  A["A"] --> B["B"]
  B --> C["C (old)"]
  C --> D["D (old)"]
  B --> C2["C' (fixed)"]
  C2 --> D2["D'"]
  M["branch main"] -.->|"moved"| D2
```

## Что значит «переписать»

Коммит нельзя изменить, можно создать похожий. Когда вы меняете старый коммит, у него появляется новый хеш, а у каждого потомка — тоже, потому что потомок хранит хеш родителя. Старые коммиты никуда не деваются: на них просто больше не указывает ветка.

```mermaid
flowchart LR
    A[A] --> B[B]
    B --> C[C старый]
    B --> C2[C' новый]
    C2 --> D2[D']
    C --> D[D старый]
```

## filter-branch

`git filter-branch` применяет фильтры ко всем коммитам заданных ссылок (`-- --all` — ко всем).

```console
$ git log --oneline
fff7922 update app
771e3e2 add config
b44a0d7 add app
$ git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q secret.env' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --oneline                  # the commits after the change got new hashes
4f1e3b1 update app
4534b1e add config
b44a0d7 add app
$ git ls-tree -r HEAD --name-only
app.txt
$ git for-each-ref --format='%(refname)'     # a backup of the old branch remains
refs/heads/main
refs/original/refs/heads/main
$ git log --oneline refs/original/refs/heads/main
fff7922 update app
771e3e2 add config
b44a0d7 add app
```

- `--index-filter` меняет индекс каждого коммита без распаковки дерева на диск — быстрее, чем `--tree-filter`.
- Коммит `add app` остался прежним (`b44a0d7`): он не затронут. Следующие получили новые хеши.
- Старая ветка сохранена в `refs/original/…` как страховка.

Фильтры для сообщений и авторов:

```console
$ git filter-branch -f --msg-filter 'sed s/app/application/' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format=%s
update application
add config
add application
$ git filter-branch -f --env-filter 'GIT_AUTHOR_EMAIL=new@example.com; GIT_COMMITTER_EMAIL=new@example.com' -- --all 2>&1 | tail -1
Ref 'refs/heads/main' was rewritten
$ git log --format='%an <%ae>'
Ann <new@example.com>
Ann <new@example.com>
Ann <new@example.com>
```

> Git сам предупреждает, что `filter-branch` медленный и опасный, и рекомендует `git filter-repo`. Подробнее — в продвинутой теории.

## Исправить автора в нескольких коммитах

Для небольшой серии проще `rebase`:

```console
$ git log --format='%s %ae'
c3 wrong@example.com
c2 wrong@example.com
c1 wrong@example.com
$ git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
$ git log --format='%s %ae'
c3 ann@example.com
c2 ann@example.com
c1 ann@example.com
```

`--root` переписывает и первый коммит, `--exec` выполняет команду после каждого коммита, `--reset-author` берёт автора из текущей конфигурации.

## Не переписывать, а пометить

Если нужно лишь прикрепить комментарий, хеш можно не менять:

```console
$ git notes add -m "reviewed" HEAD                   # a note is stored outside the commit: its hash is unchanged
$ git log -1 --format='%h %N'
2f698a6 reviewed
```

Заметки лежат в `refs/notes/commits`, а не в самом коммите. Они не отправляются автоматически (ссылку нужно отправить отдельно).

## Сценарий: убрать утёкший пароль из всей истории

В коммит попали файл `secret.env` и пароль прямо в коде. Удалить файл новым коммитом мало: пароль остаётся в старых версиях. Нужно переписать историю. Для этого Git рекомендует отдельный инструмент `git filter-repo` (устанавливается отдельно, например `pip install git-filter-repo`); он быстрее и безопаснее `filter-branch`. Он работает только на свежем клоне, чтобы исходный репозиторий не пострадал.

```bash
git init -q origin_repo && cd origin_repo
echo "print('shop')" > app.py
git add . && git commit -qm "Add app"
echo "DB_PASSWORD=hunter2" > secret.env
echo "db = connect(password='hunter2')" >> app.py
git add . && git commit -qm "Add database access"
echo "print('v2')" >> app.py
git commit -qam "Update app"
cd ..
echo "--- the secret is in history, not only in the last commit"
git -C origin_repo log --oneline -S"hunter2"
echo "--- rewrite a fresh clone (filter-repo refuses to run in a used repository)"
git clone -q origin_repo clean 2>/dev/null && cd clean
printf 'hunter2==>***REMOVED***\n' > ../replacements.txt
git filter-repo --quiet --invert-paths --path secret.env --replace-text ../replacements.txt
git log --oneline
echo "--- the secret is gone from every commit and every object reachable from a branch"
git log --all -S"hunter2" --oneline | wc -l
git grep -n "REMOVED" HEAD -- app.py
git remote | wc -l
git show --stat --format=%s HEAD~1 | head -3
```

```text
--- the secret is in history, not only in the last commit
e2ab15b Add database access
--- rewrite a fresh clone (filter-repo refuses to run in a used repository)
NOTICE: Removing 'origin' remote; see 'Why is my origin removed?'
        in the manual if you want to push back there.
        (was /lab/origin_repo)
New history written in 0.47 seconds; now repacking/cleaning...
Completely finished after 1.01 seconds.
71092e1 Update app
00b6ae8 Add database access
c9d75ea Add app
--- the secret is gone from every commit and every object reachable from a branch
0
HEAD:app.py:2:db = connect(password='***REMOVED***')
0
Add database access

 app.py | 1 +
```

### Разбор

- До очистки `git log -S"hunter2"` находит коммит `Add database access`: пароль есть в истории, хотя последний коммит его уже не меняет.
- `--invert-paths --path secret.env` убирает файл из всех коммитов, `--replace-text` заменяет строку в содержимом остальных файлов. Все коммиты после первой правки получили новые хеши: сообщения те же, содержимое другое ([модуль 11](../11-internals/basics.ru.md)).
- После очистки `git log --all -S"hunter2"` пуст (`0`), а в `app.py` стоит `***REMOVED***`. Инструмент сам удалил ссылку `origin` (`git remote` ничего не выводит), чтобы случайно не отправить результат поверх общего репозитория: сначала договариваются с командой, затем отправляют `git push --force-with-lease` ([модуль 03](../03-remotes/basics.ru.md)).
- Переписать историю — половина дела. Пароль уже мог быть скопирован, поэтому его **обязательно меняют** на сервисе-источнике; у коллег и на хостинге остаются старые копии и кеши.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| исправить автора в 2–3 последних локальных коммитах | `rebase --exec` с `--reset-author` | `filter-branch` |
| убрать утёкший файл или секрет из всей истории | `git filter-repo` на свежем клоне, затем смена секрета | новый коммит с удалением |
| убрать огромный случайно закоммиченный файл | `git filter-repo --strip-blobs-bigger-than` | `filter-branch` (медленный) |
| оставить пометку к коммиту (ревью, тикет) | `git notes` | переписывание (хеш изменится) |
| история уже опубликована и скачана коллегами | не переписывать; `revert` | `push --force` без договорённости |

Сравнение с аналогами: `filter-branch` встроен в Git, но Git сам предупреждает: он медленный и легко приводит к ошибкам. Рекомендуемая замена — `git filter-repo` (отдельный инструмент; быстрый, безопаснее по умолчанию). `BFG Repo-Cleaner` — ещё один вариант для типичных задач (удаление файлов и секретов). Для небольшой серии достаточно `rebase`. В [модуле 15](../15-signing-and-security/basics.ru.md) — про секреты и подписи, а после переписывания подписи коммитов теряются. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Почему после `filter-repo` у коммитов, следующих за изменённым, другие хеши?
2. Достаточно ли удалить файл с паролем новым коммитом? Что делать после переписывания истории?
3. Когда вместо переписывания достаточно `git notes`?

<details>
<summary>Ответы</summary>

1. Хеш коммита включает хеш родителя; изменённый родитель получил новый хеш, поэтому потомки пересоздаются с новыми хешами.
2. Нет: пароль остаётся в старых коммитах. Нужно переписать историю, сообщить команде, отправить результат и обязательно сменить пароль: старые копии могли разойтись.
3. Когда нужно лишь добавить пометку (например, «проверено»): заметка хранится отдельно, и хеш коммита не меняется; на сервер её отправляют отдельно.

</details>

## Ошибки новичка

- ❌ Переписать общую ветку и отправить `--force` → ✅ договориться с командой, использовать `--force-with-lease`.
- ❌ Считать, что секрет исчез после `filter-branch` → ✅ он остаётся в `refs/original`, reflog и объектах (см. продвинутую теорию).
- ❌ Запускать `filter-branch` в единственной копии репозитория → ✅ сначала сделайте клон или резервную копию.

## Итоги

- Коммит неизменен: «переписать» значит построить новую цепочку с новыми хешами у потомков.
- Для небольшой серии — `rebase --exec`; для всей истории — `git filter-repo` на свежем клоне, а не `filter-branch`.
- Удаление секрета из истории не отменяет его утечки: секрет нужно сменить.
- Переписанную опубликованную историю отправляют только по договорённости, с `--force-with-lease`.
- `git notes` добавляет пометку без изменения хеша.

**Дальше:** как работать с огромными репозиториями — поверхностные клоны и sparse-checkout — в [модуле 13](../13-large-repositories/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [06 · Rebase](../06-rebase/basics.ru.md)

## Источники

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-rebase](https://git-scm.com/docs/git-rebase)
- [git-notes](https://git-scm.com/docs/git-notes)
- [Pro Git: Rewriting History](https://git-scm.com/book/en/v2/Git-Tools-Rewriting-History)
