---
title: "Упражнения: Обработка текста"
lang: ru
track: linux
kind: module
doc: exercises
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Упражнения: Обработка текста

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Топ клиентов

**Задача:** в `access.log` найдите IP-адрес с наибольшим числом запросов.

**Ожидаемый результат:** `      3 10.0.0.1`.

<details><summary>Подсказка</summary>

`cut`, `sort`, `uniq -c`, `sort -rn`, `head`.

</details>

<details><summary>Решение</summary>

```bash
cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -1
```

</details>

## 2. 🟢 Ошибки

**Задача:** выведите номера строк и сами строки с кодами 401, 404 и 500.

**Ожидаемый результат:** три строки с номерами 3, 5, 6.

<details><summary>Подсказка</summary>

`grep -nE`.

</details>

<details><summary>Решение</summary>

```bash
grep -nE ' (401|404|500) ' access.log
```

</details>

## 3. 🟡 Зарплата по отделам

**Задача:** посчитайте сумму `salary` по `dept` из `users.csv`.

**Ожидаемый результат:** `dev 220` и `ops 170`.

<details><summary>Подсказка</summary>

`awk -F,`, массив, `END`, `NR>1`.

</details>

<details><summary>Решение</summary>

```bash
awk -F, 'NR>1 {sum[$2]+=$3} END {for (d in sum) print d, sum[d]}' users.csv | sort
```

</details>

## 4. 🟡 Безопасная правка

**Задача:** замените `dev` на `eng` в копии `users.csv` с резервной копией и покажите оба файла.

**Ожидаемый результат:** в `u2.csv` — `eng`, в `u2.csv.bak` — `dev`.

<details><summary>Подсказка</summary>

`sed -i.bak`.

</details>

<details><summary>Решение</summary>

```bash
cp users.csv u2.csv
sed -i.bak 's/dev/eng/' u2.csv
cat u2.csv
cat u2.csv.bak
```

</details>

## 5. 🔴 Имена с пробелами

**Задача:** создайте файл `my file.txt` и выведите его построчно через `xargs`, не сломав имя.

**Ожидаемый результат:** `./my file.txt`.

<details><summary>Подсказка</summary>

`find -print0` и `xargs -0`.

</details>

<details><summary>Решение</summary>

```bash
touch 'my file.txt'
find . -name '*.txt' -print0 | xargs -0 ls
```

</details>
