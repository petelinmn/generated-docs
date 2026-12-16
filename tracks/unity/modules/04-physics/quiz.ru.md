---
title: "Квиз: физика"
lang: ru
track: unity
kind: module
doc: quiz
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
status: draft
updated: 2026-12-16
---

# Квиз: физика

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает тело подвижным для физики?

- A) Тег
- B) `Rigidbody`
- C) `Transform`
- D) `Renderer`

<details><summary>Ответ</summary>

**B.** Коллайдер задаёт форму.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `Is Trigger`?

- A) Отключает объект
- B) Включает гравитацию
- C) Только сообщает о пересечении
- D) Удваивает массу

<details><summary>Ответ</summary>

**C.** Без отталкивания.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что случилось в модели при 100 м/с?

- A) Обе пропустили
- B) Обе нашли
- C) Ошибка
- D) Дискретная проверка пропустила стену

<details><summary>Ответ</summary>

**D.** Шаг 2 м.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Где применять силу?

- A) `FixedUpdate`
- B) `OnGUI`
- C) `Awake`
- D) `OnDestroy`

<details><summary>Ответ</summary>

**A.** Шаг физики.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какая пара не даёт `OnCollisionEnter`?

- A) Динамичный и кинематический
- B) Статичный и кинематический
- C) Динамичный и статичный
- D) Два динамичных

<details><summary>Ответ</summary>

**B.** Нужен динамичный.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как заменили `velocity`?

- A) `motion`
- B) `impulse`
- C) `linearVelocity`
- D) `speed`

<details><summary>Ответ</summary>

**C.** Unity 6.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что помогает пулям?

- A) Больше треугольников
- B) Выключить гравитацию
- C) `Update`
- D) Лучевая проверка

<details><summary>Ответ</summary>

**D.** Нет прыжка.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Режим по умолчанию?

- A) `Discrete`
- B) `Continuous`
- C) `ContinuousDynamic`
- D) `Speculative`

<details><summary>Ответ</summary>

**A.** Самый дешёвый.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему нельзя менять `transform` динамического тела?

- A) Нет такого свойства
- B) Это телепорт мимо физики
- C) Это медленно всегда
- D) Не компилируется

<details><summary>Ответ</summary>

**B.** Проходит сквозь.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что важно помнить для сети?

- A) Физика не работает
- B) Нужен 2D
- C) Результат физики может различаться
- D) Физика всегда детерминирована

<details><summary>Ответ</summary>

**C.** Нужен авторитет.
→ [Экспертная](expert.ru.md)

</details>
