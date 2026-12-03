---
title: "Квиз: Обработка текста"
lang: ru
track: linux
kind: module
doc: quiz
slug: 05-text-processing
part: 1
tags: [linux,text-processing,grep,sed,awk,jq,pipes,xargs]
versions: "Ubuntu 26.04 LTS, GNU grep 3.12, GNU sed 4.9, mawk 1.3.4, uutils coreutils 0.10, jq 1.8.1"
status: draft
updated: 2026-12-03
---

# Квиз: Обработка текста

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой код выхода вернёт `grep`, если совпадений нет?

- A) 127
- B) 1
- C) 0
- D) 2

<details><summary>Ответ</summary>

**B.** 1 — нет совпадений, 2 — ошибка, 0 — найдено.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем `sort` перед `uniq -c`?

- A) Чтобы ускорить
- B) Так требует POSIX для `-c`
- C) `uniq` схлопывает только соседние строки
- D) `uniq` не читает stdin

<details><summary>Ответ</summary>

**C.** На несортированном входе одинаковые строки остаются раздельно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как отсортировать числа по возрастанию?

- A) `sort`
- B) `sort -r`
- C) `sort -u`
- D) `sort -n`

<details><summary>Ответ</summary>

**D.** Без `-n` `100` идёт перед `9`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что напечатает `grep -c GET access.log`?

- A) Число строк с GET
- B) Сами строки
- C) Число вхождений GET
- D) Ничего

<details><summary>Ответ</summary>

**A.** `-c` считает строки.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `sed -n '2,3p'`?

- A) Печатает всё, кроме 2–3
- B) Печатает строки 2 и 3
- C) Удаляет строки 2 и 3
- D) Заменяет 2 на 3

<details><summary>Ответ</summary>

**B.** `-n` отключает автовывод, `p` печатает выбранное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `sed -i.bak`?

- A) Ошибку
- B) Правку без копии
- C) Правку на месте и копию `.bak`
- D) Только копию

<details><summary>Ответ</summary>

**C.** Суффикс задаёт имя резервной копии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает `NR>1` в `awk -F, 'NR>1 {…}'`?

- A) Обработать только первую строку
- B) Число полей больше 1
- C) Номер файла больше 1
- D) Пропустить первую строку (заголовок)

<details><summary>Ответ</summary>

**D.** `NR` — номер текущей записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как безопасно передать в `xargs` имена с пробелами?

- A) `find -print0 | xargs -0`
- B) `ls | xargs`
- C) `xargs -n1`
- D) Заключить в кавычки в `ls`

<details><summary>Ответ</summary>

**A.** Нулевой байт не бывает в имени файла.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что выведет `jq '.missing'` для объекта без поля `missing`?

- A) `false`
- B) `null`
- C) Ошибку
- D) Пустую строку

<details><summary>Ответ</summary>

**B.** Отсутствующее поле — `null`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `echo aab | grep 'a+'` ничего не находит?

- A) Нужен `-v`
- B) Нужен `-o`
- C) В BRE `+` — литерал
- D) `grep` не поддерживает `+`

<details><summary>Ответ</summary>

**C.** Нужен `-E` или GNU-расширение `\+`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что произойдёт после `sort nums > nums`?

- A) Файл отсортируется
- B) Появится `nums.bak`
- C) Команда зависнет
- D) Файл станет пустым

<details><summary>Ответ</summary>

**D.** Оболочка усекает файл до запуска `sort`; нужен `sort -o`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что делает GNU `xargs` на пустом входе без `-r`?

- A) Запускает команду один раз
- B) Не запускает ничего
- C) Падает с ошибкой
- D) Ждёт ввода

<details><summary>Ответ</summary>

**A.** `-r` (`--no-run-if-empty`) отключает этот запуск.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `gensub` не работает в `awk` на Ubuntu 26.04?

- A) Нужен root
- B) `awk` — это mawk, `gensub` есть только в gawk
- C) Функция удалена из POSIX
- D) Нужен флаг `-g`

<details><summary>Ответ</summary>

**B.** Установите `gawk` или используйте `gsub`.
→ [Экспертная теория](expert.ru.md)

</details>
