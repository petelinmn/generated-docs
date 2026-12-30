---
title: "Адаптивная вёрстка: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Адаптивная вёрстка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Контейнерные запросы

`container-type: inline-size` объявляет элемент контейнером: его ширина не может зависеть от содержимого, а потомки могут задавать условия по ней. Сам контейнер своим запросом не стилизуется — только потомки.

```css
.sidebar { container: side / inline-size; }
@container side (width < 300px) { .card img { display: none; } }
.card h3 { font-size: clamp(1rem, 6cqi, 1.5rem); }
```

Имя нужно, когда контейнеры вложены.

## Предпочтения пользователя

```css
:root { color-scheme: light dark; --bg: light-dark(white, #111); --text: light-dark(#111, #eee); }
body { background: var(--bg); color: var(--text); }

@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after { animation-duration: 0.01ms !important; transition-duration: 0.01ms !important; }
}
```

| Условие | Что сообщает |
|---|---|
| `prefers-color-scheme` | светлая или тёмная тема |
| `prefers-reduced-motion` | меньше движения |
| `prefers-contrast` | повышенный контраст |
| `forced-colors` | режим принудительных цветов Windows |

## Ввод

Размер окна не говорит, чем управляют. `(hover: hover)` — есть наведение, `(pointer: coarse)` — указатель неточный, палец. Для пальца цели делают крупнее, а важное не прячут под наведение.

## Безопасные области

На телефонах с вырезом добавляют `viewport-fit=cover` и отступы `env(safe-area-inset-bottom)`.

## Высота на телефоне

Адресная строка сворачивается при прокрутке, поэтому `100vh` может быть выше видимой области. `svh` — при развёрнутых панелях, `lvh` — при свёрнутых, `dvh` — текущая.

## Лучшие практики

- Условия на компоненте — контейнерные, на странице — медиа.
- Размеры шрифта в `rem` внутри `clamp()`.
- Проверять 320px ширины и 200% масштаб.

## Частые ошибки

- ❌ Дать контейнеру `inline-size` и ждать ширины по содержимому: элемент в ряду flex может схлопнуться.
- ❌ Дублировать точки перелома числами по всему проекту.

## Связанные материалы

- [Доступность](../08-accessibility/overview.ru.md)

## Источники

- [MDN: prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@media/prefers-reduced-motion)
- [MDN: light-dark()](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Values/color_value/light-dark)
- [web.dev: The large, small, and dynamic viewport units](https://web.dev/blog/viewport-units)
