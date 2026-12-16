---
title: "Квиз: производительность"
lang: ru
track: unity
kind: module
doc: quiz
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
status: draft
updated: 2026-12-16
---

# Квиз: производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько мс на кадр при 60 fps?

- A) Около 16,7
- B) 60
- C) 1
- D) 100

<details><summary>Ответ</summary>

**A.** 1000/60.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 С чего начать оптимизацию?

- A) С движка
- B) С измерения
- C) С микрооптимизаций
- D) С переписывания

<details><summary>Ответ</summary>

**B.** Иначе не то.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько пуль создано за 1000 выстрелов в модели?

- A) 5
- B) 1
- C) 6
- D) 1000

<details><summary>Ответ</summary>

**C.** Переиспользование.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что дало меньше мусора?

- A) LINQ каждый кадр
- B) Одинаково
- C) Оба ноль всегда
- D) Переиспользуемый список

<details><summary>Ответ</summary>

**D.** Из вывода.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Где мерить?

- A) В сборке на устройстве
- B) Только в редакторе
- C) По ощущениям
- D) В Git

<details><summary>Ответ</summary>

**A.** Накладные расходы редактора.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что забывают с пулом?

- A) Удалить сцену
- B) Сбросить состояние
- C) Создать объекты
- D) Назвать класс

<details><summary>Ответ</summary>

**B.** Старые значения.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Зачем `OverlapSphereNonAlloc`?

- A) Без физики
- B) Для UI
- C) Писать в готовый массив
- D) Быстрее рисовать

<details><summary>Ответ</summary>

**C.** Без выделений.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Когда уместен `GC.Collect`?

- A) Каждый кадр
- B) В бою
- C) Никогда вообще
- D) На экране загрузки

<details><summary>Ответ</summary>

**D.** Пауза незаметна.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Зачем `sqrMagnitude`?

- A) Не извлекать корень
- B) Точнее
- C) Для 2D
- D) Обязательно

<details><summary>Ответ</summary>

**A.** Порядок сохраняется.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что меняет CoreCLR для GC?

- A) Ничего
- B) Другой сборщик мусора
- C) GC исчезнет
- D) Только названия

<details><summary>Ответ</summary>

**B.** Новый runtime.
→ [Экспертная](expert.ru.md)

</details>
