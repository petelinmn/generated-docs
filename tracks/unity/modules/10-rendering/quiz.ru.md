---
title: "Квиз: рендеринг"
lang: ru
track: unity
kind: module
doc: quiz
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
status: draft
updated: 2026-12-16
---

# Квиз: рендеринг

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое материал?

- A) Модель
- B) Камера
- C) Скрипт
- D) Шейдер и его значения

<details><summary>Ответ</summary>

**D.** Вид поверхности.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где на экране дальняя точка?

- A) Ближе к центру
- B) Дальше от центра
- C) Там же
- D) За экраном

<details><summary>Ответ</summary>

**A.** Перспектива.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что с точкой за камерой?

- A) Увеличивается
- B) Не проецируется
- C) Зеркалится
- D) В центре

<details><summary>Ответ</summary>

**B.** w ≤ 0.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Конвейер для мобильных?

- A) Ни один
- B) Оба одинаково
- C) URP
- D) HDRP

<details><summary>Ответ</summary>

**C.** Широкий охват.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько смен в смешанном порядке?

- A) 2
- B) 1
- C) 4
- D) 8

<details><summary>Ответ</summary>

**D.** Каждый раз другой.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает атлас?

- A) Один материал для разных объектов
- B) Удваивает память всегда
- C) Выключает свет
- D) Ускоряет физику

<details><summary>Ответ</summary>

**A.** Меньше переключений.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем задать цвет одному объекту без копии?

- A) Тег
- B) `MaterialPropertyBlock`
- C) `renderer.material`
- D) `sharedMaterial.color`

<details><summary>Ответ</summary>

**B.** Значения на объект.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что изменит правка `sharedMaterial`?

- A) Ничего
- B) Камеру
- C) Всех, кто его использует
- D) Только один объект

<details><summary>Ответ</summary>

**C.** Общий ассет.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Кадр ускорился при низком разрешении. Что это значит?

- A) Упор в CPU
- B) Мало памяти
- C) Сеть
- D) Упор в пиксели GPU

<details><summary>Ответ</summary>

**D.** Зависит от пикселей.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему прозрачные рисуют от дальних?

- A) Для верного смешивания
- B) Так быстрее всегда
- C) Из-за физики
- D) Для теней

<details><summary>Ответ</summary>

**A.** Порядок важен.
→ [Экспертная](expert.ru.md)

</details>
