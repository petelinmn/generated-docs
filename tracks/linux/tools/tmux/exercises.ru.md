---
title: "Упражнения: tmux"
lang: ru
track: linux
kind: library
doc: exercises
slug: tmux
part: 1
tags: [tmux, terminal-multiplexer, ssh]
versions: "tmux (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Упражнения: tmux

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Сессия с двумя окнами

**Задача:** создайте отсоединённую сессию `ex1` с окнами `edit` и `test`.

**Ожидаемый результат:** два имени окон.

<details><summary>Подсказка</summary>

`-n` задаёт имя окна.

</details>

<details><summary>Решение</summary>

```console
$ tmux new-session -d -s ex1 -n edit
$ tmux new-window -t ex1 -n test
$ tmux list-windows -t ex1 -F '#{window_name}'
edit
test
```

</details>

## 2. Прочитать результат

**Задача:** выполните `expr 6 \* 7` в панели и найдите ответ на экране.

**Ожидаемый результат:** строка `42`.

<details><summary>Подсказка</summary>

`capture-pane -p`.

</details>

<details><summary>Решение</summary>

```console
$ tmux send-keys -t ex1:test 'expr 6 \* 7' Enter
$ sleep 1
$ tmux capture-pane -t ex1:test -p | grep -x 42
42
```

</details>

## 3. Подключиться или создать

**Задача:** напишите проверку, создающую сессию `ex3` только если её нет.

**Ожидаемый результат:** один раз `ex3` в списке.

<details><summary>Подсказка</summary>

`has-session` и `||`.

</details>

<details><summary>Решение</summary>

```console
$ tmux has-session -t ex3 2>/dev/null || tmux new-session -d -s ex3
$ tmux has-session -t ex3 2>/dev/null || tmux new-session -d -s ex3
$ tmux ls -F '#{session_name}' | grep -c ex3
1
$ tmux kill-server
```

</details>
