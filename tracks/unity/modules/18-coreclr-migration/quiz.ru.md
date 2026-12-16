---
title: "Квиз: переход на CoreCLR"
lang: ru
track: unity
kind: module
doc: quiz
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
status: draft
updated: 2026-12-16
---

# Квиз: переход на CoreCLR

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что станет со статикой без перезагрузки домена?

- A) Обнулится
- B) Станет ошибкой
- C) Переедет в ассет
- D) Сохранится между запусками

<details><summary>Ответ</summary>

**D.** Нужен сброс.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Сколько подписчиков на втором запуске в модели?

- A) 2
- B) 1
- C) 0
- D) 3

<details><summary>Ответ</summary>

**A.** Накопились.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернул `Reset`?

- A) Ничего
- B) Чистое состояние
- C) Ошибку
- D) Старый счёт

<details><summary>Ответ</summary>

**B.** Счёт 10, один подписчик.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое CoreCLR?

- A) Физика
- B) Язык шейдеров
- C) Runtime .NET
- D) Рендер

<details><summary>Ответ</summary>

**C.** Среда выполнения.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Выгрузился ли контекст со ссылкой?

- A) Да
- B) Выгрузился дважды
- C) Упал
- D) Нет

<details><summary>Ответ</summary>

**D.** Объект удерживает.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чем пометить намеренно сохраняемое поле?

- A) `[NoAutoStaticsCleanup]`
- B) `[SerializeField]`
- C) `[Preserve]`
- D) `[Range]`

<details><summary>Ответ</summary>

**A.** Явный выбор.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что удерживает старый код?

- A) `.meta`
- B) Живой поток или подписка
- C) Локальная переменная после выхода
- D) Комментарий

<details><summary>Ответ</summary>

**B.** Корни.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делать с измерениями GC?

- A) Не мерить
- B) Удалить Profiler
- C) Перемерить
- D) Считать прежними

<details><summary>Ответ</summary>

**C.** Другой сборщик.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Статический конструктор при повторном Play без reload?

- A) Выполнится
- B) Выполнится дважды
- C) Вызовет ошибку
- D) Не выполнится снова

<details><summary>Ответ</summary>

**D.** Один раз на загрузку.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что 6.7 даёт для подготовки?

- A) Представление Project Auditor о поведении Mono
- B) Автоматический перенос всего
- C) Отмену C#
- D) Ничего

<details><summary>Ответ</summary>

**A.** По объявлению.
→ [Экспертная](expert.ru.md)

</details>
