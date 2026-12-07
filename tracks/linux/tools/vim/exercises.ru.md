---
title: "Упражнения: Vim"
lang: ru
track: linux
kind: library
doc: exercises
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Упражнения: Vim

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Заменить значение

**Задача:** замените `debug=true` на `debug=false` командой Vim.

**Ожидаемый результат:** строка `debug=false`.

<details><summary>Подсказка</summary>

`%s`.

</details>

<details><summary>Решение</summary>

```console
$ echo 'debug=true' > e1.ini
$ vi-run e1.ini '%s/true/false/'
$ cat e1.ini
debug=false
```

</details>

## 2. Удалить пустые строки

**Задача:** удалите все пустые строки файла.

**Ожидаемый результат:** две строки без пропуска.

<details><summary>Подсказка</summary>

`:g` и шаблон `^$`.

</details>

<details><summary>Решение</summary>

```console
$ printf '%s\n' a '' '' b > e2.txt
$ vi-run e2.txt 'g/^$/d'
$ cat e2.txt
a
b
```

</details>

## 3. Кавычки вокруг слова

**Задача:** заключите каждую строку в кавычки одной командой замены.

**Ожидаемый результат:** `"one"` и `"two"`.

<details><summary>Подсказка</summary>

`&` в замене — всё совпадение.

</details>

<details><summary>Решение</summary>

```console
$ printf '%s\n' one two > e3.txt
$ vi-run e3.txt '%s/.*/"&"/'
$ cat e3.txt
"one"
"two"
```

</details>
