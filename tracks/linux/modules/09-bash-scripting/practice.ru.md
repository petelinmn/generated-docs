---
title: "Практикум: скрипты Bash"
lang: ru
track: linux
kind: module
doc: practice
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Практикум: скрипты Bash

🌐 **Русский** · [English](practice.en.md)

Переменные, массивы, условия, циклы, функции, строгий режим и скрипт резервной копии с проверкой shellcheck. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq shellcheck > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Переменные и массивы

```bash
cat > vars.sh <<'EOF'
#!/usr/bin/env bash
name="world"
echo "hello, $name"
echo 'single: $name'
echo "len=${#name} upper=${name^^} sub=${name:1:3} repl=${name/o/0}"
echo "default=${missing:-fallback}"
echo "n=$((2 + 3 * 4))"
files=(a.txt "b c.txt" d.txt)
echo "count=${#files[@]} second=${files[1]}"
for f in "${files[@]}"; do echo "[$f]"; done
declare -A age=([ann]=30 [bob]=25)
echo "ann=${age[ann]}"
EOF
bash vars.sh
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
ann=30
```

## Часть 2. Условия и циклы

```bash
x=5; s="abc"
if [[ $x -gt 3 ]]; then echo big; else echo small; fi
[[ $s == a* ]] && echo "glob match"
[[ $s =~ ^a(.)c$ ]] && echo "regex group=${BASH_REMATCH[1]}"
case "$s" in a*) echo "starts with a" ;; *) echo other ;; esac
for i in 1 2 3; do (( i == 2 )) && continue; echo "i=$i"; done
while IFS=, read -r a b; do echo "row: $a|$b"; done <<< $'x,1\ny,2'
```

```text
big
glob match
regex group=b
starts with a
i=1
i=3
row: x|1
row: y|2
```

## Часть 3. Функции и аргументы

```bash
add() { local a=$1 b=$2; echo $((a + b)); }
echo "res=$(add 2 3)"
fail() { return 3; }
fail; echo "rc=$?"
g() { for x in "$@"; do echo "<$x>"; done; }
g a "b c"                                  # "$@" keeps arguments intact
```

```text
res=5
rc=3
<a>
<b c>
```

## Часть 4. Строгий режим

```bash
bash -c 'false; echo "continues after an error"'
bash -c 'set -e; false; echo "not reached"'; echo "exit=$?"
bash -c 'set -u; echo "$typo"'; echo "exit=$?"
bash -c 'false | true; echo "exit=$?"'
bash -c 'set -o pipefail; false | true; echo "exit=$?"'
```

```text
continues after an error
exit=1
bash: line 1: typo: unbound variable
exit=127
exit=0
exit=1
```

## Часть 5. Скрипт резервной копии

```bash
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
src=$1 dst=$2
[[ -d $src ]] || { echo "no such directory: $src" >&2; exit 66; }

mkdir -p "$dst"
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT

name="backup-$(date +%Y%m%d-%H%M%S-%N).tar.gz"
tar -czf "$tmp/$name" -C "$src" .
mv "$tmp/$name" "$dst/$name"

# names sort by time, so everything except the last $keep is old
mapfile -t old < <(find "$dst" -name 'backup-*.tar.gz' | sort | head -n -"$keep")
(( ${#old[@]} )) && rm -- "${old[@]}"
echo "created $name"
EOF
chmod +x backup.sh
shellcheck backup.sh; echo "shellcheck exit=$?"
mkdir data && echo hello > data/a.txt
for i in 1 2 3 4; do ./backup.sh -k 2 data copies | sed 's/-[0-9-]*\.tar/-<time>.tar/'; done
ls copies | wc -l
./backup.sh data; echo "exit=$?"
./backup.sh nosuchdir copies; echo "exit=$?"
```

```text
shellcheck exit=0
created backup-<time>.tar.gz
created backup-<time>.tar.gz
created backup-<time>.tar.gz
created backup-<time>.tar.gz
2
usage: ./backup.sh [-k KEEP] SOURCE_DIR DEST_DIR
exit=64
no such directory: nosuchdir
exit=66
```

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
