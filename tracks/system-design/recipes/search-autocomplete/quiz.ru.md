---
title: "Квиз: подсказки"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Квиз: подсказки

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 От чего зависит стоимость запроса в дереве с топом?

- A) От числа фраз
- B) От длины префикса
- C) От числа пользователей
- D) От размера журнала

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем платят за готовый топ?

<details><summary>Ответ</summary>

Памятью и временем построения. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Как обновить индекс, не мешая чтению?

<details><summary>Ответ</summary>

Построить новый и подменить ссылку. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🔴 Построение индекса сломалось. Что видит пользователь?

<details><summary>Ответ</summary>

Прежние подсказки; нужен алерт по возрасту индекса. → [Экспертная теория](expert.ru.md)

</details>
