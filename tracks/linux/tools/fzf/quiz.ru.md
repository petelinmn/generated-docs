---
title: "Квиз: fzf"
lang: ru
track: linux
kind: library
doc: quiz
slug: fzf
part: 1
tags: [fzf, fuzzy-search, shell, productivity]
versions: "fzf (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Квиз: fzf

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда fzf берёт список в `ls | fzf`?

- A) Из файла настроек
- B) Из stdin
- C) Из истории
- D) Из аргументов

<details><summary>Ответ</summary>

**B.** Это обычный фильтр.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `-f`?

- A) Принудительный выбор
- B) Включает preview
- C) Неинтерактивная фильтрация
- D) Читает файл

<details><summary>Ответ</summary>

**C.** Полезно в скриптах.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой запрос найдёт строки, оканчивающиеся на `.md`?

- A) `^.md`
- B) `!.md`
- C) `*.md`
- D) `.md$`

<details><summary>Ответ</summary>

**D.** `$` — конец строки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает пробел в запросе?

- A) Логическое «И»
- B) «ИЛИ»
- C) Точный пробел
- D) Конец запроса

<details><summary>Ответ</summary>

**A.** «ИЛИ» — это `|`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Запрос `Read` найдёт `readme`?

- A) Только в zsh
- B) Нет: есть заглавная, регистр учитывается
- C) Да, всегда
- D) Только с `-e`

<details><summary>Ответ</summary>

**B.** Это smart-case.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как искать только во втором поле?

- A) `-2`
- B) `--col 2`
- C) `--nth 2`
- D) `--field 2`

<details><summary>Ответ</summary>

**C.** Вместе с `--delimiter`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает код 130?

- A) Нет совпадений
- B) Ошибка опций
- C) Успех
- D) Пользователь прервал выбор

<details><summary>Ответ</summary>

**D.** `Esc` или `Ctrl+c`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что задаёт `FZF_DEFAULT_COMMAND`?

- A) Команду, дающую список без stdin
- B) Клавиши
- C) Цвета
- D) Редактор

<details><summary>Ответ</summary>

**A.** Опции — в `FZF_DEFAULT_OPTS`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `vim $(fzf)` без кавычек опасен?

- A) Нужен root
- B) Имя с пробелом распадётся на несколько
- C) fzf вернёт мусор
- D) vim не примет путь

<details><summary>Ответ</summary>

**B.** Пишите `"$(fzf)"`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 В cron скрипт с интерактивным fzf:

- A) Выберет всё
- B) Покажет окно
- C) Не сработает: нет терминала
- D) Выберет первый

<details><summary>Ответ</summary>

**C.** Используйте `--filter`.
→ [Экспертная теория](expert.ru.md)

</details>
