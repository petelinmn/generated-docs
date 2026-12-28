---
title: "Bash-скрипты: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Bash-скрипты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы shell](../03-shell-basics/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04`: GNU bash 5.3.9, ShellCheck 0.11.0 (`apt-get install -y shellcheck`). Скрипты запускались как `bash имя.sh` в каталоге `/lab`.

> ⚠️ Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`.

## О чём этот модуль

Команды из модулей 03–08 вводятся по одной, а сервер требует повторяемости: ту же последовательность нужно выполнять ночью, на другой машине, без человека. Для этого команды записывают в скрипт. Модуль показывает, как писать надёжные bash-скрипты, которые останавливаются при ошибке, не оставляют мусора и сообщают о причине.

К концу модуля читатель умеет:

- использовать переменные, массивы, условия, циклы и функции;
- разбирать аргументы и опции (`getopts`) и возвращать осмысленные коды выхода;
- включать строгий режим `set -euo pipefail` и понимать, что он меняет;
- убирать за собой через `trap` и проверять скрипт `shellcheck`.

## Переменные, кавычки, массивы

```bash
#!/usr/bin/env bash
name="world"
echo "hello, $name"
echo 'single: $name'
echo "len=${#name} upper=${name^^} sub=${name:1:3} repl=${name/o/0}"
echo "default=${missing:-fallback}"
n=$((2 + 3 * 4)); echo "n=$n"
files=(a.txt "b c.txt" d.txt)
echo "count=${#files[@]} second=${files[1]}"
for f in "${files[@]}"; do echo "[$f]"; done
declare -A age=([ann]=30 [bob]=25)
echo "ann=${age[ann]} keys=$(printf '%s\n' "${!age[@]}" | sort | paste -sd,)"
```

```text
hello, world
single: $name
len=5 upper=WORLD sub=orl repl=w0rld
default=fallback
n=14
count=3 second=b c.txt
[a.txt]
[b c.txt]
[d.txt]
ann=30 keys=ann,bob
```

- Двойные кавычки раскрывают `$var`, одинарные — нет.
- `${#name}` длина, `${name^^}` верхний регистр, `${name:1:3}` подстрока, `${name/o/0}` замена, `${var:-значение}` значение по умолчанию.
- `$((…))` арифметика; массивы `(…)` и `"${files[@]}"` сохраняют элементы с пробелами; `declare -A` — ассоциативный массив.

## Условия и циклы

```bash
x=5
if [[ $x -gt 3 && -n $x ]]; then echo "big"; elif (( x == 3 )); then echo "three"; else echo "small"; fi
s="abc"
[[ $s == a* ]] && echo "glob match"
[[ $s =~ ^a(.)c$ ]] && echo "regex group=${BASH_REMATCH[1]}"
[ -f /etc/passwd ] && echo "file exists"
case "$s" in a*) echo "starts with a";; *) echo other;; esac
for i in 1 2 3; do (( i == 2 )) && continue; echo "i=$i"; done
i=0; while (( i < 2 )); do echo "w=$i"; ((i++)); done
while IFS=, read -r a b; do echo "row: $a|$b"; done <<< $'x,1\ny,2'
```

```text
big
glob match
regex group=b
file exists
starts with a
i=1
i=3
w=0
w=1
row: x|1
row: y|2
```

| Проверка | Смысл |
|---|---|
| `-f`, `-d`, `-e` | файл, каталог, существует |
| `-n`, `-z` | строка непустая, пустая |
| `-eq -ne -lt -gt` | числа |
| `==`, `=~` в `[[ ]]` | шаблон, регулярное выражение |
| `(( … ))` | арифметическое условие |

`read -r` читает строку без обработки обратных косых; `IFS=,` задаёт разделитель полей.

## Функции и аргументы

```bash
add() { local a=$1 b=$2; echo $((a + b)); }
res=$(add 2 3); echo "res=$res"
fail() { return 3; }
fail; echo "rc=$?"
f() { echo "args=$# first=$1 all=$*"; }
f a "b c" d
g() { for x in "$@"; do echo "<$x>"; done; }
g a "b c"
```

```text
res=5
rc=3
args=3 first=a all=a b c d
<a>
<b c>
```

- Функция «возвращает» код (`return N`), а значение выводит в stdout — его забирает `$(…)`.
- `local` ограничивает переменную функцией.
- `$1…`, `$#` число аргументов, `"$@"` — каждый аргумент отдельно (с кавычками, не теряет пробелы), `$*` — склейка.

## Аналогия: рецепт для поваров, которых нет рядом

Скрипт — рецепт, который выполняет исполнитель без здравого смысла: он не поймёт «ну, ты знаешь, что делать», если шаг не получился. Надёжный рецепт сообщает, когда остановиться при сбое (`set -e`), не принимает пустое вместо ингредиента (`set -u`), не делает вид, что блюдо готово, когда один из шагов конвейера упал (`pipefail`), и убирает за собой кухню (`trap`).

```mermaid
flowchart TD
    A["запуск"] --> B["разбор аргументов"]
    B -->|"неверные"| E1["usage в stderr, код 64"]
    B --> C["проверка входных данных"]
    C -->|"нет каталога"| E2["ошибка в stderr, код 2"]
    C --> D["временный файл, архив, проверка"]
    D -->|"сбой"| T["trap: удалить временный файл"]
    D --> F["переименовать, ротация"]
```

## Сценарий: скрипт резервного копирования

Скрипт `backup.sh` архивирует каталог в `dest` под именем со штампом времени, проверяет архив, хранит только последние `-k` копий и корректно завершается при ошибках. Для воспроизводимости штамп можно задать переменной `BACKUP_TS`. Сценарий выполнен в контейнере Ubuntu 26.04 (`shellcheck` ставится командой `apt-get install shellcheck`). Последний опыт ограничивает размер файла (`ulimit -f 1`), чтобы записать архив не удалось:

```bash
mkdir -p /lab && cd /lab
cat > backup.sh <<'EOF'
#!/usr/bin/env bash
# Usage: backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
set -euo pipefail

keep=3
while getopts ':k:' opt; do
  case "$opt" in
    k) keep=$OPTARG ;;
    *) echo "usage: $0 [-k KEEP] SOURCE_DIR DEST_DIR" >&2; exit 64 ;;
  esac
done
shift $((OPTIND - 1))
[[ $# -eq 2 ]] || { echo "usage: $0 [-k KEEP] SOURCE_DIR DEST_DIR" >&2; exit 64; }
src=$1 dest=$2
[[ -d $src ]] || { echo "error: $src is not a directory" >&2; exit 2; }
mkdir -p "$dest"

tmp=$(mktemp "$dest/.partial.XXXXXX")
trap 'rm -f "$tmp"' EXIT          # no half-written archives are left behind

stamp=${BACKUP_TS:-$(date +%Y%m%d-%H%M%S)}
tar -czf "$tmp" -C "$src" .
tar -tzf "$tmp" > /dev/null       # verify the archive can be read
mv "$tmp" "$dest/shop-$stamp.tar.gz"
echo "created shop-$stamp.tar.gz"

# keep only the newest $keep archives
archives=("$dest"/shop-*.tar.gz)   # the glob is sorted by name, oldest first
excess=$(( ${#archives[@]} - keep ))
for (( i = 0; i < excess; i++ )); do
  rm -- "${archives[i]}"; echo "removed $(basename "${archives[i]}")"
done
EOF
chmod +x backup.sh
mkdir data && echo "order 1" > data/orders.txt && echo "order 2" > "data/second order.txt"
echo "--- shellcheck"; shellcheck backup.sh && echo "shellcheck: clean"
echo "--- four runs, keep 3"
for ts in 1 2 3 4; do BACKUP_TS=2026010$ts ./backup.sh -k 3 data out; done
ls out
echo "--- failures"
./backup.sh data; echo "exit=$?"
./backup.sh nodir out; echo "exit=$?"
./backup.sh -x data out; echo "exit=$?"
echo "--- a write error in the middle: the trap removes the partial file"
head -c 20000 /dev/urandom > data/big.bin
( ulimit -f 1; ./backup.sh data out2 ); echo "exit=$?"
ls -A out2 | wc -l
echo "--- archive content"
tar -tzf out/shop-20260104.tar.gz | sort
```

```text
--- shellcheck
shellcheck: clean
--- four runs, keep 3
created shop-20260101.tar.gz
created shop-20260102.tar.gz
created shop-20260103.tar.gz
created shop-20260104.tar.gz
removed shop-20260101.tar.gz
shop-20260102.tar.gz
shop-20260103.tar.gz
shop-20260104.tar.gz
--- failures
usage: ./backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
exit=64
error: nodir is not a directory
exit=2
usage: ./backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
exit=64
--- a write error in the middle: the trap removes the partial file
File size limit exceeded (core dumped)
tar: Child returned status 153
tar: Error is not recoverable: exiting now
exit=2
0
--- archive content
./
./orders.txt
./second order.txt
```

### Разбор

- Первая строка `#!/usr/bin/env bash` выбирает интерпретатор, а `set -euo pipefail` включает строгий режим: `-e` останавливает скрипт при ошибке команды, `-u` считает обращение к незаданной переменной ошибкой, `pipefail` делает код конвейера равным коду первой упавшей команды.
- `getopts ':k:'` разбирает опцию `-k` со значением, а `shift $((OPTIND - 1))` оставляет только позиционные аргументы. Неверное использование завершается с кодом `64`, отсутствие каталога — `2`, и оба сообщения идут в `stderr` (`>&2`), чтобы не смешиваться с результатом.
- `mktemp` создаёт временный файл в целевом каталоге, а `trap 'rm -f "$tmp"' EXIT` гарантирует его удаление при любом завершении. В опыте с `ulimit -f 1` `tar` упал (`status 153`), скрипт остановился, а каталог `out2` пуст (`0`): частично записанный архив не остался. После успешного `mv` файла `$tmp` уже нет, и `rm -f` ничего не делает.
- Архив сначала пишется во временный файл и проверяется `tar -tzf`, а имя `shop-....tar.gz` появляется атомарной операцией `mv`. Поэтому на диске нет архивов, которые нельзя прочитать.
- Все переменные взяты в кавычки (`"$src"`, `"$dest"`): файл `second order.txt` с пробелом попал в архив целым. Массив `archives=("$dest"/shop-*.tar.gz)` хранит имена без деления на слова, а glob выдаёт их отсортированными, поэтому старейшие идут первыми, и по формуле `excess` удаляются лишние.
- `shellcheck` не нашёл замечаний. Вариант с `ls | sort | head` получает предупреждение SC2012 (разбор вывода `ls` ненадёжен), поэтому имена собираются в массив.

## Где `set -e` не срабатывает

Режим `set -e` не останавливает скрипт, если неудачная команда стоит в условии: в проверке `if`, в списке `||` или `&&`. Это сделано намеренно, потому что в таких местах код возврата — часть логики. Проверка показывает границу:

```text
set -e; if false; then :; fi; echo "after if"      -> after if
set -e; false || echo "handled"; echo "continues"   -> handled, continues
set -e; false && echo x; echo "list does not stop"  -> list does not stop
set -e; x=$(false); echo "not reached"              -> exit code 1
```

Присваивание с подстановкой команды, напротив, останавливает скрипт: код ошибки команды становится кодом присваивания. Из этого вывод: `set -e` — страховка, а не замена явных проверок. Критичные шаги (создание каталога, запись файла) лучше проверять явно и писать сообщение, как в сценарии, а не надеяться, что режим сработает в любом контексте. По той же причине функцию, вызванную внутри `if`, `set -e` не прерывает, и команды после её ошибки продолжают выполняться.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| одна команда в консоли | вводить вручную | скрипт не нужен |
| повторяемая последовательность команд | bash-скрипт | просто и есть везде |
| запуск по расписанию | скрипт и cron или таймер systemd ([модуль 14](../14-scheduling-tasks/basics.ru.md)) | без участия человека |
| ошибка не должна проходить молча | `set -euo pipefail` | остановка на первом сбое |
| временные файлы | `mktemp` и `trap ... EXIT` | чистота при любом выходе |
| сложная логика, структуры данных, тесты | Python ([Python](../../../python/overview.ru.md)) | bash плох для данных и ветвления |
| сборка и доставка | CI-конвейер ([CI/CD](../../../cicd/overview.ru.md)) | скрипты внутри этапов |

Сравнение: PowerShell работает с объектами и подходит для администрирования Windows, а bash — с текстом и есть на любом Linux-сервере и в контейнерах. Скрипт на bash хорош, пока он помещается на один-два экрана и работает с файлами и командами; когда появляются сложные данные, разбор JSON, повторы и тесты, выгоднее перейти на Python.

## Попробуйте сами

1. Запустите `backup.sh -k 1` трижды с разными `BACKUP_TS`. Сколько архивов останется?
2. Что произойдёт при обращении к `$undefined_var` в скрипте с `set -u`?
3. Чем отличается `false | cat` в режиме `set -e` с `pipefail` и без него?

<details>
<summary>Ответы</summary>

1. Останется только самый новый архив: `shop-20260103.tar.gz`. Лишние удаляются по числу `excess = количество - keep`.
2. Скрипт остановится с ошибкой `unbound variable`: `set -u` превращает опечатку в имени переменной из тихой пустой строки в явную ошибку.
3. Без `pipefail` код конвейера равен коду последней команды (`cat`, 0), и ошибка `false` теряется, скрипт идёт дальше. С `pipefail` код конвейера — первая ненулевая из команд, и `set -e` останавливает скрипт.

</details>

## Типичные ошибки новичков

- ❌ `ls $f` для имени с пробелом → ✅ `ls "$f"`.
- ❌ `[ $x = a ]` с пустым `x` → ✅ `[[ $x == a ]]`.
- ❌ `for f in $(ls)` → ✅ `for f in *` или `find`.
- ❌ Забыть shebang и права на исполнение → ✅ `#!/usr/bin/env bash`, `chmod +x`.
- ❌ Выводить значение функции через `return` → ✅ `echo` и `$(…)`.

## Итоги

- Скрипт — повторяемая последовательность команд; первая строка `#!/usr/bin/env bash` выбирает интерпретатор, файл делают исполняемым (`chmod +x`).
- Строгий режим `set -euo pipefail` останавливает скрипт при ошибке команды, неизвестной переменной и сбое в середине конвейера.
- Аргументы разбирают `getopts` и `shift`, сообщения об ошибках пишут в stderr и возвращают осмысленные коды выхода.
- `mktemp` и `trap ... EXIT` не оставляют мусора, а запись через временный файл и `mv` делает результат атомарным.
- `shellcheck` находит типичные ошибки (кавычки, разбор `ls`); большие и сложные программы лучше писать на Python.

**Дальше:** скрипты работают на одной машине, а серверы общаются по сети. [Модуль 10](../10-networking/basics.ru.md) показывает `ip`, `ss`, `curl`, DNS и маршрутизацию.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Основы shell](../03-shell-basics/basics.ru.md)

## Источники

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Parameter Expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [Bash: Conditional Constructs](https://www.gnu.org/software/bash/manual/html_node/Conditional-Constructs.html)
