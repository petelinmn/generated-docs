---
title: "Упражнения: Bash-скрипты"
lang: ru
track: linux
kind: module
doc: exercises
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Упражнения: Bash-скрипты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Надёжный каркас

**Задача:** напишите скрипт, который печатает `hello, ИМЯ` (по умолчанию `world`) и падает на необъявленных переменных.

**Ожидаемый результат:** `hello, world` и `hello, ann`.

<details><summary>Подсказка</summary>

`set -euo pipefail`, `${1:-world}`.

</details>

<details><summary>Решение</summary>

```bash
cat > hello.sh <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
name="${1:-world}"
echo "hello, $name"
EOF
bash hello.sh
bash hello.sh ann
```

</details>

## 2. 🟡 Подвох с конвейером

**Задача:** воспроизведите потерю значения переменной в `printf … | while read` и исправьте подстановкой процесса.

**Ожидаемый результат:** `pipe total=0` и `procsub total=6`.

<details><summary>Подсказка</summary>

Сравните `|` и `< <(…)`.

</details>

<details><summary>Решение</summary>

```bash
cat > p.sh <<'EOF'
#!/usr/bin/env bash
total=0
printf '1\n2\n3\n' | while read -r n; do total=$((total+n)); done
echo "pipe total=$total"
total=0
while read -r n; do total=$((total+n)); done < <(printf '1\n2\n3\n')
echo "procsub total=$total"
EOF
bash p.sh
```

</details>

## 3. 🟡 Флаги

**Задача:** напишите скрипт с флагами `-v` и `-n ИМЯ` и обязательным `FILE`; без аргументов он печатает usage в stderr и выходит с кодом 2.

**Ожидаемый результат:** `verbose=1 name=ann file=data.txt`, затем `usage:` и `exit=2`.

<details><summary>Подсказка</summary>

`getopts "vn:"`, `shift $((OPTIND - 1))`.

</details>

<details><summary>Решение</summary>

```bash
cat > args.sh <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
usage() { echo "usage: $0 [-v] [-n NAME] FILE" >&2; exit 2; }
verbose=0; name="anon"
while getopts "vn:" opt; do
  case $opt in v) verbose=1;; n) name=$OPTARG;; *) usage;; esac
done
shift $((OPTIND - 1))
[[ $# -ge 1 ]] || usage
echo "verbose=$verbose name=$name file=$1"
EOF
bash args.sh -v -n ann data.txt
bash args.sh; echo "exit=$?"
```

</details>

## 4. 🔴 Уборка по trap

**Задача:** напишите скрипт, который создаёт временный каталог, падает на `ls /nonexistent` и всё равно печатает `cleanup` и удаляет каталог.

**Ожидаемый результат:** `failed at line …`, `cleanup`, `exit=2`.

<details><summary>Подсказка</summary>

`trap … ERR` и `trap … EXIT`, `mktemp -d`.

</details>

<details><summary>Решение</summary>

```bash
cat > e4.sh <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
tmp=$(mktemp -d)
trap 'echo "failed at line $LINENO (exit $?)" >&2' ERR
trap 'echo cleanup; rm -rf "$tmp"' EXIT
echo start
ls /nonexistent
echo unreachable
EOF
bash e4.sh; echo "exit=$?"
```

</details>
