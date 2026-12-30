---
title: "Анимации и переходы: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Анимации и переходы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Web Animations API

```js
const anim = dot.animate([{ transform: 'translateX(0)' }, { transform: 'translateX(100px)' }], { duration: 100, fill: 'forwards' });
anim.finished.then(() => console.log('WAAPI done ' + getComputedStyle(dot).transform));
```

```text
WAAPI done matrix(1, 0, 0, 1, 100, 0)
```

Значения можно вычислить на лету. `fill: 'forwards'` удерживает конец; чтобы закрепить стиль и освободить анимацию, вызывают `commitStyles()` и `cancel()`.

## Изменения внутри одной задачи

```js
box.style.display = 'none'; box.classList.remove('wide'); box.style.display = '';
console.log('from display:none animations=' + box.getAnimations().length);
```

```text
from display:none animations=1
```

Браузер не увидел `display: none`: стили между строками не вычислялись. Для него ширина просто изменилась с 300 на 100, и начался переход.

## Появление и исчезновение

```css
.toast {
  transition: opacity 200ms, display 200ms allow-discrete, overlay 200ms allow-discrete;
  opacity: 0; display: none;
}
.toast.open { opacity: 1; display: block; @starting-style { opacity: 0; } }
```

`@starting-style` задаёт состояние, из которого начинать появляющемуся элементу; `allow-discrete` откладывает переключение `display` до конца исчезновения.

## Переходы видов

```js
if (document.startViewTransition) document.startViewTransition(() => renderProductPage());
else renderProductPage();
```

Браузер снимает старый вид, выполняет изменение и плавно переходит к новому. `view-transition-name` связывает элементы «до» и «после». Проверяйте поддержку.

## Анимации от прокрутки

`animation-timeline: view()` привязывает ход анимации к положению прокрутки без обработчиков в скрипте. Поддержка есть не во всех браузерах.

## Лучшие практики

- Перечислять анимируемые свойства явно.
- Ждать `finished` или `transitionend`, а не таймер.
- Длительности и кривые — в переменных.

## Частые ошибки

- ❌ `transitionend` не придёт, если переход не начался или прерван.
- ❌ `will-change` на всех карточках.

## Связанные материалы

- [Рендеринг](../09-browser-rendering/overview.ru.md)

## Источники

- [MDN: @starting-style](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@starting-style)
- [MDN: View Transition API](https://developer.mozilla.org/en-US/docs/Web/API/View_Transition_API)
