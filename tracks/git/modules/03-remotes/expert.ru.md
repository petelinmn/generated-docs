---
title: "Удалённые репозитории: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Удалённые репозитории: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/04-force-with-lease.sh`](code/examples/04-force-with-lease.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Обмен задаётся **refspec** — правилом `откуда:куда`:

```console
$ git config --get-all remote.origin.fetch
+refs/heads/*:refs/remotes/origin/*
```

Все ветки сервера складываются в `refs/remotes/origin/`; `+` разрешает неперемоточное обновление этих локальных копий. При `fetch` и `push` стороны сначала выясняют, какие объекты уже есть, и передают только недостающие в виде pack-файла. Транспорт — SSH, HTTPS или локальный путь.

`git push` без аргументов подчиняется `push.default`; значение по умолчанию `simple` — отправить текущую ветку в одноимённую ветку upstream.

## Справочник

### Remotes

| Команда | Действие |
|---|---|
| `git remote add имя url` | добавить |
| `git remote set-url имя url` | сменить адрес |
| `git remote show имя` | подробности и ветки |
| `git remote rename`, `remove` | переименовать, удалить |
| `git ls-remote имя` | ссылки на сервере без скачивания |

### fetch и pull

| Ключ | Действие |
|---|---|
| `--all` | все remotes |
| `--prune` | убрать устаревшие ссылки |
| `--tags` | все теги |
| `--depth 1`, `--unshallow` | неглубокая история и её восстановление |
| `--filter=blob:none` | частичный клон: содержимое по требованию |
| `pull --ff-only` | обновить, только если без расхождения |
| `pull --rebase --autostash` | спрятать правки, перенести коммиты, вернуть |

### push

| Ключ | Действие |
|---|---|
| `-u` | запомнить upstream |
| `--delete ветка` | удалить на сервере |
| `--follow-tags`, `--tags` | аннотированные теги; все теги |
| `--force-with-lease[=ref:хеш]` | переписать, если сервер не изменился |
| `--force-if-includes` | дополнительно: увиденное учтено |
| `--atomic` | все ссылки или ни одной |
| `--dry-run` | показать без отправки |

### Fork

Обычная схема вклада в чужой проект: `origin` — ваш fork, `upstream` — исходный репозиторий.

```bash
git remote add upstream https://example.com/original.git
git fetch upstream
git rebase upstream/main
```

## Подвохи

### fetch ослабляет force-with-lease

```console
$ # Bob pushed "Bob work"; Ann amended her last commit and has not fetched
$ git push --force-with-lease
To /lab/g/server.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/g/server.git'
$ git fetch -q
$ git push --force-with-lease
To /lab/g/server.git
 + 8788866...cf53819 main -> main (forced update)
$ git log --oneline -3 origin/main
cf53819 Rewritten
78d0c5b Two from Bob
bbc7f7c One
```

Фоновый `fetch` IDE даёт тот же эффект. Надёжнее указать ожидаемый хеш: `--force-with-lease=main:8788866`, или добавить `--force-if-includes`.

### pull без стратегии останавливается

```console
$ git pull
hint: You have divergent branches and need to specify how to reconcile them.
...
fatal: Need to specify how to reconcile divergent branches.
$ git pull --rebase
Rebasing (1/1)Successfully rebased and updated refs/heads/main.
$ git log --oneline --graph
* 3ce86ce Three from Ann
* 78d0c5b Two from Bob
* bbc7f7c One
$ git push
To /lab/g/server.git
   78d0c5b..3ce86ce  main -> main
```

### Теги не уезжают с push

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

`^{}` — коммит, на который указывает аннотированный тег.

### Удалённая ветка «живёт» локально

```console
$ # Bob deleted the branch on the server
$ git fetch
$ git branch -r
  origin/HEAD -> origin/main
  origin/feature
  origin/main
$ git fetch --prune
From /lab/g/server
 - [deleted]         (none)     -> origin/feature
$ git branch -vv
* feature a70a58c [origin/feature: gone] Feature
  main    3ce86ce [origin/main] Three from Ann
```

### clone --depth ломает историю

В неглубоком клоне нет старых коммитов: `merge-base` может не найтись. Частая причина странных ошибок в CI — конвейеры по умолчанию клонируют неглубоко.

## Компромиссы и альтернативы

| Выбор | Плюс | Минус |
|---|---|---|
| `pull --rebase` | линейная история | переписывает ваши коммиты |
| `pull --no-rebase` | ничего не переписывает | лишние коммиты слияния |
| `pull --ff-only` | без неожиданностей | при расхождении решать вручную |
| SSH | ключи, нет паролей | настройка ключей |
| HTTPS | проходит через прокси | токены и менеджер учётных данных |

## Вопросы с собеседований

**1. Чем fetch отличается от pull?**

<details><summary>Ответ</summary>

`fetch` только обновляет отслеживающие ссылки, `pull` затем объединяет их с текущей веткой.

</details>

**2. Что такое origin/main?**

<details><summary>Ответ</summary>

Локальная ссылка на то, где была `main` на сервере при последнем обмене.

</details>

**3. Почему push отклонён с fetch first?**

<details><summary>Ответ</summary>

Обновление не было бы перемоткой: на сервере есть коммиты, которых нет у вас.

</details>

**4. Чем force-with-lease лучше force и когда не спасает?**

<details><summary>Ответ</summary>

Проверяет, что сервер не изменился с вашего последнего взгляда. Не спасает после `fetch`, изменения из которого вы не включили.

</details>

**5. Как отменить уже отправленный коммит?**

<details><summary>Ответ</summary>

`git revert` и обычный `push`.

</details>

**6. Что такое bare-репозиторий?**

<details><summary>Ответ</summary>

Репозиторий без рабочего каталога; используется как общий сервер.

</details>

**7. Что такое refspec?**

<details><summary>Ответ</summary>

Правило соответствия ссылок источника и назначения, например `+refs/heads/*:refs/remotes/origin/*`.

</details>

**8. Подвох: тег создан, push прошёл, а в релизе его нет. Почему?**

<details><summary>Ответ</summary>

Теги отправляются отдельно: `git push origin v1.0` или `--follow-tags`.

</details>

**9. Как забрать чужую ветку себе?**

<details><summary>Ответ</summary>

`git fetch`, затем `git switch feature`: ветка создастся и будет отслеживать `origin/feature`.

</details>

**10. Зачем upstream при работе с fork?**

<details><summary>Ответ</summary>

Чтобы получать изменения исходного проекта, отправляя свои в собственную копию.

</details>

## Шпаргалка

```bash
git fetch --prune
git pull --rebase --autostash
git push -u origin HEAD
git push --force-with-lease --force-if-includes
git push --follow-tags
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [CI/CD: сборка и тесты](../../../cicd/modules/04-build-and-test/overview.ru.md)

## Источники

- [The Refspec](https://git-scm.com/book/en/v2/Git-Internals-The-Refspec)
- [git-config: push.default](https://git-scm.com/docs/git-config#Documentation/git-config.txt-pushdefault)
- [git-clone](https://git-scm.com/docs/git-clone)
