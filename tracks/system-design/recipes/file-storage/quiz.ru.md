---
title: "Квиз: файловое хранилище"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: файловое хранилище

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранить содержимое файлов?

- A) В объектном хранилище
- B) В реляционной таблице
- C) В очереди
- D) В кэше

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто считает хэш части для сохранения?

<details><summary>Ответ</summary>

Сервер. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Что раньше: части или фиксация версии?

<details><summary>Ответ</summary>

Части. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Два устройства фиксируют версию от базовой 3. Что произойдёт?

<details><summary>Ответ</summary>

Одно получит успех, другое — конфликт. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Добавили байт в начало файла. Сколько частей фиксированного размера изменится?

- A) Одна
- B) Все
- C) Ни одной
- D) Последняя

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>
