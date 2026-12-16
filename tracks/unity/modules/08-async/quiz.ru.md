---
title: "Квиз: асинхронность"
lang: ru
track: unity
kind: module
doc: quiz
slug: 08-async
part: 2
tags: [unity, coroutine, awaitable, async-await, cancellation]
status: draft
updated: 2026-12-16
---

# Квиз: асинхронность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 В каком потоке работает корутина?

- A) В любом
- B) В главном
- C) В отдельном
- D) В потоке GC

<details><summary>Ответ</summary>

**B.** Это не поток.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `yield return null`?

- A) Бросает исключение
- B) Ждёт секунду
- C) Ждёт следующего кадра
- D) Завершает

<details><summary>Ответ</summary>

**C.** Один кадр.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что случилось с careless в модели?

- A) Отменился
- B) Упал
- C) Не запустился
- D) Выполнился после удаления

<details><summary>Ответ</summary>

**D.** Нет токена.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Чем вернуться в главный поток?

- A) `Awaitable.MainThreadAsync()`
- B) `Task.Run`
- C) `Thread.Sleep`
- D) `Update`

<details><summary>Ответ</summary>

**A.** Явный переход.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем отменить ожидание объекта?

- A) Тегом
- B) `destroyCancellationToken`
- C) `Destroy(null)`
- D) `timeScale`

<details><summary>Ответ</summary>

**B.** Токен.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему нельзя ждать дважды?

- A) Лицензия
- B) Всегда можно
- C) Экземпляры из пула
- D) Ограничение C#

<details><summary>Ответ</summary>

**C.** Переиспользуются.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что вызывать из фонового потока нельзя?

- A) Математику
- B) Свои классы
- C) `List<T>` локальный
- D) API объектов Unity

<details><summary>Ответ</summary>

**D.** Главный поток.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что выведет модель корутин на первом кадре?

- A) `light on (1)` и `door on (1)`
- B) Только light
- C) Обе off
- D) Ничего

<details><summary>Ответ</summary>

**A.** По одному шагу каждой.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем `Task.Delay` отличается для игры?

- A) Работает только в корутине
- B) Не следует игровому времени
- C) Быстрее всегда
- D) Не компилируется

<details><summary>Ответ</summary>

**B.** Пауза не действует.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Где продолжаются обычные `Task`?

- A) В фоне навсегда
- B) В `Awake`
- C) В фазе `Update`
- D) В `LateUpdate` всегда

<details><summary>Ответ</summary>

**C.** По документации порядка.
→ [Экспертная](expert.ru.md)

</details>
