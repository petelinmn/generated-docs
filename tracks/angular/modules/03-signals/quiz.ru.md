---
title: "Квиз: 03 · Сигналы"
lang: ru
track: angular
kind: module
doc: quiz
slug: 03-signals
part: 1
tags: [angular, signals, reactivity]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 03 · Сигналы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `quantity.set(5)` и `total` — `computed`. Когда он пересчитается?

- A) По таймеру
- B) При следующем чтении
- C) Сразу внутри `set`
- D) Никогда

<details><summary>Ответ</summary>

**B.** Ленивое вычисление.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `items().push(x)`:

- A) Бросит ошибку
- B) Пересчитает `computed`
- C) Никого не уведомит
- D) Обновит шаблон

<details><summary>Ответ</summary>

**C.** Ссылка та же.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Два `set` подряд до запуска эффекта. Эффект выполнится:

- A) Дважды
- B) Трижды
- C) Ни разу
- D) Один раз с последним значением

<details><summary>Ответ</summary>

**D.** Асинхронный запуск.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `computed(() => flag() ? a() : 0)`, `flag` ложен, меняется `a`:

- A) Пересчёта не будет
- B) Будет
- C) Ошибка
- D) Вернёт `a`

<details><summary>Ответ</summary>

**A.** `a` не прочитан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `effect` вне контекста внедрения без `injector`:

- A) Выполняется синхронно
- B) Бросает ошибку
- C) Работает вечно
- D) Игнорируется

<details><summary>Ответ</summary>

**B.** Нужен инжектор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нужно значение по умолчанию из списка, которое пользователь меняет:

- A) `effect` с `signal`
- B) `untracked`
- C) `linkedSignal`
- D) `computed`

<details><summary>Ответ</summary>

**C.** Записываемое производное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `previous.value` в `computation` — это:

- A) Прошлое значение источника
- B) Начальное значение
- C) Номер вычисления
- D) Прошлое значение самого `linkedSignal`

<details><summary>Ответ</summary>

**D.** `previous.source` — источник.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `effect(async () => { await x; read(s()); })`: изменение `s`

- A) Не перезапустит эффект
- B) Перезапустит
- C) Бросит ошибку
- D) Отменит `await`

<details><summary>Ответ</summary>

**A.** Контекст только синхронный.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что делает `equal`?

- A) Замораживает значение
- B) Решает, считать ли значение изменившимся
- C) Копирует объект
- D) Сравнивает два сигнала

<details><summary>Ответ</summary>

**B.** Равные игнорируются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `asReadonly()` защищает массив внутри от `push`?

- A) Только в dev-режиме
- B) Только для примитивов и массивов
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Убирает лишь методы записи.
→ [Экспертная теория](expert.ru.md)

</details>
