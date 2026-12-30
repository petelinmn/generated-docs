---
title: "Доступность: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Доступность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Правила ARIA

ARIA (Accessible Rich Internet Applications) — атрибуты, уточняющие роли, состояния и связи. Правила:

1. Есть элемент HTML — используйте его.
2. Не меняйте смысл элемента без нужды.
3. Всё с `role` должно управляться клавиатурой.
4. Не прячьте фокусируемое через `aria-hidden`.
5. У интерактивного элемента есть имя.

| Атрибут | Для чего |
|---|---|
| `aria-label`, `aria-labelledby` | имя |
| `aria-describedby` | пояснение |
| `aria-expanded`, `aria-pressed`, `aria-selected`, `aria-current` | состояние |
| `aria-controls` | связь с управляемым блоком |
| `aria-invalid`, `aria-errormessage` | ошибка поля |
| `aria-live` | объявление изменений |

Состояние обновляет скрипт: `button.setAttribute('aria-expanded', String(open))`.

## Динамические сообщения

Изменение в другом месте страницы программа чтения не заметит без живой области (live region).

```html
<div role="status" id="live"></div>
<script>document.querySelector('#live').textContent = 'Green tea added to cart';</script>
```

`role="status"` объявляет вежливо, дождавшись паузы; `role="alert"` перебивает. Контейнер должен уже быть в дереве до изменения текста.

## Управление фокусом

| Ситуация | Куда фокус |
|---|---|
| открыт диалог | внутрь; `dialog.showModal()` делает это сам |
| закрыт диалог | на вызвавшую кнопку |
| удалён элемент списка | на соседний или заголовок списка |
| переход внутри одностраничного приложения | на заголовок нового вида (`tabindex="-1"`, `focus()`) и смена `document.title` |

Ссылка «Skip to content» в начале страницы позволяет миновать меню.

## Составные виджеты

Вкладки, меню и списки выбора следуют шаблонам WAI-ARIA Authoring Practices: `Tab` входит в группу одним шагом, стрелки перемещают внутри (roving tabindex: у активного `0`, у прочих `-1`).

## Движение и время

Уважайте `prefers-reduced-motion`; не заставляйте успевать: сообщения не исчезают слишком быстро, ничто не мигает чаще трёх раз в секунду.

## Лучшие практики

- Проверять доступность в ревью и тестах, а не перед релизом.
- В тестах искать элементы по роли и имени: тест заодно проверяет доступность.
- Видимый текст кнопки должен входить в её доступное имя (голосовое управление).

## Частые ошибки

- ❌ `aria-label` на `div` без роли — имя не объявляется надёжно.
- ❌ Живая область, создаваемая вместе с сообщением.
- ❌ `role="menu"` для обычной навигации.

## Связанные материалы

- [Семантика HTML](../02-html-semantics/overview.ru.md)

## Источники

- [WAI-ARIA Authoring Practices](https://www.w3.org/WAI/ARIA/apg/)
- [MDN: ARIA live regions](https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Guides/Live_regions)
