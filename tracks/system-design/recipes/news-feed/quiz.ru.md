---
title: "Квиз: лента новостей"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Квиз: лента новостей

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 С чего начинать проектирование?

- A) С выбора базы
- B) С требований
- C) С очереди
- D) С диаграммы классов

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что дороже при push?

- A) Чтение
- B) Запись поста популярного автора
- C) Подписка
- D) Удаление аккаунта читателя

<details><summary>Ответ</summary>

**B.** По записи на подписчика. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что видит новый подписчик при чистом push без дозаполнения?

<details><summary>Ответ</summary>

Только посты после подписки. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Зачем гибрид?

<details><summary>Ответ</summary>

Чтобы не делать миллионы записей на пост знаменитости и не замедлять обычное чтение. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Почему `Read` убирает дубли по `Id`?

<details><summary>Ответ</summary>

Автор мог стать знаменитостью после разноса части постов. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🔴 Кэш входящих потерян. Действия?

<details><summary>Ответ</summary>

Временно собирать pull и перестраивать входящие из источника правды. → [Экспертная теория](expert.ru.md)

</details>
