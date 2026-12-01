---
title: "Квиз: видеохостинг"
lang: ru
track: system-design
kind: recipe
doc: quiz
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Квиз: видеохостинг

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Кто отдаёт видео зрителям?

- A) Серверы приложения
- B) CDN
- C) База данных
- D) Очередь

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему повторное выполнение задания безопасно в примере?

<details><summary>Ответ</summary>

Завершение уже выполненного задания ничего не меняет. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Буфер почти пуст, сеть быстрая. Что выберет плеер из примера?

<details><summary>Ответ</summary>

Самое низкое качество. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Что теряется при пакетном счётчике, если процесс упал?

<details><summary>Ответ</summary>

Несброшенные просмотры. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Задание падает всегда. Что делать?

<details><summary>Ответ</summary>

Ограничить попытки и отправить в dead letters. → [Экспертная теория](expert.ru.md)

</details>
