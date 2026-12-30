---
title: "Доступность в React: экспертная теория"
lang: ru
track: react
kind: module
doc: expert
slug: 10b-accessibility
part: 2
tags: [react, accessibility, aria, focus-management, testing-library]
versions: "React 19.3, Testing Library"
status: draft
updated: 2026-12-29
---

# Доступность в React: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

React не вмешивается в доступность: атрибуты `aria-*` и `data-*` передаются в DOM под своими именами. `useId` строит идентификатор из положения компонента в дереве, поэтому он совпадает на сервере и клиенте при гидратации.

## Справочник

| Что | В React |
|---|---|
| `for` | `htmlFor` |
| `tabindex` | `tabIndex` |
| `aria-*` | так же, с дефисом |
| `autofocus` | `autoFocus` (React вызывает `focus()` при монтировании) |
| идентификаторы | `useId`, общий префикс для связанных |
| модальность | `<dialog>`, `showModal()` из эффекта или обработчика |
| заголовок вкладки | `<title>` в компоненте |

Правила ARIA: предпочитать HTML-элемент; не менять его семантику без нужды; всё интерактивное доступно с клавиатуры; не скрывать фокусируемое; у интерактивного есть имя.

## Составные виджеты

Вкладки, меню и listbox управляются стрелками: в обходе по Tab участвует один элемент. Приём называется roving tabindex: у активного `tabIndex={0}`, у остальных `-1`, стрелки меняют активный и вызывают `focus()`.

## Подвохи

### useId не для ключей

`useId` связывает атрибуты. Для `key` в списке нужен идентификатор из данных.

### Условная живая область

`{message && <p role="status">{message}</p>}` монтирует область вместе с текстом — объявление ненадёжно.

### aria-label на div

У элемента без роли имя из `aria-label` диктор обычно не читает. Нужна роль или настоящий элемент.

## Пример code review

```tsx
function Product() {
  return (
    <div className="card" onClick={() => open()}>
      <img src="/tea.jpg" />
      <div onClick={() => add()}>Buy</div>
    </div>
  );
}
```

Замечания: картинка без `alt`; клики на `div` недоступны с клавиатуры; вложенные обработчики дают двойное действие.

```tsx
function Product() {
  return (
    <article className="card">
      <img src="/tea.jpg" alt="" />
      <h2><a href="/tea/green">Green tea</a></h2>
      <button type="button" onClick={() => add()}>Add green tea to cart</button>
    </article>
  );
}
```

## Чек-лист code review

- [ ] Действия — `button`, переходы — `a`.
- [ ] У каждого поля и кнопки есть имя.
- [ ] `id` не зашиты строками в переиспользуемых компонентах.
- [ ] После удаления или закрытия фокус не теряется.
- [ ] Асинхронный результат объявляется.
- [ ] Тесты ищут по роли и имени.

## Компромиссы и альтернативы

Нативные элементы надёжнее, но хуже стилизуются. Headless-библиотеки дают поведение без вида ценой зависимости. Своя реализация виджета по APG — самый дорогой путь.

## Вопросы с собеседований

**1. Чем `<button>` лучше `<div onClick>`?**

<details><summary>Ответ</summary>

Роль, фокус, Enter и Space, `disabled`.

</details>

**2. Зачем `useId`, а не счётчик?**

<details><summary>Ответ</summary>

Совпадает на сервере и клиенте и не зависит от порядка выполнения.

</details>

**3. Что такое accessible name?**

<details><summary>Ответ</summary>

Имя узла в дереве доступности: из `aria-labelledby`, `aria-label`, подписи или содержимого.

</details>

**4. Когда `tabIndex={-1}`?**

<details><summary>Ответ</summary>

Для программного фокуса без участия в обходе.

</details>

**5. `status` и `alert`?**

<details><summary>Ответ</summary>

Вежливое и срочное объявление.

</details>

**6. Что происходит с фокусом при удалении элемента?**

<details><summary>Ответ</summary>

Уходит в `body`.

</details>

**7. Найдёт ли `getByRole('button')` кликабельный `div`?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что даёт `showModal()`?**

<details><summary>Ответ</summary>

Модальность: остальная страница неактивна, Escape закрывает.

</details>

**9. Ловит ли axe все проблемы?**

<details><summary>Ответ</summary>

Нет: не проверит смысл имён и порядок фокуса.

</details>

**10. Как объявить смену маршрута?**

<details><summary>Ответ</summary>

Сменить заголовок документа и перенести фокус на заголовок страницы.

</details>

## Шпаргалка

- Сначала HTML, потом ARIA.
- Имя, роль, состояние.
- Фокус и объявления — забота приложения.

## Связанные материалы

- [Тестирование](../10-testing/expert.ru.md)

## Источники

- [ARIA in HTML](https://www.w3.org/TR/html-aria/)
- [APG: keyboard interface](https://www.w3.org/WAI/ARIA/apg/practices/keyboard-interface/)
- [react.dev: common props](https://react.dev/reference/react-dom/components/common)
