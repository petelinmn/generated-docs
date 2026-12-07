---
title: "Упражнения: fzf"
lang: ru
track: linux
kind: library
doc: exercises
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Упражнения: fzf

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Найти по частям

**Задача:** отфильтруйте из списка файлов Python-сервисы.

**Ожидаемый результат:** два файла `*_service.py`.

<details><summary>Подсказка</summary>

два условия через пробел.

</details>

<details><summary>Решение</summary>

```console
$ cd /lab/p && find . -name '*.py' | fzf -f "service py$" | sort
./src/order_service.py
./src/user_service.py
```

</details>

## 2. Исключить каталог

**Задача:** из всех файлов проекта уберите `node_modules`.

**Ожидаемый результат:** список без этого каталога.

<details><summary>Подсказка</summary>

`!`.

</details>

<details><summary>Решение</summary>

```console
$ cd /lab/p && find . -type f | fzf -f '!node_modules' | sort
./README.md
./docs/users.md
./src/order_service.py
./src/user_model.py
./src/user_service.py
```

</details>

## 3. Значение по умолчанию

**Задача:** напишите команду, печатающую `none`, если совпадений нет.

**Ожидаемый результат:** строка `none`.

<details><summary>Подсказка</summary>

код возврата 1 и `||`.

</details>

<details><summary>Решение</summary>

```console
$ echo apple | fzf -f zzz || echo none
none
```

</details>
