---
title: "Квиз: шейдеры"
lang: ru
track: unity
kind: module
doc: quiz
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
status: draft
updated: 2026-12-16
---

# Квиз: шейдеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что считает фрагментный шейдер?

- A) Физику
- B) Звук
- C) Цвет пикселя
- D) Позицию камеры

<details><summary>Ответ</summary>

**C.** Фрагмент.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Чем делать шейдер без кода?

- A) Animator
- B) Timeline
- C) Profiler
- D) Shader Graph

<details><summary>Ответ</summary>

**D.** Узлы.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где сфера в модели светлее?

- A) Слева
- B) Справа
- C) Везде одинаково
- D) Снизу

<details><summary>Ответ</summary>

**A.** Свет слева.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что значит `discard` в модели?

- A) Повтор
- B) Пиксель не рисуется
- C) Ошибка
- D) Белый цвет

<details><summary>Ответ</summary>

**B.** Вне сферы.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что такое UV?

- A) Нормаль
- B) Глубина
- C) Координаты текстуры
- D) Цвет

<details><summary>Ответ</summary>

**C.** 0..1.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что пропорционально косинусу угла?

- A) Размер
- B) Время
- C) Прозрачность
- D) Диффузный свет

<details><summary>Ответ</summary>

**D.** Ламберт.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему мобильные чувствительны?

- A) Слабый GPU и заполнение
- B) Нет шейдеров
- C) Нет текстур
- D) Нет экрана

<details><summary>Ответ</summary>

**A.** Пиксели.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что такое `SubShader`?

- A) Камера
- B) Часть ShaderLab под цель
- C) Сцена
- D) Префаб

<details><summary>Ответ</summary>

**B.** Варианты под устройства.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Откуда взрыв вариантов?

- A) Размер экрана
- B) Количество камер
- C) Комбинации ключевых слов
- D) Число вершин

<details><summary>Ответ</summary>

**C.** 2^n.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем `half`?

- A) Точнее
- B) Обязательно
- C) Для целых
- D) Дешевле там, где точности хватает

<details><summary>Ответ</summary>

**D.** Производительность.
→ [Экспертная](expert.ru.md)

</details>
