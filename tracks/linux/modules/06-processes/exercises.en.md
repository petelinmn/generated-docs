---
title: "Exercises: Processes and signals"
lang: en
track: linux
kind: module
doc: exercises
slug: 06-processes
part: 1
tags: [linux,processes,signals,kill,ps,jobs,nice,proc,trap]
versions: "Ubuntu 26.04 LTS, bash 5.3, procps-ng 4.0.4, uutils coreutils 0.10"
status: draft
updated: 2026-12-03
---

# Exercises: Processes and signals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 The code after a signal

**Task:** start `sleep 300` in the background, end it with `TERM` and print the exit code.

**Expected result:** `exit=143`.

<details><summary>Hint</summary>

`wait $p` returns the code.

</details>

<details><summary>Solution</summary>

```bash
sleep 300 & p=$!
kill -TERM $p
wait $p
echo "exit=$?"
```

</details>

## 2. 🟡 Pause and resume

**Task:** pause a background `sleep` with a signal and show its state before and after resuming.

**Expected result:** `T`, then `S`.

<details><summary>Hint</summary>

`kill -STOP`, `kill -CONT`, `ps -o stat`.

</details>

<details><summary>Solution</summary>

```bash
sleep 300 & p=$!
sleep 0.3
kill -STOP $p; sleep 0.2; ps -o stat= -p $p
kill -CONT $p; sleep 0.2; ps -o stat= -p $p
kill $p
```

</details>

## 3. 🟡 A graceful exit

**Task:** write a script that prints a message on `TERM` and exits with code 0, and test it.

**Expected result:** `got TERM`, `exit=0`.

<details><summary>Hint</summary>

`trap '…' TERM`.

</details>

<details><summary>Solution</summary>

```bash
cat > t.sh <<'EOF'
#!/usr/bin/env bash
trap 'echo "got TERM"; exit 0' TERM
while true; do sleep 0.2; done
EOF
chmod +x t.sh
./t.sh & p=$!
sleep 1
kill -TERM $p
wait $p
echo "exit=$?"
```

</details>

## 4. 🔴 A zombie

**Task:** create a zombie and find it in `ps` by the `Z` state.

**Expected result:** a line with `Z` and the parent's PPID.

<details><summary>Hint</summary>

A subprocess ends while the parent does `exec sleep` and never calls `wait`.

</details>

<details><summary>Solution</summary>

```bash
cat > z.sh <<'EOF'
(exit 0) &
exec sleep 2
EOF
bash z.sh &
sleep 0.5
ps -eo pid,ppid,stat,comm | grep -E ' Z'
wait
```

</details>
