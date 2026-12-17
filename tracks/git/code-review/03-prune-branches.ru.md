---
title: "03 · Очистка слитых веток"
lang: ru
track: git
kind: code-review
doc: task
slug: 03-prune-branches
part: 3
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# 03 · Очистка слитых веток 🔴

🌐 **Русский** · [English](03-prune-branches.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Скрипт `prune_branches.sh [--dry-run]` убирает ветки, уже влитые в `main`: локальные и их копии на `origin`.

Требования:

- Удаляются только ветки, **влитые в `main`**, независимо от того, на какой ветке стоишь.
- Никогда не удаляются `main`, `develop` и текущая ветка.
- Ветку удаляют безопасным способом: ненулевой код, если в ней есть что-то невлитое.
- Если ветка есть на `origin`, она удаляется и там.
- С `--dry-run` скрипт только печатает `would delete <ветка>` и ничего не меняет, ни локально, ни на сервере.

## Код

`prune_branches.sh`:

```bash
#!/bin/bash
for b in $(git branch --merged | grep -v main); do
  echo "deleting $b"
  if [ "$1" != "--dry-run" ]; then
    git branch -D $b
  fi
  git push origin --delete $b
done
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · блокер · `--merged` без аргумента считает от текущей ветки**

Без аргумента `git branch --merged` показывает ветки, влитые в `HEAD`, а не в `main`. Запущенный на ветке `child` скрипт удалит `base`, из которой `child` выросла, хотя в `main` она не влита; требование говорит именно о `main`. Нужно `git branch --merged main`.

**Комментарий к PR:** «Блокер: нужно `git branch --merged main`»

</details>

<details><summary>Проблема 2</summary>

**Строка 2 · важно · фильтр по подстроке и разбор вывода `git branch`**

`grep -v main` убирает любую строку, где встречается `main`: ветка `maintenance-fix` никогда не очистится, а `develop` не защищён вовсе и будет удалён. Кроме того, у текущей ветки в выводе стоит `* `, и `$(…)` без кавычек превращает `*` в список файлов каталога: скрипт пробует удалить ветки с именами `README.md` и `f.txt`. Выводят имена через `--format='%(refname:short)'` и сравнивают целиком со списком защищённых.

**Комментарий к PR:** «Сравнивай имена целиком; защити `main`, `develop` и текущую»

</details>

<details><summary>Проблема 3</summary>

**Строка 5 · важно · принудительное удаление `-D`**

`-D` удаляет ветку, даже если в ней есть невлитые коммиты. Если выбор веток окажется неверным (как выше), страховки не останется. `-d` откажется удалять невлитую ветку и вернёт ошибку, это и нужно по требованию.

**Комментарий к PR:** «Используй `git branch -d`»

</details>

<details><summary>Проблема 4</summary>

**Строка 7 · блокер · удаление на сервере выполняется и при `--dry-run`**

Проверка `--dry-run` стоит только вокруг локального удаления, а `git push origin --delete` выполняется всегда: «пробный» запуск сносит ветки на сервере, откуда их никто не вернёт, кроме тех, у кого они остались локально. К тому же команда выполняется и для веток, которых на `origin` нет, и падает. Ветку сначала ищут через `git ls-remote --exit-code --heads origin <ветка>`, а весь блок удаления пропускают при `--dry-run`.

**Комментарий к PR:** «Блокер: при `--dry-run` ничего не удаляй, и на сервере тоже»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Переменная `$b` без кавычек обычно подозрительна, но здесь это не ошибка: имя ветки в Git не может содержать пробелов и символов подстановки (`*`, `?`, `[`), так что слов не получится больше одного. Ошибка в том, как список веток получен, а не в самом `$b`.

</details>

<details><summary>Замечания вне счёта</summary>

Прежде чем удалять ветку на сервере, убедись, что нет открытых PR на неё, а ветки со слиянием «через сквош» команда `--merged` не видит: у них другие коммиты. Для таких случаев сравнивают по PR или используют `git cherry`.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/prune-branches/prune_branches.sh](code/fixed/prune-branches/prune_branches.sh), [code/tests/prune-branches.bats](code/tests/prune-branches.bats).

```bash
cd tracks/git/code-review/code
bats tests/prune-branches.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Ветки и слияния](../modules/02-branching-and-merging/overview.ru.md)
- [Удалённые репозитории](../modules/03-remotes/overview.ru.md)
- [Процессы работы](../modules/08-workflows/overview.ru.md)
- [Восстановление и bisect](../modules/09-recovery-and-bisect/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Git: git-branch (--merged, -d, -D, --format)](https://git-scm.com/docs/git-branch)
- [Git: git-push (--delete)](https://git-scm.com/docs/git-push)
- [Git: git-ls-remote](https://git-scm.com/docs/git-ls-remote)
- [Git: git-check-ref-format (what a branch name can contain)](https://git-scm.com/docs/git-check-ref-format)

</details>
