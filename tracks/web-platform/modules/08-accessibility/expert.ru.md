---
title: "Доступность: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Доступность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Вычисление имени

Порядок источников (упрощённо): `aria-labelledby` → `aria-label` → средства самого HTML (`label`, `alt`, `caption`, `legend`) → содержимое (для ролей, где это разрешено) → `title` и `placeholder`. Пояснение строится отдельно из `aria-describedby`.

## Новое в WCAG 2.2

| Критерий | Суть |
|---|---|
| 2.4.11 Focus Not Obscured | фокус не скрыт за прилипшей шапкой |
| 2.5.7 Dragging Movements | у перетаскивания есть замена щелчком |
| 2.5.8 Target Size | цель не меньше 24×24 пикселей CSS или с отступом |
| 3.3.7 Redundant Entry | не спрашивать повторно введённое |
| 3.3.8 Accessible Authentication | вход без задач на память |

## Подвохи

- `display:none`, `visibility:hidden`, `hidden`, `inert` убирают из дерева; `opacity:0` — нет.
- `clip-path`-приём оставляет текст программам чтения.
- `role="presentation"` на фокусируемом элементе игнорируется.
- Программы чтения в режиме просмотра перехватывают клавиши, поэтому свои горячие клавиши могут не доходить.
- Списки без маркеров в некоторых браузерах теряют роль списка.

## Компромиссы и альтернативы

Готовые доступные компоненты дешевле своих. Автотесты (axe) ловят отсутствующие имена и контраст, но не осмысленность; ручная проверка и тестирование с пользователями незаменимы.

## Code review

Плохо:

```html
<div class="icon-btn" onclick="remove()">×</div>
<span style="color:#aaa">Price includes delivery</span>
<input placeholder="Email">
<style>*:focus { outline: none }</style>
```

Замечания: не кнопка и без имени; контраст 2,3 : 1; нет подписи; нет индикатора фокуса.

Лучше:

```html
<button type="button" aria-label="Remove green tea">×</button>
<span style="color:#595959">Price includes delivery</span>
<label>Email <input type="email" autocomplete="email"></label>
<style>:focus-visible { outline: 3px solid; outline-offset: 2px }</style>
```

## Чек-лист code review

- Пройдёт ли сценарий клавиатурой?
- У всех элементов управления есть имя и роль?
- Виден ли фокус и куда он уходит после действий?
- Достаточен ли контраст?
- Объявляются ли изменения?

## Вопросы с собеседований

**1. Что такое WCAG и уровни?**

<details><summary>Ответ</summary>

Стандарт доступности; A, AA, AAA.

</details>

**2. Первое правило ARIA?**

<details><summary>Ответ</summary>

Не использовать ARIA, если есть элемент HTML.

</details>

**3. Добавляет ли `role="button"` поведение?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. `tabindex` 0, -1, 5?**

<details><summary>Ответ</summary>

В порядке документа; только из скрипта; ломает порядок.

</details>

**5. Как скрыть только визуально?**

<details><summary>Ответ</summary>

Приём visually hidden с `clip-path`.

</details>

**6. Минимальный контраст текста?**

<details><summary>Ответ</summary>

4,5 : 1, крупного — 3 : 1.

</details>

**7. `:focus` против `:focus-visible`?**

<details><summary>Ответ</summary>

Второй — когда индикатор нужен по способу ввода.

</details>

**8. Что такое live region?**

<details><summary>Ответ</summary>

Область, изменения которой объявляются.

</details>

**9. Что делать с фокусом после удаления элемента?**

<details><summary>Ответ</summary>

Перенести на осмысленное соседнее место.

</details>

**10. Почему мало автоматических проверок?**

<details><summary>Ответ</summary>

Они не оценивают смысл имён и удобство.

</details>

**11. Что такое `inert`?**

<details><summary>Ответ</summary>

Отключает поддерево целиком.

</details>

## Шпаргалка

- Клавиатура → фокус → имена → контраст → объявления.

## Связанные материалы

- [Диагностика](../15-performance-diagnostics/overview.ru.md)

## Источники

- [Accessible Name and Description Computation](https://www.w3.org/TR/accname-1.2/)
- [What's New in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/)
