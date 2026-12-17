---
title: "01 · Скрипт очистки логов"
lang: ru
track: linux
kind: code-review
doc: task
slug: 01-cleanup-logs
part: 1
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 01 · Скрипт очистки логов 🟢

🌐 **Русский** · [English](01-cleanup-logs.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Скрипт для cron: `cleanup_logs.sh LOG_DIR [DAYS]`. Он запускается от пользователя сервиса на боевом сервере.

Требования:

- Удалить в `LOG_DIR` файлы `*.log`, которым больше `DAYS` дней (по умолчанию 7). Остальные файлы не трогать.
- Очистить каталог `LOG_DIR/tmp` (его содержимое, а не сам каталог).
- Имена файлов могут содержать пробелы.
- При неверных аргументах или несуществующем каталоге ничего не удалять и завершиться с ошибкой.

## Код

`cleanup_logs.sh`:

```bash
#!/bin/bash
LOG_DIR=$1
DAYS=7

cd $LOG_DIR
for f in $(ls *.log); do
  if [ $(find $f -mtime +$DAYS) ]; then
    rm $f
  fi
done

rm -rf $LOG_DIR/tmp/*
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 3 · важно · `DAYS` жёстко задан, второй аргумент игнорируется**

Требование — срок хранения задаётся вторым аргументом (по умолчанию 7). Скрипт всегда использует 7, так что `cleanup_logs.sh dir 30` всё равно удалит файлы старше недели. Нужно `days=${2:-7}` и проверка, что это число: иначе `-mtime +abc` приведёт к ошибке `find` посреди работы.

**Комментарий к PR:** «Прочитай `DAYS` из `$2` и проверь число»

</details>

<details><summary>Проблема 2</summary>

**Строка 5 · блокер · `cd` без проверки и без `set -e`**

Если каталога нет, `cd` печатает ошибку, но скрипт идёт дальше: цикл удаляет `*.log` в том каталоге, откуда его запустили (для cron это домашний каталог). Требование — при несуществующем каталоге ничего не удалять. Нужны `set -euo pipefail` и явная проверка `[[ -d $dir ]]`.

**Комментарий к PR:** «Добавь `set -euo pipefail` и проверку каталога»

</details>

<details><summary>Проблема 3</summary>

**Строка 6 · важно · разбор вывода `ls` и неquoted-подстановки: имена с пробелами**

`$(ls ...)` без кавычек делится по пробелам: файл `old report.log` превращается в два слова `old` и `report.log`, оба «не существуют», и файл никогда не удаляется. То же и с `find $f`, и с `rm $f`. Вывод `ls` не разбирают, а перебирают файлы glob-ом (`for f in *.log`) или используют `find`, а каждую переменную берут в кавычки.

**Комментарий к PR:** «Не разбирай `ls`: `find ... -delete` и кавычки»

</details>

<details><summary>Проблема 4</summary>

**Строка 12 · блокер · пустой `$LOG_DIR` превращает `rm -rf` в удаление `/tmp/*` (а похожий случай — в `/*`)**

Если скрипт запущен без аргумента, `LOG_DIR` пуст, а `$LOG_DIR/tmp/*` раскрывается в `/tmp/*`: сотрёт чужие временные файлы всех процессов. Классическая беда — `rm -rf $DIR/` с пустой переменной удаляет `/`. Защита: `${1:?usage...}` (скрипт останавливается, если аргумента нет), `set -u`, кавычки, а лучше `find "$dir/tmp" -mindepth 1 -delete`, который никогда не выйдет за указанный каталог.

**Комментарий к PR:** «Блокер: проверь аргумент (`${1:?}`) и не используй `rm -rf` с переменной»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 1.** `#!/bin/bash` на Linux-сервере — рабочий вариант, и скрипт запускается как `bash cleanup_logs.sh`, так что шебанг ничего не ломает. Переносимее `#!/usr/bin/env bash` (bash не везде в `/bin`), но это пожелание, а не дефект.

</details>

<details><summary>Замечания вне счёта</summary>

Если логи ротирует `logrotate`, отдельный скрипт, возможно, лишний. Но это вопрос к постановке, а не к коду.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cleanup-logs/cleanup_logs.sh](code/fixed/cleanup-logs/cleanup_logs.sh), [code/tests/cleanup-logs.bats](code/tests/cleanup-logs.bats).

```bash
cd tracks/linux/code-review/code
bats tests/cleanup-logs.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Bash-скрипты](../modules/09-bash-scripting/overview.ru.md)
- [Файлы и права](../modules/04-files-and-permissions/overview.ru.md)
- [Планирование задач](../modules/14-scheduling-tasks/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Bash manual: Shell expansions (word splitting)](https://www.gnu.org/software/bash/manual/html_node/Word-Splitting.html)
- [Bash manual: The Set Builtin (-e, -u, pipefail)](https://www.gnu.org/software/bash/manual/html_node/The-Set-Builtin.html)
- [Bash manual: Shell parameter expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [GNU findutils: Deleting files](https://www.gnu.org/software/findutils/manual/html_mono/find.html#Deleting-Files)
- [Greg's Wiki: Why you shouldn't parse the output of ls](https://mywiki.wooledge.org/ParsingLs)

</details>
