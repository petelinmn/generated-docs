---
title: "Квиз: интерфейс"
lang: ru
track: unity
kind: module
doc: quiz
slug: 06-ui
part: 1
tags: [unity, ui, ugui, ui-toolkit, canvas]
status: draft
updated: 2026-12-16
---

# Квиз: интерфейс

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое uGUI?

- A) Язык стилей
- B) Физика
- C) Шейдер
- D) UI на объектах Canvas

<details><summary>Ответ</summary>

**D.** Старшая система.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Чем задают стили в UI Toolkit?

- A) USS
- B) CSS-файлами браузера
- C) Материалами
- D) Тегами

<details><summary>Ответ</summary>

**A.** Свой язык.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что с плохо прибитым элементом на 2560?

- A) Центрируется
- B) Остаётся далеко от правого края
- C) Растягивается
- D) Исчезает всегда

<details><summary>Ответ</summary>

**B.** 1300 px.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что сделает растянутый якорями диалог?

- A) Не виден
- B) Сдвинется за край
- C) Ширина зависит от экрана
- D) Всегда 200

<details><summary>Ответ</summary>

**C.** 10–90%.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько записей при обновлении по изменению?

- A) 600
- B) 6
- C) 1
- D) 7

<details><summary>Ответ</summary>

**D.** Начальная плюс шесть изменений.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем два Canvas?

- A) Меньше пересборок статичного
- B) Больше кнопок
- C) Для звука
- D) Для физики

<details><summary>Ответ</summary>

**A.** Изоляция.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как найти элемент UI Toolkit?

- A) `Resources.Load`
- B) `root.Q<Button>("play")`
- C) `GameObject.Find`
- D) `GetComponent`

<details><summary>Ответ</summary>

**B.** Запрос по дереву.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что такое Raycast Target?

- A) Физический луч
- B) Слой
- C) Участвует ли элемент в попаданиях курсора
- D) Цель камеры

<details><summary>Ответ</summary>

**C.** Выключают для декора.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Зачем `ListView` переиспользует элементы?

- A) Для красоты
- B) Чтобы шифровать
- C) Чтобы сортировать
- D) Не создавать тысячи элементов

<details><summary>Ответ</summary>

**D.** Виртуализация.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Где держать состояние игры?

- A) Отдельно от UI
- B) В тексте кнопки
- C) В Canvas
- D) В стилях

<details><summary>Ответ</summary>

**A.** Тестируемость.
→ [Экспертная](expert.ru.md)

</details>
