---
title: "Квиз: Bash-скрипты"
lang: ru
track: linux
kind: module
doc: quiz
slug: 09-bash-scripting
part: 2
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-03
---

# Квиз: Bash-скрипты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что напечатает `echo 'v=$x'`?

- A) Пустую строку
- B) `v=$x`
- C) Значение `x`
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Одинарные кавычки не раскрывают переменные.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как правильно передать все аргументы функции дальше без потери пробелов?

- A) `$@` без кавычек
- B) `$#`
- C) `"$@"`
- D) `$*`

<details><summary>Ответ</summary>

**C.** `"$*"` склеивает всё в одну строку.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как вернуть из функции строку?

- A) `return "строка"`
- B) `exit "строка"`
- C) Нельзя
- D) Вывести через `echo` и забрать `$(f)`

<details><summary>Ответ</summary>

**D.** `return` задаёт код 0–255.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `${missing:-fallback}`?

- A) `fallback`, если переменная не задана или пуста
- B) Ошибку
- C) Пустую строку
- D) `missing`

<details><summary>Ответ</summary>

**A.** Вариант `:=` ещё и присваивает.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `set -u`?

- A) Вывод команд
- B) Ошибка при обращении к необъявленной переменной
- C) Выход при ошибке команды
- D) Проверка конвейера

<details><summary>Ответ</summary>

**B.** `-e` — выход при ошибке, `pipefail` — конвейеры.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `false` в функции внутри `if check` не останавливает скрипт при `set -e`?

- A) Функции игнорируют `set -e` всегда
- B) Это баг Bash
- C) В проверяемом контексте `set -e` отключён
- D) `false` не возвращает ошибку

<details><summary>Ответ</summary>

**C.** Мы увидели `still running in function`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему цикл `printf … | while read …` не изменил `total`?

- A) `read` не читает stdin
- B) `total` был `readonly`
- C) `printf` не завершился
- D) Цикл работал в подоболочке

<details><summary>Ответ</summary>

**D.** Помогает `< <(cmd)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для чего `trap … EXIT`?

- A) Прибраться при любом выходе
- B) Поймать `Ctrl+C` только
- C) Запретить выход
- D) Запустить скрипт в фоне

<details><summary>Ответ</summary>

**A.** Работает и при ошибке, и при нормальном завершении.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что значит `n:` в `getopts "vn:"`?

- A) Номер строки
- B) Флаг `-n` принимает аргумент (`$OPTARG`)
- C) Флаг `-n` необязателен
- D) Флаг `-n` отключён

<details><summary>Ответ</summary>

**B.** Без двоеточия флаг без аргумента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Что даёт `[ -n $x ]`, если `x` пуста?

- A) Ошибку синтаксиса
- B) Зависание
- C) Истину (проверка строки `-n`)
- D) Ложь

<details><summary>Ответ</summary>

**C.** Нужны кавычки или `[[ ]]`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что выведет `cd /nonexistent 2>/dev/null

- A) `failed` и `1`
- B) Только `1`
- C) Только `failed`
- D) `failed` и `0`

<details><summary>Ответ</summary>

**D.** `$?` относится к последней команде — `echo`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что показывает `[ 10 \< 9 ]` с кодом 0?

- A) Строковое сравнение: `10` меньше `9`
- B) Числовое сравнение
- C) Перенаправление
- D) Ошибку

<details><summary>Ответ</summary>

**A.** Числа сравнивают `-lt`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что делает `bash -n script.sh`?

- A) Запускает в новой сессии
- B) Проверяет синтаксис без выполнения
- C) Запускает без вывода
- D) Нумерует строки

<details><summary>Ответ</summary>

**B.** Для статического анализа есть `shellcheck`.
→ [Экспертная теория](expert.ru.md)

</details>
