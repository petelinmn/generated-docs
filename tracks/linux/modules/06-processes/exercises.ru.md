---
title: "Упражнения: Процессы и сигналы"
lang: ru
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

# Упражнения: Процессы и сигналы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Код после сигнала

**Задача:** запустите `sleep 300` в фоне, завершите его сигналом `TERM` и выведите код выхода.

**Ожидаемый результат:** `exit=143`.

<details><summary>Подсказка</summary>

`wait $p` возвращает код.

</details>

<details><summary>Решение</summary>

```bash
sleep 300 & p=$!
kill -TERM $p
wait $p
echo "exit=$?"
```

</details>

## 2. 🟡 Приостановить и возобновить

**Задача:** приостановите фоновый `sleep` сигналом и покажите его состояние до и после возобновления.

**Ожидаемый результат:** `T`, затем `S`.

<details><summary>Подсказка</summary>

`kill -STOP`, `kill -CONT`, `ps -o stat`.

</details>

<details><summary>Решение</summary>

```bash
sleep 300 & p=$!
sleep 0.3
kill -STOP $p; sleep 0.2; ps -o stat= -p $p
kill -CONT $p; sleep 0.2; ps -o stat= -p $p
kill $p
```

</details>

## 3. 🟡 Аккуратное завершение

**Задача:** напишите скрипт, который по `TERM` печатает сообщение и выходит с кодом 0, и проверьте его.

**Ожидаемый результат:** `got TERM`, `exit=0`.

<details><summary>Подсказка</summary>

`trap '…' TERM`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Зомби

**Задача:** создайте зомби и найдите его в `ps` по состоянию `Z`.

**Ожидаемый результат:** строка с `Z` и PPID родителя.

<details><summary>Подсказка</summary>

Подпроцесс завершается, а родитель делает `exec sleep` и не вызывает `wait`.

</details>

<details><summary>Решение</summary>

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
