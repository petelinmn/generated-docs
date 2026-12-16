---
title: "Квиз: анимация и звук"
lang: ru
track: unity
kind: module
doc: quiz
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
status: draft
updated: 2026-12-16
---

# Квиз: анимация и звук

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем управляются переходы Animator?

- A) Параметрами
- B) Именами файлов
- C) Тегами
- D) Камерой

<details><summary>Ответ</summary>

**A.** Условия.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где обычно `AudioListener`?

- A) Нигде
- B) На камере
- C) На каждом звуке
- D) На UI

<details><summary>Ответ</summary>

**B.** Один слушатель.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что в модели после `grounded no`?

- A) `Idle`
- B) Ошибка
- C) `Jump`
- D) `Run`

<details><summary>Ответ</summary>

**C.** Переход из Run.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько дБ у половины ползунка?

- A) −50
- B) 0
- C) −20
- D) Около −6

<details><summary>Ответ</summary>

**D.** 20·log10(0,5).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что происходит при приземлении на бегу в модели?

- A) Сначала `Idle`, потом `Run`
- B) Сразу `Run`
- C) Остаётся `Jump`
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Один переход за кадр.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем `StringToHash`?

- A) Обязательно
- B) Быстрее и меньше ошибок при повторении
- C) Шифрование
- D) Для звука

<details><summary>Ответ</summary>

**B.** Константа.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт маска слоя?

- A) Меняет звук
- B) Ускоряет
- C) Анимирует часть тела
- D) Прячет объект

<details><summary>Ответ</summary>

**C.** Кости.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что мешает отзывчивости?

- A) Хэш
- B) Микшер
- C) Префаб
- D) Exit Time

<details><summary>Ответ</summary>

**D.** Ожидание конца клипа.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему ползунок в 0 ограничивают?

- A) log10(0) бесконечен
- B) Иначе слишком громко
- C) Для памяти
- D) Так быстрее

<details><summary>Ответ</summary>

**A.** Минимум 0,0001 — это −80 дБ.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем хрупки события анимации?

- A) Нельзя остановить
- B) Связаны по имени метода
- C) Не работают в сборке
- D) Замедляют физику

<details><summary>Ответ</summary>

**B.** Компилятор не проверит.
→ [Экспертная](expert.ru.md)

</details>
