---
title: "Квиз: Доступность в React"
lang: ru
track: react
kind: module
doc: quiz
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Квиз: Доступность в React

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как связать подпись и поле в JSX?

- A) `<label for>`
- B) `<label htmlFor>` и `id` поля
- C) `placeholder`
- D) `name` у обоих

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```tsx
render(<div onClick={() => {}}>Add to cart</div>);
console.log(screen.queryAllByRole('button').length);
```

<details><summary>Ответ</summary>

```text
0
```

У `div` нет роли кнопки.

</details>

## 3. 🟢 Что даёт `aria-label` на кнопке с текстом?

<details><summary>Ответ</summary>

Заменяет видимый текст в качестве имени.

</details>

## 4. 🟢 Найдите ошибку: `<input placeholder="Email" />`

<details><summary>Ответ</summary>

Нет подписи: `placeholder` исчезает при вводе и не заменяет `<label>`.

</details>

## 5. 🟡 Где окажется фокус после удаления кнопки с фокусом?

<details><summary>Ответ</summary>

В `body`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Живая область должна быть в DOM заранее.
- [ ] B) `tabIndex={-1}` добавляет элемент в обход по Tab.
- [ ] C) `role="alert"` объявляется срочно.
- [ ] D) `getByTestId` — предпочтительный запрос.

<details><summary>Ответ</summary>

**A, C.** `-1` исключает из обхода; `getByTestId` — последний вариант.

</details>

## 7. 🟡 Как сообщить, что товар удалён?

<details><summary>Ключевые пункты ответа</summary>

- постоянно смонтированный `role="status"`;
- смена его текста;
- перенос фокуса на логичное место.

</details>

## 8. 🟡 Почему `useId`, а не `id="email"`?

<details><summary>Ответ</summary>

Два экземпляра компонента дали бы одинаковые `id`.

</details>

## 9. 🔴 Что такое roving tabindex?

<details><summary>Ключевые пункты ответа</summary>

- один элемент с `tabIndex={0}`;
- стрелки переносят фокус;
- в обходе по Tab виджет занимает одно место.

</details>

## 10. 🔴 Можно ли взять `useId` как `key` строки списка?

<details><summary>Ответ</summary>

Нет: `key` должен происходить из данных.
→ [Экспертная теория](expert.ru.md)

</details>
