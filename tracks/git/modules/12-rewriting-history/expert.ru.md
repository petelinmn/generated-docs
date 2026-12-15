---
title: "Переписывание истории: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 12-rewriting-history
part: 3
tags: [git, filter-branch, filter-repo, force-with-lease, history-rewriting, secrets, range-diff]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Переписывание истории: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`filter-branch` обходит коммиты в топологическом порядке от старых к новым, для каждого применяет фильтры и создаёт новый коммит с новыми родителями (карта «старый → новый» хранится во временном каталоге `.git-rewrite`). После обхода ссылки из набора переставляются на новые коммиты, а старые значения записываются в `refs/original/`. Цена — один процесс оболочки на каждый коммит.

`filter-repo` читает историю потоком через `git fast-export`, меняет поток и пишет его в `git fast-import`, поэтому не запускает процесс на каждый коммит.

## Справочник

### Фильтры filter-branch

| Фильтр | Что делает | Скорость |
|---|---|---|
| `--env-filter` | меняет переменные автора и коммиттера | быстрый |
| `--msg-filter` | пропускает сообщение через команду | средняя |
| `--tree-filter` | распаковывает дерево, выполняет команду, фиксирует изменения | медленный |
| `--index-filter` | меняет индекс, дерево не распаковывается | быстрый |
| `--parent-filter` | меняет список родителей | быстрый |
| `--commit-filter` | заменяет `git commit-tree` | средняя |
| `--subdirectory-filter` | оставляет один каталог | быстрый |
| `--tag-name-filter` | переименовывает теги | средняя |

### Публикация и очистка

| Команда | Действие |
|---|---|
| `push --force` | перезаписывает ветку безусловно |
| `push --force-with-lease` | только если ветка на сервере не менялась с вашего последнего `fetch` |
| `push --force-with-lease=ref:хеш` | только если ветка равна хешу |
| `push --force-if-includes` | дополнительно проверяет, что вы интегрировали удалённый коммит |
| `reflog expire --expire=now --all` | забыть записи reflog |
| `gc --prune=now` | удалить недостижимые объекты немедленно |
| `range-diff A...B` | сравнить две версии серии |
| `replace` | подменить объект локально, без переписывания |
| `notes add` | пометка без смены хеша |

## Подвохи

### Старый секрет остаётся доступным

```console
$ git cat-file -t $SECRET_BLOB             # after filter-branch the blob is still in the repository
blob
$ git update-ref -d refs/original/refs/heads/main    # remove filter-branch's backup
$ git reflog expire --expire=now --all               # forget the reflog
$ git gc -q --prune=now                              # delete unreachable objects
$ git cat-file -t $SECRET_BLOB
fatal: git cat-file: could not get object info
```

До очистки `refs/original`, reflog и сборки мусора blob доступен по хешу. На сервере доступ может остаться через уже открытые запросы на слияние и кэши.

### `--force-with-lease` после `fetch`

```console
$ git commit -q --amend -m "one (amended)"           # in w1; meanwhile a colleague pushed "two"
$ git push --force-with-lease origin main
To /tmp/origin.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/tmp/origin.git'
$ git fetch -q                                       # this updates our idea of the remote...
$ git push --force-with-lease origin main            # ...so the lease no longer protects
To /tmp/origin.git
 + b814730...3150869 main -> main (forced update)
```

Фоновый `fetch` (например, в IDE) обновляет отслеживаемую ветку, и «аренда» перестаёт защищать. Явный хеш в `--force-with-lease=ветка:хеш` или `--force-if-includes` закрывают это.

### Переписанные коммиты создают дубликаты у коллег

Если коллега сделал `pull`, а его локальная ветка содержала старые коммиты, слияние вернёт и старые, и новые. Решение: `git rebase --onto` или `reset --hard origin/ветка` после сохранения своей работы.

### Заметки остаются у старых хешей

Заметки (`refs/notes`) при переписывании остаются привязаны к **старым** хешам, если не настроено копирование (`notes.rewriteRef`). Метаданные «теряются» молча.

### `--reset-author` меняет не только имя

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

По документации `--reset-author` берёт автора из текущей конфигурации и обновляет дату автора. В этих запусках даты зафиксированы переменными окружения, поэтому их изменение здесь не видно. Чтобы сохранить даты, не используйте `--reset-author`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| `revert` | безопасен для общей истории | секрет остаётся |
| `rebase` | просто для малых серий | много коммитов — медленно |
| `filter-branch` | встроен | медленный, легко ошибиться |
| `filter-repo` | быстрый, безопасные умолчания | отдельная установка |
| BFG Repo-Cleaner | простой для удаления файлов и строк | отдельный инструмент (Java), меньше гибкости |
| Новый репозиторий без истории | гарантированно чисто | потеря истории |

## Вопросы с собеседований

**1. Почему переписывание меняет хеши потомков?**

<details><summary>Ответ</summary>

Хеш коммита считается от его содержимого, включая хеши родителей. Изменение предка каскадом меняет всех потомков.

</details>

**2. Чем `--force-with-lease` лучше `--force`?**

<details><summary>Ответ</summary>

Он отклоняется, если ветка на сервере изменилась с момента вашего последнего `fetch`, и не затирает чужие коммиты.

</details>

**3. Когда `--force-with-lease` не защищает?**

<details><summary>Ответ</summary>

После `fetch`, который подтянул чужой коммит, а вы его не просмотрели: ваша «ожидаемая» ссылка уже обновлена. Помогает явный хеш или `--force-if-includes`.

</details>

**4. Как удалить файл из всей истории?**

<details><summary>Ответ</summary>

`git filter-repo --invert-paths --path файл` (или `filter-branch --index-filter 'git rm --cached --ignore-unmatch файл'`), затем принудительная отправка.

</details>

**5. Достаточно ли переписать историю после утечки пароля?**

<details><summary>Ответ</summary>

Нет. Пароль нужно отозвать: его могли скопировать, кэши и форки остаются.

</details>

**6. Что нужно сделать после `filter-branch`, чтобы объекты исчезли из `.git`?**

<details><summary>Ответ</summary>

Удалить `refs/original`, выполнить `reflog expire --expire=now --all` и `gc --prune=now`.

</details>

**7. Чем `--index-filter` лучше `--tree-filter`?**

<details><summary>Ответ</summary>

Не распаковывает дерево на диск, работает только с индексом, поэтому на порядки быстрее.

</details>

**8. Что делает `range-diff`?**

<details><summary>Ответ</summary>

Сопоставляет коммиты двух версий серии и показывает, как изменился каждый, включая сообщения и патчи.

</details>

**9. Почему Git рекомендует `filter-repo`, а не `filter-branch`?**

<details><summary>Ответ</summary>

`filter-branch` медленный (процесс на коммит), имеет неочевидные подвохи и может испортить историю; `filter-repo` быстрее и безопаснее по умолчанию.

</details>

**10. Как добавить комментарий к коммиту, не меняя хеш?**

<details><summary>Ответ</summary>

`git notes add`. Заметка хранится отдельно, в `refs/notes/commits`.

</details>

**11. Подвох: коллега после вашего `force push` делает `git pull`. Что будет?**

<details><summary>Ответ</summary>

Слияние старой и новой версий: в ветке появятся дубликаты коммитов и, возможно, вернётся удалённое. Правильно — `fetch` и `rebase --onto` либо `reset`.

</details>

**12. Что такое `git replace`?**

<details><summary>Ответ</summary>

Локальная подмена одного объекта другим при чтении, без переписывания истории; по умолчанию не отправляется.

</details>

## Шпаргалка

```bash
git filter-branch --index-filter 'git rm --cached --ignore-unmatch -q ФАЙЛ' -- --all
git update-ref -d refs/original/refs/heads/main
git reflog expire --expire=now --all && git gc --prune=now
git push --force-with-lease=main:<хеш> origin main
git range-diff old...HEAD
git rebase -q --root --exec 'git commit --amend --no-edit --reset-author -q'
git notes add -m "text" HEAD
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Rebase](../06-rebase/expert.ru.md)

## Источники

- [git-filter-branch](https://git-scm.com/docs/git-filter-branch)
- [git-push](https://git-scm.com/docs/git-push)
- [git-notes](https://git-scm.com/docs/git-notes)
- [git-replace](https://git-scm.com/docs/git-replace)
