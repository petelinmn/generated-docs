---
title: "Bash-скрипты: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Bash-скрипты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## set -euo pipefail

```bash
#!/usr/bin/env bash
set -euo pipefail
echo before
false
echo after
```

```console
$ bash e1.sh; echo exit=$?
before
exit=1
$ bash e2.sh; echo exit=$?     # echo "$undefined_var"
e2.sh: line 3: undefined_var: unbound variable
exit=1
```

- `-e` — выйти при ошибке команды, `-u` — ошибка при обращении к необъявленной переменной, `-o pipefail` — код конвейера равен коду первой упавшей команды ([пайпы](../05-text-processing/expert.ru.md#подвохи)).

### Где set -e не срабатывает

```bash
set -e
check() { false; echo "still running in function"; }
if check; then echo "ok"; fi
x=$(false); echo "after assignment: x='$x'"
```

```console
$ bash e3.sh; echo exit=$?
still running in function
ok
exit=1
```

- Внутри условия (`if check`) `set -e` отключён для всего тела функции: `false` не остановил выполнение.
- А вот `x=$(false)` — присваивание с упавшей подстановкой — завершило скрипт: `echo "after assignment"` не напечатался.
- Команды в `||`, `&&` и условиях `if`/`while` тоже не вызывают выхода. Поэтому `set -e` — страховка, а не замена явным проверкам.

## trap: прибираться и сообщать

```bash
#!/usr/bin/env bash
set -euo pipefail
trap 'echo "failed at line $LINENO (exit $?)" >&2' ERR
trap 'echo cleanup' EXIT
echo start
ls /nonexistent
echo unreachable
```

```console
$ bash e4.sh; echo exit=$?
start
ls: cannot access '/nonexistent': No such file or directory
failed at line 6 (exit 2)
cleanup
exit=2
```

`ERR` срабатывает при ошибке (с номером строки в `$LINENO`), `EXIT` — всегда при выходе. Типичный шаблон временных файлов:

```bash
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
```

## Подвохи кавычек и подоболочек

```bash
f="my file.txt"
touch "$f"
ls $f 2>&1 | head -2
ls "$f"
v="a   b"
echo $v
echo "$v"
```

```console
$ bash q.sh
ls: cannot access 'my': No such file or directory
ls: cannot access 'file.txt': No such file or directory
my file.txt
a b
a   b
```

Без кавычек значение делится на слова. Ещё одна ловушка: цикл в конвейере выполняется в **подоболочке**, и изменения переменных пропадают:

```console
$ bash p.sh
pipe total=0
procsub total=6
```

`printf … | while read …` не изменил `total`, а `while … done < <(printf …)` (подстановка процесса) — изменил.

## Аргументы: getopts

```bash
usage() { echo "usage: $0 [-v] [-n NAME] FILE" >&2; exit 2; }
verbose=0; name="anon"
while getopts "vn:" opt; do
  case $opt in v) verbose=1;; n) name=$OPTARG;; *) usage;; esac
done
shift $((OPTIND - 1))
[[ $# -ge 1 ]] || usage
echo "verbose=$verbose name=$name file=$1"
```

```console
$ bash args.sh -v -n ann data.txt; echo exit=$?
verbose=1 name=ann file=data.txt
exit=0
$ bash args.sh; echo exit=$?
usage: args.sh [-v] [-n NAME] FILE
exit=2
$ bash args.sh -x f; echo exit=$?
args.sh: illegal option -- x
usage: args.sh [-v] [-n NAME] FILE
exit=2
```

`n:` — флаг с аргументом (`$OPTARG`), `shift $((OPTIND - 1))` убирает разобранные флаги, ошибки использования идут в stderr и завершаются кодом 2.

## shellcheck

```console
$ shellcheck bad.sh
In bad.sh line 2:
files=$(ls *.txt)
           ^-- SC2035 (info): Use ./*glob* or -- *glob* so names with dashes won't become options.

In bad.sh line 4:
  rm $f
     ^-- SC2086 (info): Double quote to prevent globbing and word splitting.

In bad.sh line 7:
cd /tmp
^-----^ SC2164 (warning): Use 'cd ... || exit' or 'cd ... || return' in case cd fails.
```

(Вывод сокращён: показаны три из четырёх замечаний.) `shellcheck` возвращает код 1, если есть замечания, — удобно для CI.

## Лучшие практики

- Начинайте с `#!/usr/bin/env bash` и `set -euo pipefail`.
- Всегда `"$var"`; массивы — `"${arr[@]}"`.
- `[[ … ]]` и `(( … ))` в Bash; `local` в функциях.
- Временное — `mktemp` и `trap … EXIT`.
- Проверяйте `shellcheck` и `bash -n` (проверка синтаксиса без запуска).
- Ошибки и сообщения об использовании — в stderr (`>&2`), коды выхода осмысленные.

## Частые ошибки

- ❌ Считать, что `set -e` ловит всё → ✅ явные проверки и `trap ERR`.
- ❌ Изменять переменные внутри `cmd | while read` → ✅ подстановка процесса `< <(cmd)`.
- ❌ `cd` без проверки → ✅ `cd dir || exit 1`.
- ❌ Парсить вывод `ls` → ✅ шаблоны, `find -print0`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Bash: The Set Builtin](https://www.gnu.org/software/bash/manual/html_node/The-Set-Builtin.html)
- [Bash: Bourne Shell Builtins (trap, getopts)](https://www.gnu.org/software/bash/manual/html_node/Bourne-Shell-Builtins.html)
- [ShellCheck wiki](https://www.shellcheck.net/wiki/)
- [Bash FAQ: set -e](https://mywiki.wooledge.org/BashFAQ/105)
