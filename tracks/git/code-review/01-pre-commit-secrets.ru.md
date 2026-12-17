---
title: "01 · Хук pre-commit: ключи и большие файлы"
lang: ru
track: git
kind: code-review
doc: task
slug: 01-pre-commit-secrets
part: 1
tags: [code-review]
versions: "Git 2.4x, GNU bash 5 (Git Bash on Windows also works); every test uses a temporary repository and a local bare remote"
status: draft
updated: 2026-12-16
---


# 01 · Хук pre-commit: ключи и большие файлы 🟢

🌐 **Русский** · [English](01-pre-commit-secrets.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Хук `pre-commit` для общего репозитория. Он должен не пускать в коммит случайно добавленные секреты и тяжёлые файлы.

Требования:

- Проверяется то, что **попадёт в коммит** (проиндексированное содержимое), а не то, что лежит в рабочем каталоге.
- Если в добавленном или изменённом файле есть ключ AWS (`AKIA` и 16 заглавных букв или цифр), коммит отклоняется с кодом `1`, а в stderr названо имя файла.
- Файл больше 1 МБ (1048576 байт) тоже отклоняется.
- Имена файлов могут содержать пробелы; удалённые файлы и бинарные файлы не должны ломать хук.

## Код

`pre-commit`:

```bash
#!/bin/sh
for f in $(git diff --cached --name-only); do
  if grep -q 'AKIA[0-9A-Z]\{16\}' $f; then
    echo "secret in $f"
  fi
done
exit 0
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · важно · имена со пробелами и удалённые файлы**

`for f in $(…)` режет вывод по пробелам: файл `my file.txt` превращается в два слова `my` и `file.txt`, и проверка идёт по несуществующим файлам. К тому же `--name-only` перечисляет и удалённые файлы, для которых `grep` печатает `No such file`. Имена читают с `-z` в цикле `while read -d ''`, а удалённые отсекают фильтром `--diff-filter=ACM`.

**Комментарий к PR:** «Читай имена с `-z`, пропусти удалённые (`--diff-filter=ACM`)»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · блокер · проверяется рабочий файл, а не индекс**

`grep` читает файл с диска, а в коммит попадёт содержимое индекса. Если после `git add` убрать ключ из рабочего файла (или наоборот, добавить), хук ошибётся в обе стороны: пропустит секрет, уже лежащий в индексе, и обвинит чистый проиндексированный файл. Проиндексированный текст читают через `git show :путь` (или `git cat-file blob :путь`).

**Комментарий к PR:** «Блокер: читай индекс (`git show :$f`), не рабочий файл»

</details>

<details><summary>Проблема 3</summary>

**Строка 6 · важно · нет проверки размера файла**

Требование про 1 МБ не выполнено вовсе: хук не смотрит на размер. Тяжёлый файл навсегда остаётся в истории и раздувает каждый клон. Размер проиндексированного объекта даёт `git cat-file -s :путь`.

**Комментарий к PR:** «Добавь проверку размера (`git cat-file -s`)»

</details>

<details><summary>Проблема 4</summary>

**Строка 7 · блокер · хук ничего не блокирует: код выхода всегда `0`**

Хук только печатает `secret in …` и завершается кодом `0`, а `pre-commit` отменяет коммит лишь ненулевым кодом. Секрет спокойно попадает в историю, предупреждение теряется среди остального вывода `git commit`. Нужно запомнить, что что-то найдено, и закончить `exit 1`.

**Комментарий к PR:** «Блокер: хук должен завершаться `exit 1`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Строка `AKIA[0-9A-Z]\{16\}` в хуке похожа на утёкший ключ, но это шаблон поиска: скобки и квантор не дают ему совпасть с настоящим ключом, и сам хук коммитить можно. Ошибка не в шаблоне, а в том, где и как он применяется.

</details>

<details><summary>Замечания вне счёта</summary>

Хуки живут в `.git/hooks` и не попадают в репозиторий: на команде их раздают через `core.hooksPath` или инструмент вроде pre-commit. Локальный хук можно обойти `--no-verify`, поэтому ту же проверку ставят и в CI.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/pre-commit-secrets/pre-commit](code/fixed/pre-commit-secrets/pre-commit), [code/tests/pre-commit-secrets.bats](code/tests/pre-commit-secrets.bats).

```bash
cd tracks/git/code-review/code
bats tests/pre-commit-secrets.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Хуки и атрибуты](../modules/10-hooks-and-attributes/overview.ru.md)
- [Основы Git](../modules/01-basics/overview.ru.md)
- [Большие репозитории](../modules/13-large-repositories/overview.ru.md)
- [Подписи и безопасность](../modules/15-signing-and-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Git: githooks (pre-commit)](https://git-scm.com/docs/githooks#_pre_commit)
- [Git: git-diff (--cached, --diff-filter, -z)](https://git-scm.com/docs/git-diff)
- [Git: git-cat-file](https://git-scm.com/docs/git-cat-file)
- [Git: git-show (object names such as :path)](https://git-scm.com/docs/git-show)

</details>
