---
title: "Процессы работы: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Процессы работы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Сравнение процессов

| | Trunk-based | GitHub flow | Git flow |
|---|---|---|---|
| Основные ветки | `main` | `main` | `main` + `develop` |
| Срок ветки | часы–дни | дни | дни–недели |
| Релиз | с `main`, часто | с `main` после слияния | через `release/*` |
| Исправление выпущенного | новый релиз | новый релиз | `hotfix/*`, перенос в обе ветки |
| Незаконченное в `main` | под флагом | не сливают | `develop` принимает |
| Сложность | низкая | низкая | высокая |

**Trunk-based** требует автоматических проверок и фичефлагов: сломанный коммит в `main` виден всем сразу. **Git flow** снижает риск ценой долгоживущих веток и конфликтов между ними; для непрерывной выкладки его считают избыточным.

## Под капотом: способы слияния и история

- **Merge commit** создаёт коммит с двумя родителями; `git log --first-parent` показывает «основную» линию, где каждое слияние — одна запись.
- **Squash** создаёт обычный коммит без связи с веткой: по графу нельзя узнать, что она была слита, поэтому `branch --merged` и `git cherry` её не распознают.
- **Rebase + ff** сохраняет каждый коммит ветки, но с новыми хешами; ссылки на старые хеши (в комментариях, трекере) перестают совпадать.

`cherry-pick` создаёт **новый** коммит с тем же патчем и другим родителем (новый хеш). `git cherry` и `git log --cherry-pick --left-right` сравнивают по идентификатору патча (`git patch-id`), поэтому находят такие копии.

## Справочник

### cherry-pick

| Ключ | Действие |
|---|---|
| `-x` | дописать «(cherry picked from commit …)» |
| `-n`, `--no-commit` | применить, не коммитить |
| `-m n` | родитель для коммита слияния |
| `-e` | править сообщение |
| `--continue`, `--skip`, `--abort`, `--quit` | управление остановленным процессом |
| `-s`, `-S` | `Signed-off-by`; подпись |
| `--allow-empty`, `--keep-redundant-commits` | сохранять пустые коммиты |

### merge: способы

| Ключ | Действие |
|---|---|
| `--ff` (по умолчанию) | перемотка, если возможна |
| `--no-ff` | всегда коммит слияния |
| `--ff-only` | только перемотка, иначе ошибка |
| `--squash` | подготовить изменения без коммита и без связи |
| `-s ours`, `-X ours/theirs` | стратегия и её опции при конфликтах |

### Теги и версии

| Команда | Действие |
|---|---|
| `git tag -a v1.0 -m …` | аннотированный тег |
| `git tag -s` | подписанный |
| `git describe [--tags] [--always] [--dirty]` | версия по истории |
| `git tag --contains <коммит>`, `git branch --contains` | где есть коммит |
| `git tag -l 'v1.*' --sort=-version:refname` | список по номеру версии |
| `git push --follow-tags`, `git push origin <тег>` | отправка |

## Подвохи

### Ветка после squash «не слита»

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

### Перенос вместо слияния порождает дубли

Если исправление скопировано `cherry-pick` в релизную ветку, а потом ветки сливаются, Git видит два разных коммита с одинаковым изменением. Обычно это безобидно (изменения совпадут и слияние пройдёт), но при последующих правках в этих же строках возможны ложные конфликты.

### describe без аннотированных тегов

`git describe` по умолчанию видит только аннотированные теги; для лёгких нужен `--tags`, а без подходящих тегов команда падает — для запасного значения используйте `--always`.

### Теги не уезжают сами

```console
$ git tag -a v1.1 -m "Release 1.1"
$ git describe
v1.1
$ git commit -m "After"
$ git describe                        # tag, commits since, g + short hash
v1.1-1-g448c7f3
$ git tag --contains HEAD~1
v1.1
$ git tag -l "v1.*" --sort=-version:refname
v1.1
v1.0
```

### Merge-коммиты и `-m`

`git cherry-pick` и `git revert` коммита слияния требуют `-m n`, иначе ошибка: Git не знает, относительно какого родителя считать изменение.

## Компромиссы и альтернативы

| Выбор | Плюс | Минус |
|---|---|---|
| Merge commit | вся история и граница ветки | шум, нелинейный граф |
| Squash | чистая история на `main` | теряются мелкие коммиты, ветка «не слита» |
| Rebase | линейная история с коммитами | переписывает хеши |
| Длинные релизные ветки | поддержка версий | перенос исправлений вручную |
| Фичефлаги | интеграция без выкладки | сложность кода, долг по удалению флагов |

## Вопросы с собеседований

**1. Чем trunk-based отличается от Git flow?**

<details><summary>Ответ</summary>

В trunk-based одна основная ветка и короткие ветки задач, релиз идёт с неё, незаконченное прячут за флагами. Git flow использует `develop`, `release/*`, `hotfix/*` и долгоживущие ветки.

</details>

**2. Чем отличается squash-merge от обычного?**

<details><summary>Ответ</summary>

Squash создаёт один обычный коммит без связи с веткой; обычное слияние создаёт коммит с двумя родителями и сохраняет все коммиты ветки.

</details>

**3. Почему `git branch -d` отказывается удалять ветку после squash-слияния?**

<details><summary>Ответ</summary>

Её коммиты не достижимы из `main`, Git не видит ветку слитой; нужен `-D`.

</details>

**4. Что делает `cherry-pick -x`?**

<details><summary>Ответ</summary>

Копирует коммит и дописывает в сообщение хеш оригинала.

</details>

**5. Как перенести исправление из `main` в релизную ветку?**

<details><summary>Ответ</summary>

`git switch release/X; git cherry-pick -x <хеш>`; исправление сначала делают в `main`.

</details>

**6. Как узнать, какие коммиты `main` ещё не попали в релизную ветку?**

<details><summary>Ответ</summary>

`git cherry -v release/X main`: `+` — нет в ветке, `-` — эквивалентный патч уже есть.

</details>

**7. Что показывает `git describe`?**

<details><summary>Ответ</summary>

Ближайший достижимый аннотированный тег, число коммитов после него и короткий хеш: `v1.1-1-g448c7f3`.

</details>

**8. Зачем `--no-ff`?**

<details><summary>Ответ</summary>

Сохранить коммит слияния, чтобы граф показывал существование ветки, и чтобы можно было откатить всё слияние одним `revert -m 1`.

</details>

**9. Подвох: `git tag v1` создал тег, но `git describe` его не видит. Почему?**

<details><summary>Ответ</summary>

Тег лёгкий, а `describe` по умолчанию ищет аннотированные. Используйте `-a` или `--tags`.

</details>

**10. Что такое fork и pull request?**

<details><summary>Ответ</summary>

Fork — своя копия чужого репозитория на хостинге; pull request — предложение слить ветку в исходный проект, с ревью и проверками.

</details>

**11. Когда `merge --ff-only` полезен?**

<details><summary>Ответ</summary>

Когда нужно гарантированно не создавать коммит слияния: команда упадёт, если перемотка невозможна.

</details>

**12. Как передать коммит без общего сервера?**

<details><summary>Ответ</summary>

`git format-patch` и `git am` (или `git bundle`).

</details>

## Шпаргалка

```bash
git switch -c feature/x
git push -u origin feature/x
git merge --no-ff | --squash | --ff-only
git cherry-pick -x <хеш>
git cherry -v release/1.0 main
git tag -a v1.1 -m "Release 1.1" && git push --follow-tags
git describe --tags --always
git format-patch -1 HEAD && git am *.patch
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/expert.ru.md)

## Источники

- [git-merge: merge strategies](https://git-scm.com/docs/git-merge)
- [git-cherry](https://git-scm.com/docs/git-cherry)
- [git-patch-id](https://git-scm.com/docs/git-patch-id)
- [Pro Git: Maintaining a Project](https://git-scm.com/book/en/v2/Distributed-Git-Maintaining-a-Project)
