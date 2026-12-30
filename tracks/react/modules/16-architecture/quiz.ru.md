---
title: "Квиз: Архитектура приложения"
lang: ru
track: react
kind: module
doc: quiz
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Квиз: Архитектура приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где лежит хук корзины при группировке по функциям?

- A) `hooks/useCart.ts`
- B) `features/cart/useCart.ts`
- C) `utils/useCart.ts`
- D) `app/useCart.ts`

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет `cartTotal([{ price: 750, quantity: 2 }, { price: 690, quantity: 1 }])`?

<details><summary>Ответ</summary>

```text
2190
```

</details>

## 3. 🟢 Может ли `shared` импортировать из `features/cart`?

<details><summary>Ответ</summary>

Нет: импорты идут вниз.

</details>

## 4. 🟢 Нужно ли хранить сумму корзины в state?

<details><summary>Ответ</summary>

Нет, она вычисляется из позиций.

</details>

## 5. 🟡 Выберите верное

- [ ] A) Номер страницы каталога удобно хранить в URL.
- [ ] B) Error boundary ловит ошибку в `onClick`.
- [ ] C) Context позволяет подменить API в тесте.
- [ ] D) `lazy` объявляют внутри компонента.

<details><summary>Ответ</summary>

**A, C.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем серверное состояние отличается от локального?

<details><summary>Ключевые пункты ответа</summary>

- источник истины на сервере;
- устаревает;
- нужны кэш, повторы, отмена.

</details>

## 7. 🟡 Что произойдёт без провайдера в `useApi` из примера?

<details><summary>Ответ</summary>

Ошибка `ApiContext is missing`.

</details>

## 8. 🟡 Где поставить границу ошибок?

<details><summary>Ключевые пункты ответа</summary>

- вокруг независимых блоков и маршрутов;
- не только одну на всё приложение.

</details>

## 9. 🔴 Найдите ошибку: `<ApiContext value={{ api }}>` в часто обновляющемся компоненте без компилятора.

<details><summary>Ответ</summary>

Новый объект на каждый рендер перерисовывает всех потребителей.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасен `index.ts`, реэкспортирующий всю функцию?

<details><summary>Ответ</summary>

Циклические зависимости и лишний код в чанках.

</details>
