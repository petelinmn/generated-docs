---
title: "Exercises: Bash scripting"
lang: en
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

# Exercises: Bash scripting

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 A reliable skeleton

**Task:** write a script that prints `hello, NAME` (default `world`) and fails on unset variables.

**Expected result:** `hello, world` and `hello, ann`.

<details><summary>Hint</summary>

`set -euo pipefail`, `${1:-world}`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 The pipeline gotcha

**Task:** reproduce losing a variable's value in `printf … | while read` and fix it with process substitution.

**Expected result:** `pipe total=0` and `procsub total=6`.

<details><summary>Hint</summary>

Compare `|` and `< <(…)`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Flags

**Task:** write a script with flags `-v` and `-n NAME` and a required `FILE`; with no arguments it prints usage to stderr and exits with code 2.

**Expected result:** `verbose=1 name=ann file=data.txt`, then `usage:` and `exit=2`.

<details><summary>Hint</summary>

`getopts "vn:"`, `shift $((OPTIND - 1))`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 Cleanup with trap

**Task:** write a script that creates a temporary directory, fails on `ls /nonexistent` and still prints `cleanup` and removes the directory.

**Expected result:** `failed at line …`, `cleanup`, `exit=2`.

<details><summary>Hint</summary>

`trap … ERR` and `trap … EXIT`, `mktemp -d`.

</details>

<details><summary>Solution</summary>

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
