---
title: "Квиз: 09 · Визуализация"
lang: ru
track: pandas
kind: module
doc: quiz
slug: 09-visualization
part: 2
tags: [pandas, matplotlib, data-visualization, charts]
versions: "Matplotlib 3.11, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Визуализация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Нужно сравнить выручку восьми сортов. Что выбрать?

- A) круговую диаграмму
- B) отсортированные столбцы
- C) линию через сорта
- D) столбцы восьми цветов по алфавиту

<details>
<summary>Ответ</summary>


**B.** Линия (C) обещает переход между сортами, доли круга (A) трудно сравнивать. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему у столбцов ось от нуля?

<details>
<summary>Ответ</summary>


Значение передаёт длина столбца. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что лучше в заголовке?

<details>
<summary>Ответ</summary>


Вывод: «Рига обогнала Порту в апреле». → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что такое `Axes`?

<details>
<summary>Ответ</summary>


Один рисунок с осями на листе `Figure`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем рисовать дневные значения серым рядом со средним?

<details>
<summary>Ответ</summary>


Видно и тенденцию, и разброс. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Рядов десять. Как показать?

<details>
<summary>Ответ</summary>


Небольшие рисунки с общей шкалой, на каждом выделен один. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему не радуга для тепловой карты?

<details>
<summary>Ответ</summary>


Она рисует границы, которых нет в данных. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Средний чек 17 евро, но так почти никто не платит. Какой график это покажет?

<details>
<summary>Ответ</summary>


Гистограмма. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Сервер строит графики и съедает память. Причина?

<details>
<summary>Ответ</summary>


Фигуры `pyplot` не закрываются; создавайте `Figure` напрямую. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 SVG с облаком точек занимает 5 МБ. Что сделать?

<details>
<summary>Ответ</summary>


`rasterized=True` для точек. → [Экспертная теория](expert.ru.md)


</details>
