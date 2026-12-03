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
updated: 2026-12-03
---

# Bash-скрипты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы shell](../03-shell-basics/basics.ru.md). Вывод получен в контейнере `ubuntu:26.04`: GNU bash 5.3.9, ShellCheck 0.11.0 (`apt-get install -y shellcheck`). Скрипты запускались как `bash имя.sh` в каталоге `/lab`.

> ⚠️ Запускайте примеры в одноразовой среде: `docker run --rm -it ubuntu:26.04 bash`.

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

## Типичные ошибки новичков

- ❌ `ls $f` для имени с пробелом → ✅ `ls "$f"`.
- ❌ `[ $x = a ]` с пустым `x` → ✅ `[[ $x == a ]]`.
- ❌ `for f in $(ls)` → ✅ `for f in *` или `find`.
- ❌ Забыть shebang и права на исполнение → ✅ `#!/usr/bin/env bash`, `chmod +x`.
- ❌ Выводить значение функции через `return` → ✅ `echo` и `$(…)`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [03 · Основы shell](../03-shell-basics/basics.ru.md)

## Источники

- [Bash Reference Manual](https://www.gnu.org/software/bash/manual/bash.html)
- [Bash: Shell Parameter Expansion](https://www.gnu.org/software/bash/manual/html_node/Shell-Parameter-Expansion.html)
- [Bash: Conditional Constructs](https://www.gnu.org/software/bash/manual/html_node/Conditional-Constructs.html)
