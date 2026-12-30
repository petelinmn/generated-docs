---
title: "Квиз: Семантика HTML"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Квиз: Семантика HTML

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем разметить «Добавить в корзину»?

- A) `div` с `onclick`
- B) `a href="#"`
- C) `button type="button"`
- D) `span role="link"`

<details><summary>Ответ</summary>

**C.** Кнопка получает фокус и клавиатуру без скрипта.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько видимых `main` должно быть на странице?

<details><summary>Ответ</summary>

Один.

</details>

## 3. 🟢 Для чего нужны уровни заголовков?

<details><summary>Ответ</summary>

Оглавление страницы и навигация по нему.

</details>

## 4. 🟢 Что писать в `alt` декоративной картинки?

<details><summary>Ответ</summary>

Пустую строку: `alt=""`.

</details>

## 5. 🟡 Что окажется в `returnValue`, если модальный диалог закрыли клавишей Esc (раньше его не закрывали кнопкой)?

<details><summary>Ответ</summary>

Пустая строка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Куда вернётся фокус после закрытия диалога?

<details><summary>Ответ</summary>

На элемент, открывший его.

</details>

## 7. 🟡 Выберите верное про popover

- [ ] A) Открывается кнопкой с `popovertarget` без скрипта.
- [ ] B) Блокирует остальную страницу.
- [ ] C) Закрывается по Esc.
- [ ] D) Требует `showModal()`.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 8. 🟡 Найдите ошибку

```html
<form><button id="filter">Show filters</button></form>
```

<details><summary>Ответ</summary>

Нет `type="button"`: нажатие отправит форму.

</details>

## 9. 🔴 Какой DOM даст `<p>a<div>b</div></p>`?

<details><summary>Ответ</summary>

`<p>a</p><div>b</div><p></p>`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда `section` становится ориентиром `region`?

<details><summary>Ключевые пункты ответа</summary>

- у него есть доступное имя;
- например, `aria-label` или `aria-labelledby`.

</details>
