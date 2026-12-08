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

## 1. 🟢 Три известных варианта карточки. Что проще всего?

- A) Свой инжектор
- B) `@switch`
- C) `createComponent`
- D) `NgComponentOutlet` с реестром

<details><summary>Ответ</summary>

**B.** Динамика не нужна.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `inputBinding('text', this.message)`, где `message` — сигнал:

- A) Ошибка
- B) Связь двусторонняя
- C) Вход следит за сигналом
- D) Значение копируется один раз

<details><summary>Ответ</summary>

**C.** Привязка реактивна.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой объект контекста даст `let-name`?

- A) `name`
- B) `$value`
- C) `item`
- D) `$implicit`

<details><summary>Ответ</summary>

**D.** `let-x` без значения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Компонент создан `createComponent`, но экран не обновляется. Причина:

- A) Представление не присоединено к `ApplicationRef`
- B) Нет `NgModule`
- C) Нужен zone.js
- D) Компонент не standalone

<details><summary>Ответ</summary>

**A.** Нужен `attachView`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Два провайдера одного токена без `multi`:

- A) Действует первый
- B) Действует последний
- C) Массив из двух
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Замена, а не объединение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `ref.destroy()` у компонента из `ViewContainerRef`:

- A) Скрывает стилем
- B) Ничего без `detectChanges`
- C) Убирает его из DOM
- D) Только отписывает выходы

<details><summary>Ответ</summary>

**C.** Уничтожение удаляет представление.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Дашборд не должен знать о конкретных виджетах. Что использовать?

- A) `@switch` по именам
- B) Глобальный массив, меняемый из виджетов
- C) Наследование
- D) Multi-провайдер с токеном

<details><summary>Ответ</summary>

**D.** Расширение без правки дашборда.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `providers` в маршруте `admin` видны странице `home`?

- A) Нет
- B) Да
- C) Только после посещения admin
- D) Только в разработке

<details><summary>Ответ</summary>

**A.** Свой инжектор поддерева.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `inject(Tabs)` в `Tab` вне `appTabs` без опций:

- A) `undefined`
- B) Ошибка внедрения
- C) `null`
- D) Новый экземпляр

<details><summary>Ответ</summary>

**B.** Нужен `optional`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что освобождает `child.destroy()` у инжектора окружения?

- A) Только токены
- B) Ничего
- C) Созданные им сервисы
- D) Весь корневой инжектор

<details><summary>Ответ</summary>

**C.** Срабатывают `DestroyRef`.
→ [Экспертная теория](expert.ru.md)

</details>
