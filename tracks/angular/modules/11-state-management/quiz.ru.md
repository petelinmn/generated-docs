---
title: "Квиз: 11 · Управление состоянием"
lang: ru
track: angular
kind: module
doc: quiz
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 11 · Управление состоянием

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `total` корзины следует:

- A) Запрашивать у сервера на каждый чих
- B) Вычислять через `computed`
- C) Хранить и обновлять вручную
- D) Считать в `effect`

<details><summary>Ответ</summary>

**B.** Производное не может разойтись.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `patchState(store, { filter: 'a' })` меняет:

- A) Ничего без подписки
- B) Только вычисляемые
- C) Только `filter`
- D) Всё состояние целиком

<details><summary>Ответ</summary>

**C.** Частичное обновление.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `patchState` в компоненте над защищённым стором:

- A) Работает
- B) Тихо игнорируется
- C) Ошибка только в тестах
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**D.** `protectedState` по умолчанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Стор указан в `providers` компонента. Две копии компонента получат:

- A) Два стора
- B) Один общий
- C) Ошибку
- D) Корневой

<details><summary>Ответ</summary>

**A.** Экземпляр на элемент.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `addEntities` с уже существующим `id`:

- A) Ошибка
- B) Прежняя запись остаётся
- C) Заменяется
- D) Дублируется

<details><summary>Ответ</summary>

**B.** Для замены — `setEntity`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `const x = s(); await f(); s.set(x - 1)` при двух параллельных вызовах:

- A) Ошибка
- B) Второй вызов ждёт
- C) Одно списание теряется
- D) Оба применяются

<details><summary>Ответ</summary>

**C.** Нужен `update`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Ошибка запроса без `catchError` внутри `switchMap` в `rxMethod`:

- A) Следующие вызовы работают
- B) Запрос повторится
- C) Состояние откатится
- D) Поток метода завершится

<details><summary>Ответ</summary>

**D.** Ошибка терминальна.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что даёт `unprotected`?

- A) Запись в состояние из теста
- B) Отключает типы
- C) Копию стора
- D) Доступ к приватным методам

<details><summary>Ответ</summary>

**A.** Из пакета `testing`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Фильтр списка должен сохраняться в ссылке. Где его хранить?

- A) В cookie
- B) В query-параметрах
- C) В сигнале компонента
- D) В корневом сторе

<details><summary>Ответ</summary>

**B.** URL — тоже состояние.
→ [Экспертная теория](expert.ru.md)

</details>
