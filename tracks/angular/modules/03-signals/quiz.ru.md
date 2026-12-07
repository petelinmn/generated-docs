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
updated: 2026-12-07
---

# Квиз: 03 · Сигналы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `items().push(x)`:

- A) Пересчитает `computed`
- B) Никого не уведомит
- C) Обновит шаблон
- D) Бросит ошибку

<details><summary>Ответ</summary>

**B.** Ссылка та же.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Два `set` подряд до запуска эффекта. Эффект выполнится:

- A) Трижды
- B) Ни разу
- C) Один раз с последним значением
- D) Дважды

<details><summary>Ответ</summary>

**C.** Асинхронный запуск.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `computed(() => flag() ? a() : 0)`, `flag` ложен, меняется `a`:

- A) Будет
- B) Ошибка
- C) Вернёт `a`
- D) Пересчёта не будет

<details><summary>Ответ</summary>

**D.** `a` не прочитан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `effect` вне контекста внедрения без `injector`:

- A) Бросает ошибку
- B) Работает вечно
- C) Игнорируется
- D) Выполняется синхронно

<details><summary>Ответ</summary>

**A.** Нужен инжектор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Нужно значение по умолчанию из списка, которое пользователь меняет:

- A) `untracked`
- B) `linkedSignal`
- C) `computed`
- D) `effect` с `signal`

<details><summary>Ответ</summary>

**B.** Записываемое производное.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `previous.value` в `computation` — это:

- A) Начальное значение
- B) Номер вычисления
- C) Прошлое значение самого `linkedSignal`
- D) Прошлое значение источника

<details><summary>Ответ</summary>

**C.** `previous.source` — источник.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `effect(async () => { await x; read(s()); })`: изменение `s`

- A) Перезапустит
- B) Бросит ошибку
- C) Отменит `await`
- D) Не перезапустит эффект

<details><summary>Ответ</summary>

**D.** Контекст только синхронный.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что делает `equal`?

- A) Решает, считать ли значение изменившимся
- B) Копирует объект
- C) Сравнивает два сигнала
- D) Замораживает значение

<details><summary>Ответ</summary>

**A.** Равные игнорируются.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `asReadonly()` защищает массив внутри от `push`?

- A) Только для примитивов и массивов
- B) Нет
- C) Да
- D) Только в dev-режиме

<details><summary>Ответ</summary>

**B.** Убирает лишь методы записи.
→ [Экспертная теория](expert.ru.md)

</details>
