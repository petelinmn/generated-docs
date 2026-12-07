---
title: "Упражнения: ripgrep"
lang: ru
track: linux
kind: library
doc: exercises
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Упражнения: ripgrep

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Найти TODO в коде

**Задача:** найдите все TODO без учёта регистра только в `src`.

**Ожидаемый результат:** две строки.

<details><summary>Подсказка</summary>

`-i` и путь.

</details>

<details><summary>Решение</summary>

```console
$ cd /lab/p && rg --sort path -n -i todo src
src/app.js:1:const url = process.env.DB_URL; // todo
src/db.py:5:    return url  # TODO: retry
```

</details>

## 2. Переменные окружения

**Задача:** выведите только имена переменных, читаемых в коде как `DB_*`.

**Ожидаемый результат:** `DB_URL` без повторов.

<details><summary>Подсказка</summary>

`-o`, `-I` и `sort -u`.

</details>

<details><summary>Решение</summary>

```console
$ cd /lab/p && rg -o -I -N 'DB_\w+' src | sort -u
DB_URL
```

</details>

## 3. Искать везде

**Задача:** посчитайте файлы со словом TODO, включая игнорируемые.

**Ожидаемый результат:** число файлов.

<details><summary>Подсказка</summary>

`-uu -l`.

</details>

<details><summary>Решение</summary>

```console
$ cd /lab/p && rg -uu -g '!.git' -l TODO | wc -l
3
```

</details>
