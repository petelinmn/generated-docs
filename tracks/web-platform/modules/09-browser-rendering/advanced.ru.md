---
title: "Рендеринг в браузере: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Рендеринг в браузере: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Разбиение долгой работы

```js
async function processAll(items) {
  let last = performance.now();
  for (const item of items) {
    process(item);
    if (performance.now() - last > 30) {
      await (globalThis.scheduler?.yield?.() ?? new Promise(r => setTimeout(r)));
      last = performance.now();
    }
  }
}
```

`scheduler.yield()` отдаёт управление и возвращается с приоритетом; `setTimeout` — запасной вариант. Микрозадача не подходит: все микрозадачи выполняются до кадра.

| Инструмент | Когда |
|---|---|
| `requestAnimationFrame` | визуальное обновление |
| `requestIdleCallback` | неважная работа в простое |
| `scheduler.postTask` | задачи с приоритетом |
| Web Worker | вычисления без DOM |

## Слои и композиция

Элемент с `will-change: transform`, 3D-преобразованием или идущей анимацией `transform`/`opacity` обычно получает свой слой. Его движение выполняет поток композиции, и оно не останавливается при занятом главном потоке. Слои стоят памяти; `will-change` на всём подряд вредит.

## Сужение области работы

```css
.card { contain: layout paint; }
.row  { content-visibility: auto; contain-intrinsic-size: auto 80px; }
```

`contain` обещает, что изменения внутри не затронут остальное. `content-visibility: auto` пропускает раскладку и отрисовку за экраном; `contain-intrinsic-size` задаёт ожидаемый размер, чтобы прокрутка не прыгала.

## Наблюдатели

`IntersectionObserver` и `ResizeObserver` сообщают об изменениях после раскладки и не заставляют считать её заново.

## Слушатели прокрутки

`addEventListener('touchstart', handler, { passive: true })` обещает не вызывать `preventDefault`, и прокрутка не ждёт обработчик.

## Лучшие практики

- Мерить на слабом устройстве или с замедлением CPU.
- Меньше узлов в DOM.
- Изменения классами пачкой, а не стилями по одному свойству.

## Частые ошибки

- ❌ Дробить работу через `Promise.then`.
- ❌ `will-change` навсегда.

## Связанные материалы

- [Анимации](../12-animations/overview.ru.md)

## Источники

- [web.dev: Optimize long tasks](https://web.dev/articles/optimize-long-tasks)
- [MDN: content-visibility](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/content-visibility)
