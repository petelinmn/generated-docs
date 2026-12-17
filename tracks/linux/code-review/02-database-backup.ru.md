---
title: "02 · Скрипт резервного копирования базы"
lang: ru
track: linux
kind: code-review
doc: task
slug: 02-database-backup
part: 2
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 02 · Скрипт резервного копирования базы 🟡

🌐 **Русский** · [English](02-database-backup.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Ночной cron-скрипт `backup_db.sh DB_NAME DEST_DIR`: делает дамп MySQL, сжимает и кладёт в каталог копий; копии старше 14 дней удаляются. Пароль берётся из переменной окружения `DB_PASSWORD`.

Требования:

- Если дамп не удался, скрипт завершается с ошибкой, **не** создаёт файл, похожий на копию, и **не** удаляет старые копии.
- Незавершённая копия не должна выглядеть как готовая.
- Пароль не виден другим пользователям сервера в списке процессов.
- Каталог назначения может содержать пробелы.

## Код

`backup_db.sh`:

```bash
#!/bin/bash
# Usage: backup_db.sh DB_NAME DEST_DIR   (DB_PASSWORD comes from the environment)
DB=$1
DEST=$2
STAMP=$(date +%Y-%m-%d)

mysqldump -u backup -p"$DB_PASSWORD" "$DB" | gzip > $DEST/$DB-$STAMP.sql.gz
echo "backup done: $DEST/$DB-$STAMP.sql.gz"

find $DEST -name '*.sql.gz' -mtime +14 -delete
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · блокер · сбой `mysqldump` в конвейере остаётся незамеченным**

Статус конвейера — это статус **последней** команды, то есть `gzip`, который успешно сжал то, что получил (пусть даже пустоту). Скрипт печатает `backup done`, возвращает 0, и следом `find ... -delete` удаляет старые копии: через две недели таких ночей у вас не остаётся ни одной рабочей копии, а мониторинг cron зелёный. Нужны `set -o pipefail` (статус конвейера — первая неудавшаяся команда) и `set -e`.

**Комментарий к PR:** «Блокер: `set -euo pipefail`»

</details>

<details><summary>Проблема 2</summary>

**Строка 7 · важно · пароль в аргументах процесса**

Аргументы командной строки видны любому пользователю сервера: `ps aux` или `/proc/<pid>/cmdline` покажут `-ps3cret`. Требование — пароль не виден. Передают через переменную окружения `MYSQL_PWD` для одной команды (`MYSQL_PWD=$DB_PASSWORD mysqldump ...`; окружение процесса читает только его владелец и root) или через файл `--defaults-extra-file` с правами `600`.

**Комментарий к PR:** «Не передавай пароль аргументом»

</details>

<details><summary>Проблема 3</summary>

**Строка 7 · важно · дамп пишется прямо в итоговый файл**

Если скрипт упадёт или сервер перезагрузится посреди дампа, на диске останется обрезанный файл с настоящим именем, неотличимый от нормальной копии. Пиши во временный файл в том же каталоге (`mktemp`) и переименуй `mv` после успешного завершения: переименование в пределах одной файловой системы атомарно. `trap ... EXIT` убирает временный файл при сбое.

**Комментарий к PR:** «Пиши во временный файл и переименуй»

</details>

<details><summary>Проблема 4</summary>

**Строка 10 · важно · `$DEST` без кавычек**

Каталог с пробелом (`/srv/my backups`) делится на два слова: перенаправление `> $DEST/...` падает с `ambiguous redirect`, а `find $DEST` ищет в двух несуществующих каталогах. Все подстановки переменных берут в двойные кавычки: `"$dest/$db-$stamp.sql.gz"`.

**Комментарий к PR:** «Возьми переменные в кавычки»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** Подстановка команды без кавычек справа от присваивания безопасна: в присваивании `VAR=$(...)` слова не делятся и не раскрываются по маске, так что `STAMP=$(date ...)` и `STAMP="$(date ...)"` одинаковы. Предупреждение о кавычках здесь было бы ложным.

</details>

<details><summary>Замечания вне счёта</summary>

Проверку восстановления (`gzip -t`, пробная заливка в тестовую базу) стоит добавить отдельной задачей: копия, которую ни разу не восстанавливали, — не копия.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/database-backup/backup_db.sh](code/fixed/database-backup/backup_db.sh), [code/tests/database-backup.bats](code/tests/database-backup.bats).

```bash
cd tracks/linux/code-review/code
bats tests/database-backup.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Bash-скрипты](../modules/09-bash-scripting/overview.ru.md)
- [Планирование задач](../modules/14-scheduling-tasks/overview.ru.md)
- [Процессы и сигналы](../modules/06-processes/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Bash manual: Pipelines (pipefail)](https://www.gnu.org/software/bash/manual/html_node/Pipelines.html)
- [MySQL: Environment variables (MYSQL_PWD)](https://dev.mysql.com/doc/refman/8.4/en/environment-variables.html)
- [mktemp(1)](https://man7.org/linux/man-pages/man1/mktemp.1.html)
- [rename(2): atomic replacement](https://man7.org/linux/man-pages/man2/rename.2.html)

</details>
