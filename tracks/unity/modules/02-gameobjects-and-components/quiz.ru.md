---
title: "Квиз: gameObject и компоненты"
lang: ru
track: unity
kind: module
doc: quiz
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
status: draft
updated: 2026-12-16
---

# Квиз: gameObject и компоненты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что даёт объекту поведение?

- A) Имя
- B) Тег
- C) Слой
- D) Компоненты

<details><summary>Ответ</summary>

**D.** Композиция.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что меняется у дула при повороте башни?

- A) Мировая позиция
- B) Локальная позиция
- C) Обе
- D) Ничего

<details><summary>Ответ</summary>

**A.** Локальная (3, 0).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где кэшировать компонент?

- A) Нигде
- B) В `Awake`
- C) В каждом `Update`
- D) В `OnDestroy`

<details><summary>Ответ</summary>

**B.** Один раз.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что такое префаб?

- A) Сцена
- B) Материал
- C) Шаблон объекта
- D) Скрипт

<details><summary>Ответ</summary>

**C.** Ассет.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что выведет `enemy is null` в модели?

- A) `True`
- B) Исключение
- C) `null`
- D) `False`

<details><summary>Ответ</summary>

**D.** Ссылка жива.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Когда удаляется объект после `Destroy`?

- A) Позже, не немедленно
- B) Сразу
- C) При смене сцены
- D) Никогда

<details><summary>Ответ</summary>

**A.** Отложенно.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делает выключение родителя?

- A) Меняет их `activeSelf`
- B) Потомки неактивны в иерархии
- C) Удаляет потомков
- D) Ничего

<details><summary>Ответ</summary>

**B.** `activeInHierarchy`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как безопасно проверить объект?

- A) `x ??`
- B) `x is object`
- C) `if (x != null)`
- D) `x?.`

<details><summary>Ответ</summary>

**C.** Перегруженный `==`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему `==` перегружен?

- A) Ради скорости
- B) Так требует C#
- C) Для сериализации
- D) Нативный объект может быть удалён раньше обёртки

<details><summary>Ответ</summary>

**D.** Две стороны.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем заменяют `GetInstanceID()`?

- A) `GetEntityId()`
- B) `GetHashCode()`
- C) `GetType()`
- D) `name`

<details><summary>Ответ</summary>

**A.** EntityId.
→ [Экспертная](expert.ru.md)

</details>
