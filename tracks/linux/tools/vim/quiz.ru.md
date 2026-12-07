---
title: "Квиз: Vim"
lang: ru
track: linux
kind: library
doc: quiz
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Квиз: Vim

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая клавиша возвращает в normal-режим?

- A) `Tab`
- B) `Esc`
- C) `Enter`
- D) `q`

<details><summary>Ответ</summary>

**B.** Из любого режима.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сохранить и выйти:

- A) `:x!q`
- B) `Ctrl+c`
- C) `:wq`
- D) `:q!`

<details><summary>Ответ</summary>

**C.** `:q!` выходит без сохранения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `u`?

- A) Переводит в верхний регистр строку
- B) Обновляет файл
- C) Поднимает курсор
- D) Отменяет изменение

<details><summary>Ответ</summary>

**D.** Вернуть — `Ctrl+r`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как искать слово вперёд?

- A) `/слово`
- B) `?слово`
- C) `:find слово`
- D) `grep`

<details><summary>Ответ</summary>

**A.** `?` ищет назад.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `:s/a/b/` меняет:

- A) Ничего
- B) Первое вхождение в текущей строке
- C) Весь файл
- D) Все вхождения в строке

<details><summary>Ответ</summary>

**B.** Нужны `%` и `g`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что удаляет `di(`?

- A) Строку
- B) Слово
- C) Содержимое скобок
- D) Скобки с содержимым

<details><summary>Ответ</summary>

**C.** `da(` захватил бы и скобки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Команда `:g/^#/d`:

- A) Заменяет `#` на `d`
- B) Ищет `d`
- C) Удаляет все `#`
- D) Удаляет строки, начинающиеся с `#`

<details><summary>Ответ</summary>

**D.** `:g` применяет команду к совпавшим строкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `:set paste`?

- A) Чтобы вставка из буфера не получала лишние отступы
- B) Чтобы включить `p`
- C) Для системного буфера
- D) Для замены

<details><summary>Ответ</summary>

**A.** Отключает автоотступы на время вставки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Терминал перестал реагировать после `Ctrl+s`. Что нажать?

- A) `Ctrl+d`
- B) `Ctrl+q`
- C) `Ctrl+z`
- D) `:q!`

<details><summary>Ответ</summary>

**B.** Это управление потоком терминала.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Файл открыт без прав на запись. Как сохранить изменения?

- A) `:set write`
- B) `:sudo w`
- C) `:w !sudo tee %`
- D) `:wq`

<details><summary>Ответ</summary>

**C.** Буфер передаётся в `tee` с правами root.
→ [Экспертная теория](expert.ru.md)

</details>
