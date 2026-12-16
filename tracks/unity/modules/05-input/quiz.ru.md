---
title: "Квиз: ввод"
lang: ru
track: unity
kind: module
doc: quiz
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
status: draft
updated: 2026-12-16
---

# Квиз: ввод

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что читает игровой код?

- A) Действия
- B) Коды клавиш всегда
- C) Драйверы
- D) Пиксели

<details><summary>Ответ</summary>

**A.** Отделение от устройства.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое привязка?

- A) Сборка
- B) Связь действия с элементом устройства
- C) Ссылка на сцену
- D) Тег

<details><summary>Ответ</summary>

**B.** Путь элемента.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что показала модель для нажатия в коротком кадре?

- A) Прыжков нет никогда
- B) Ошибка компиляции
- C) Нажатие в коротком кадре потерялось
- D) Всё сработало

<details><summary>Ответ</summary>

**C.** Нет шага физики.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где читать разовое нажатие?

- A) В `FixedUpdate`
- B) В `Awake`
- C) В `OnDestroy`
- D) В `Update`

<details><summary>Ответ</summary>

**D.** Кадр.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что в длинном кадре с чтением в `FixedUpdate`?

- A) Несколько прыжков
- B) Ни одного
- C) Один всегда
- D) Пауза

<details><summary>Ответ</summary>

**A.** Несколько шагов.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как исправить?

- A) Два `FixedUpdate`
- B) Запомнить флаг в `Update`
- C) Убрать физику
- D) Увеличить шаг

<details><summary>Ответ</summary>

**B.** Буфер.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что такое `performed`?

- A) Сцена загружена
- B) Кадр кончился
- C) Действие выполнено
- D) Объект удалён

<details><summary>Ответ</summary>

**C.** Фаза.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Для чего карты `Player` и `UI`?

- A) Ради графики
- B) Для звука
- C) Для сети
- D) Включать нужный набор

<details><summary>Ответ</summary>

**D.** Переключение.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Где отписываться?

- A) `OnDisable`
- B) Нигде
- C) `Start`
- D) `Update`

<details><summary>Ответ</summary>

**A.** Парно с подпиской.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Пакет Input System в новых версиях?

- A) Платный
- B) Встроен, версия как у редактора
- C) Удалён
- D) Только для консолей

<details><summary>Ответ</summary>

**B.** Core package.
→ [Экспертная](expert.ru.md)

</details>
