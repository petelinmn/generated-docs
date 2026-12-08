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

## 1. 🟢 Номер открытой вкладки нужен одному компоненту. Где хранить?

- A) Корневой сервис
- B) Сигнал в компоненте
- C) Глобальный стор
- D) `localStorage`

<details><summary>Ответ</summary>

**B.** Ближе к использованию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `total` корзины следует:

- A) Считать в `effect`
- B) Запрашивать у сервера на каждый чих
- C) Вычислять через `computed`
- D) Хранить и обновлять вручную

<details><summary>Ответ</summary>

**C.** Производное не может разойтись.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `patchState(store, { filter: 'a' })` меняет:

- A) Всё состояние целиком
- B) Ничего без подписки
- C) Только вычисляемые
- D) Только `filter`

<details><summary>Ответ</summary>

**D.** Частичное обновление.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `patchState` в компоненте над защищённым стором:

- A) Ошибка компиляции
- B) Работает
- C) Тихо игнорируется
- D) Ошибка только в тестах

<details><summary>Ответ</summary>

**A.** `protectedState` по умолчанию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Стор указан в `providers` компонента. Две копии компонента получат:

- A) Корневой
- B) Два стора
- C) Один общий
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Экземпляр на элемент.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `addEntities` с уже существующим `id`:

- A) Дублируется
- B) Ошибка
- C) Прежняя запись остаётся
- D) Заменяется

<details><summary>Ответ</summary>

**C.** Для замены — `setEntity`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `const x = s(); await f(); s.set(x - 1)` при двух параллельных вызовах:

- A) Оба применяются
- B) Ошибка
- C) Второй вызов ждёт
- D) Одно списание теряется

<details><summary>Ответ</summary>

**D.** Нужен `update`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Ошибка запроса без `catchError` внутри `switchMap` в `rxMethod`:

- A) Поток метода завершится
- B) Следующие вызовы работают
- C) Запрос повторится
- D) Состояние откатится

<details><summary>Ответ</summary>

**A.** Ошибка терминальна.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что даёт `unprotected`?

- A) Доступ к приватным методам
- B) Запись в состояние из теста
- C) Отключает типы
- D) Копию стора

<details><summary>Ответ</summary>

**B.** Из пакета `testing`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Фильтр списка должен сохраняться в ссылке. Где его хранить?

- A) В корневом сторе
- B) В cookie
- C) В query-параметрах
- D) В сигнале компонента

<details><summary>Ответ</summary>

**C.** URL — тоже состояние.
→ [Экспертная теория](expert.ru.md)

</details>
