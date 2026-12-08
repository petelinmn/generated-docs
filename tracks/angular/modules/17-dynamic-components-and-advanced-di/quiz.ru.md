---
title: "Квиз: 17 · Динамические компоненты и продвинутое DI"
lang: ru
track: angular
kind: module
doc: quiz
slug: 17-dynamic-components-and-advanced-di
part: 3
tags: [angular, dynamic-components, dependency-injection, content-projection]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 17 · Динамические компоненты и продвинутое DI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `inputBinding('text', this.message)`, где `message` — сигнал:

- A) Связь двусторонняя
- B) Вход следит за сигналом
- C) Значение копируется один раз
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Привязка реактивна.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой объект контекста даст `let-name`?

- A) `$value`
- B) `item`
- C) `$implicit`
- D) `name`

<details><summary>Ответ</summary>

**C.** `let-x` без значения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Компонент создан `createComponent`, но экран не обновляется. Причина:

- A) Нет `NgModule`
- B) Нужен zone.js
- C) Компонент не standalone
- D) Представление не присоединено к `ApplicationRef`

<details><summary>Ответ</summary>

**D.** Нужен `attachView`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Два провайдера одного токена без `multi`:

- A) Действует последний
- B) Массив из двух
- C) Ошибка
- D) Действует первый

<details><summary>Ответ</summary>

**A.** Замена, а не объединение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `ref.destroy()` у компонента из `ViewContainerRef`:

- A) Ничего без `detectChanges`
- B) Убирает его из DOM
- C) Только отписывает выходы
- D) Скрывает стилем

<details><summary>Ответ</summary>

**B.** Уничтожение удаляет представление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Дашборд не должен знать о конкретных виджетах. Что использовать?

- A) Глобальный массив, меняемый из виджетов
- B) Наследование
- C) Multi-провайдер с токеном
- D) `@switch` по именам

<details><summary>Ответ</summary>

**C.** Расширение без правки дашборда.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `providers` в маршруте `admin` видны странице `home`?

- A) Да
- B) Только после посещения admin
- C) Только в разработке
- D) Нет

<details><summary>Ответ</summary>

**D.** Свой инжектор поддерева.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `inject(Tabs)` в `Tab` вне `appTabs` без опций:

- A) Ошибка внедрения
- B) `null`
- C) Новый экземпляр
- D) `undefined`

<details><summary>Ответ</summary>

**A.** Нужен `optional`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что освобождает `child.destroy()` у инжектора окружения?

- A) Ничего
- B) Созданные им сервисы
- C) Весь корневой инжектор
- D) Только токены

<details><summary>Ответ</summary>

**B.** Срабатывают `DestroyRef`.
→ [Экспертная теория](expert.ru.md)

</details>
