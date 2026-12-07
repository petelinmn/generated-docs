---
title: "Квиз: ripgrep"
lang: ru
track: linux
kind: library
doc: quiz
slug: ripgrep
part: 1
tags: [ripgrep, search, regex, gitignore]
versions: "ripgrep (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Квиз: ripgrep

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `rg TODO` без путей?

- A) Выдаёт ошибку
- B) Ищет рекурсивно в текущем каталоге
- C) Ищет только в stdin
- D) Ищет по всему диску

<details><summary>Ответ</summary>

**B.** Отличие от `grep` без `-r`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой опцией искать только в Python-файлах?

- A) `--python`
- B) `-x py`
- C) `-t py`
- D) `-p`

<details><summary>Ответ</summary>

**C.** Или `-g '*.py'`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что показывает `-C2`?

- A) 2 совпадения
- B) 2 файла
- C) 2 колонки
- D) По 2 строки контекста вокруг

<details><summary>Ответ</summary>

**D.** `-A` и `-B` — только после или до.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Файл из `.gitignore` не найден. Что добавить?

- A) `-u`
- B) `-i`
- C) `-w`
- D) `-F`

<details><summary>Ответ</summary>

**A.** `-u` равно `--no-ignore`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что напечатает `rg -o 'v(\\d+)' -r '$1'`?

- A) Ничего
- B) Только цифры из совпадений
- C) Всю строку
- D) Изменит файлы

<details><summary>Ответ</summary>

**B.** `$1` — первая группа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как исключить тесты?

- A) `-t !tests`
- B) `--skip tests`
- C) `-g '!tests/**'`
- D) `-v tests`

<details><summary>Ответ</summary>

**C.** `-v` инвертирует совпадение строк.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `-U`?

- A) Unicode off
- B) Уникальные строки
- C) Обновляет
- D) Многострочный поиск

<details><summary>Ответ</summary>

**D.** Иначе `\\n` в шаблоне запрещён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Ошибка в регулярном выражении даёт код:

- A) 2
- B) 1
- C) 0
- D) 127

<details><summary>Ответ</summary>

**A.** 1 — просто не найдено.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему движок по умолчанию не поддерживает обратные ссылки?

- A) Из-за лицензии
- B) Ради гарантии линейного времени
- C) Из-за Unicode
- D) Это ошибка

<details><summary>Ответ</summary>

**B.** Для них есть `-P`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `rg x | head` и `rg x` в терминале различаются форматом, потому что:

- A) Это кеш
- B) Разные версии
- C) `rg` определяет, что вывод не терминал
- D) `head` меняет данные

<details><summary>Ответ</summary>

**C.** Задайте опции явно в скриптах.
→ [Экспертная теория](expert.ru.md)

</details>
