---
title: "Квиз: данные и архитектура"
lang: ru
track: unity
kind: module
doc: quiz
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
status: draft
updated: 2026-12-16
---

# Квиз: данные и архитектура

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранить общие параметры врагов?

- A) В статике
- B) В имени объекта
- C) В `ScriptableObject`
- D) В каждом враге отдельно

<details><summary>Ответ</summary>

**C.** Один источник.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где хранить текущее здоровье?

- A) В общем ассете
- B) В теге
- C) В шейдере
- D) В экземпляре

<details><summary>Ответ</summary>

**D.** Иначе общее.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что увидел второй враг после записи в ассет?

- A) Новый максимум
- B) Старый
- C) Ошибку
- D) Ноль

<details><summary>Ответ</summary>

**A.** Ассет общий.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько обработчиков осталось в модели?

- A) Два
- B) Три
- C) Один
- D) Ноль

<details><summary>Ответ</summary>

**B.** Не отписались.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Где отписываться?

- A) `Update`
- B) Нигде
- C) `OnDisable`
- D) `Awake`

<details><summary>Ответ</summary>

**C.** Симметрия.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что лучше для связи внутри префаба?

- A) `GameObject.Find`
- B) Статика
- C) Тег
- D) Поле в инспекторе

<details><summary>Ответ</summary>

**D.** Явно.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как сделать копию данных на игру?

- A) `Instantiate(data)`
- B) Присваиванием ссылки
- C) `Destroy`
- D) `Find`

<details><summary>Ответ</summary>

**A.** Отдельный объект.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему логику выносят из `MonoBehaviour`?

- A) Для звука
- B) Тестировать без сцены
- C) Ради графики
- D) Чтобы убрать C#

<details><summary>Ответ</summary>

**B.** Простые классы.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем опасно статическое событие без перезагрузки домена?

- A) Не компилируется
- B) Замедляет рендер
- C) Подписки переживают запуск Play
- D) Не вызывается

<details><summary>Ответ</summary>

**C.** Сбрасывайте.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Минус событийных ассетов?

- A) Нельзя сериализовать
- B) Работают только в редакторе
- C) Нельзя отписаться
- D) Связи хуже видны в коде

<details><summary>Ответ</summary>

**D.** Компромисс.
→ [Экспертная](expert.ru.md)

</details>
