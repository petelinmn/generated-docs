---
title: "03 · Импорт пользователей из CSV под блокировкой"
lang: ru
track: linux
kind: code-review
doc: task
slug: 03-import-users
part: 3
tags: [code-review]
versions: "GNU bash 5, GNU coreutils and findutils (Git Bash on Windows also works)"
status: draft
updated: 2026-12-16
---


# 03 · Импорт пользователей из CSV под блокировкой 🔴

🌐 **Русский** · [English](03-import-users.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Скрипт `import_users.sh USERS.csv` читает файл со строками `имя,email`, «импортирует» каждого (пишет запись в файл `$OUT`) и печатает итог. Одновременно может работать только один экземпляр.

Требования:

- Итог `imported N users` показывает **правильное** число.
- Обрабатываются все строки файла, в том числе последняя без перевода строки; строки передаются как есть (обратная косая черта — обычный символ).
- Второй экземпляр при работающем первом сразу отказывается (`already running`).
- Блокировка снимается всегда: и после успеха, и после ошибки, и после Ctrl-C.

## Код

`import_users.sh`:

```bash
#!/bin/bash
# Usage: import_users.sh USERS.csv   (OUT: the import log; IMPORT_LOCK: the lock path)
set -euo pipefail

LOCK=${IMPORT_LOCK:-/tmp/import.lock}

if [ -f $LOCK ]; then
  echo "already running" >&2
  exit 1
fi
touch $LOCK

count=0
cat "$1" | while read line; do
  name=${line%%,*}
  email=${line##*,}
  echo "importing $name <$email>" >> "$OUT"
  count=$((count + 1))
done

echo "imported $count users"
rm $LOCK
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · мелочь · переменная без кавычек в проверке и в `rm`**

`[ -f $LOCK ]` с пустым значением превращается в `[ -f ]` (а это истинная проверка непустой строки), а путь с пробелом делится на слова. Здесь `LOCK` задаёт сам скрипт, поэтому риск мал, но привычка брать в кавычки должна быть без исключений.

**Комментарий к PR:** «Возьми `$LOCK` в кавычки»

</details>

<details><summary>Проблема 2</summary>

**Строка 11 · важно · блокировка по файлу: гонка проверки и создания, и она не снимается при ошибке**

Между `[ -f $LOCK ]` и `touch $LOCK` второй экземпляр успевает пройти проверку: оба работают. А `rm $LOCK` стоит в конце: при любой ошибке под `set -e` (нет файла, упала команда) или при Ctrl-C скрипт выходит раньше, и блокировка остаётся навсегда, пока кто-то не удалит её руками. Нужны атомарное создание (`mkdir "$lock"` или `flock`) и `trap 'rmdir "$lock"' EXIT`: ловушка `EXIT` срабатывает и при ошибке, и при `SIGINT`/`SIGTERM`.

**Комментарий к PR:** «Атомарная блокировка (`mkdir`/`flock`) и `trap ... EXIT`»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · блокер · счётчик меняется в подоболочке конвейера**

Каждая часть конвейера работает в своей подоболочке (subshell), поэтому `count=$((count + 1))` меняет копию переменной, которая исчезает вместе с циклом. После `done` счётчик снова `0`: итог `imported 0 users`, хотя все записи импортированы. Читай файл перенаправлением `done < "$1"`: цикл остаётся в основной оболочке (а лишний `cat` уходит). Если нужен конвейер, в bash помогает `shopt -s lastpipe` без управления заданиями.

**Комментарий к PR:** «Блокер: читай `done < "$1"`, а не через конвейер»

</details>

<details><summary>Проблема 4</summary>

**Строка 14 · важно · `read` без `-r` и `IFS=`, и последняя строка без перевода строки**

Без `-r` `read` обрабатывает обратную косую черту (`a\b` превращается в `ab`), а без `IFS=` убирает пробелы по краям строки. Если у последней строки нет `\n`, `read` возвращает ненулевой статус и цикл её пропускает, хотя прочитанные данные лежат в переменной: запись теряется молча. Правильная форма — `while IFS= read -r line || [[ -n $line ]]; do`.

**Комментарий к PR:** «Используй `IFS= read -r ... || [[ -n $line ]]`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 15.** Раскрытие параметра `${line%%,*}` отрезает всё после первой запятой средствами самой оболочки, без внешнего процесса. Это быстрее и безопаснее, чем `echo "$line" | cut -d, -f1`, так что заменять его не нужно. (Формат без экранирования запятых в именах — ограничение постановки, а не кода.)

</details>

<details><summary>Замечания вне счёта</summary>

`set -euo pipefail` в начале скрипта — правильно, и именно из-за `-e` проблема со снятием блокировки так заметна. Если бы флага не было, скрипт шёл бы дальше после ошибки, но имел бы другие проблемы.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/import-users/import_users.sh](code/fixed/import-users/import_users.sh), [code/tests/import-users.bats](code/tests/import-users.bats).

```bash
cd tracks/linux/code-review/code
bats tests/import-users.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Bash-скрипты](../modules/09-bash-scripting/overview.ru.md)
- [Процессы и сигналы](../modules/06-processes/overview.ru.md)
- [Планирование задач](../modules/14-scheduling-tasks/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Bash manual: Pipelines (subshells)](https://www.gnu.org/software/bash/manual/html_node/Pipelines.html)
- [Bash manual: Bourne shell builtins (read, trap)](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
- [Bash manual: Redirections](https://www.gnu.org/software/bash/manual/html_node/Redirections.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)

</details>
