---
title: "Ветки и слияния: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Ветки и слияния: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/)

**Код:** [`examples/04-squash-and-detached.sh`](code/examples/04-squash-and-detached.sh). Скрипты создают всё во временной папке и убирают за собой, поэтому пути в них могут отличаться от путей в тексте; поведение и вывод те же.

## Под капотом

Слияние ищет **merge base** — лучшего общего предка (`git merge-base main feature`) — и сравнивает три версии каждого файла:

| Предок | Наша | Их | Результат |
|---|---|---|---|
| A | A | B | B |
| A | B | A | B |
| A | B | B | B |
| A | B | C | конфликт, если правки затрагивают одно место |

Стратегия по умолчанию — `ort`. Во время конфликта индекс хранит три версии файла под номерами 1 (предок), 2 (наша), 3 (их):

```console
$ git ls-files -u
100644 745c332df39f590c3e3197e8fa200e71ce7a328a 1	app.cfg
100644 b85f84dc5a6d7f509060af0d70a722e6e87d7391 2	app.cfg
100644 a43c58f1e807da61b36f5506a941cc39750b8053 3	app.cfg
```

`git add` заменяет эти три записи одной — так Git узнаёт, что конфликт разрешён.

## Справочник

### Ветки

| Команда | Действие |
|---|---|
| `git branch -vv` | ветки с отслеживаемыми и отставанием |
| `git branch -a`, `-r` | все; только удалённые |
| `git branch -m старое новое` | переименовать |
| `git branch --contains <хеш>` | ветки, где есть коммит |
| `git branch --merged`, `--no-merged` | слитые и нет |
| `git switch -` | на предыдущую ветку |
| `git switch --orphan имя` | ветка без истории |

### Слияние

| Ключ | Действие |
|---|---|
| `--ff`, `--no-ff`, `--ff-only` | политика перемотки |
| `--squash` | изменения без коммита слияния |
| `--no-commit` | остановиться перед коммитом |
| `-X ours`, `-X theirs` | в конфликтных местах взять одну сторону |
| `-s ours` | записать слияние, не принимая ничего из другой ветки |
| `--abort`, `--continue` | отменить; продолжить |

### При конфликте

| Команда | Действие |
|---|---|
| `git checkout --ours файл`, `--theirs` | взять версию целиком |
| `git diff` | только конфликтующие места |
| `git log --merge -p` | коммиты обеих сторон, затронувшие конфликт |
| `git mergetool` | внешний инструмент |
| `git config rerere.enabled true` | запоминать разрешения и применять повторно |

## Подвохи

### «ours» и «theirs»

При `merge` «ours» — текущая ветка. При `rebase` коммиты переносятся поверх другой ветки, и «ours» — это она, а «theirs» — ваши коммиты.

### -X ours и -s ours — разные вещи

`-X ours` выбирает нашу сторону только в конфликтных местах и берёт остальные изменения. `-s ours` игнорирует другую ветку целиком, но помечает её слитой.

### После squash ветка «не слита»

```console
$ git merge --squash f3 && git status --short
Automatic merge went well; stopped before committing as requested
Squash commit -- not updating HEAD
A  three.txt
$ git commit -qm "Squash three"
$ git branch -d f3
error: the branch 'f3' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D f3'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
$ git cat-file -p HEAD | grep -c ^parent
1
```

### Коммит в detached HEAD

```console
$ git switch --detach HEAD~1
HEAD is now at ebf8c46 Use red
$ echo exp > exp.txt; git add .; git commit -qm "Experiment"
$ git switch main
Warning: you are leaving 1 commit behind, not connected to
any of your branches:

  6565e5e Experiment

If you want to keep it by creating a new branch, this may be a good time
to do so with:

 git branch <new-branch-name> 6565e5e

Switched to branch 'main'
```

### Слияние без конфликта, но с ошибкой

Одна ветка переименовала функцию, другая добавила вызов старого имени в другом файле. Git сольёт без замечаний, сборка упадёт. Защита — тесты на результате слияния.

## Компромиссы и альтернативы

| Способ | История | Цена |
|---|---|---|
| merge commit | правдивая, видно ветки | запутанный граф |
| squash | один коммит на задачу | теряются промежуточные шаги |
| rebase и fast-forward | линейная | переписывает хеши |

## Вопросы с собеседований

**1. Почему ветки в Git дешёвые?**

<details><summary>Ответ</summary>

Это файл с хешем: ничего не копируется.

</details>

**2. Что такое fast-forward?**

<details><summary>Ответ</summary>

Передвижение указателя вперёд, когда целевой коммит — потомок текущего; новый коммит не нужен.

</details>

**3. Что такое трёхстороннее слияние?**

<details><summary>Ответ</summary>

Сравнение обеих сторон с общим предком: по нему видно, кто что изменил.

</details>

**4. Как понять, что изменила каждая сторона при конфликте?**

<details><summary>Ответ</summary>

Включить `merge.conflictStyle=zdiff3` или посмотреть `git log --merge -p`.

</details>

**5. Как отменить начатое слияние и уже завершённое?**

<details><summary>Ответ</summary>

Начатое — `merge --abort`. Неопубликованное — `reset --hard ORIG_HEAD`. Опубликованное — `revert -m 1 <коммит>`.

</details>

**6. Подвох: после revert коммита слияния ветку сливают снова — а изменений нет. Почему?**

<details><summary>Ответ</summary>

Git считает старые коммиты ветки уже влитыми. Нужно отменить сам revert или переписать коммиты ветки.

</details>

**7. Что такое detached HEAD?**

<details><summary>Ответ</summary>

`HEAD` указывает на коммит, а не на ветку; новые коммиты никуда не закреплены.

</details>

**8. Чем -X theirs опасен?**

<details><summary>Ответ</summary>

Молча выбрасывает ваши изменения во всех конфликтных местах.

</details>

**9. Что делает rerere?**

<details><summary>Ответ</summary>

Записывает, как был разрешён конфликт, и повторяет это при следующей такой же коллизии.

</details>

**10. Почему git branch -d может отказаться удалять ветку?**

<details><summary>Ответ</summary>

Её коммиты недостижимы из upstream или `HEAD`: удаление может их потерять.

</details>

## Шпаргалка

```bash
git switch -c feature
git merge --no-ff feature
git merge --abort
git log --oneline --graph --all
git branch --merged
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Удалённые репозитории](../03-remotes/expert.ru.md)

## Источники

- [git-merge: how conflicts are presented](https://git-scm.com/docs/git-merge#_how_conflicts_are_presented)
- [merge-strategies](https://git-scm.com/docs/merge-strategies)
- [git-rerere](https://git-scm.com/docs/git-rerere)
- [git-rebase](https://git-scm.com/docs/git-rebase)
