---
title: "Анимации и переходы: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Анимации и переходы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-css-cascade-and-selectors/overview.ru.md), [модуль 09](../09-browser-rendering/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Покупатель нажимает «В корзину», и счётчик в углу молча меняется — многие этого не замечают и нажимают ещё раз. Короткое движение объясняет, что произошло. Но движение, сделанное через ширину и отступы, дёргается, а некоторым людям от него плохо.

К концу модуля читатель может добавить переход и анимацию, выбрать дешёвые свойства, дождаться конца анимации и учесть настройку движения.

## Модель

Переход (transition) — лифт: сказали этаж, он плавно доехал из текущего. Анимация (animation) — танец по нотам: шаги расписаны заранее и не зависят от того, что было.

```mermaid
flowchart LR
  A["state A"] -->|property changes| T["transition: interpolate A to B"]
  T --> B["state B"]
  K["@keyframes: 0% ... 100%"] --> AN["animation: plays the script"]
```

## Основные понятия

**Интерполяция** — вычисление промежуточных значений между начальным и конечным: на середине пути от 100 до 300 пикселей ширина равна 200. Без неё изменение стиля происходит мгновенно, и глаз не видит, что и откуда переместилось. Интерполировать можно числа, длины и цвета; между словами вроде `block` и `none` промежуточного значения нет.

**Кадр** — одно обновление картинки на экране. При частоте 60 Гц на кадр приходится около 16 мс, и всё, что браузер делает ради анимации, должно уложиться в это время. Если не уложилось, кадр пропускается, и движение выглядит рывками.

**Ключевой кадр** (keyframe) — заданное состояние в определённой точке анимации: `from`, `to` или проценты. Описываются только опорные точки, остальное браузер вычисляет сам. Точек может быть сколько угодно: например, увеличить значок на середине и вернуть к концу.

**Композитор** — часть браузера, которая складывает готовые слои в картинку. Сдвинуть, повернуть или сделать прозрачнее уже нарисованный слой она может без повторной раскладки и отрисовки, поэтому `transform` и `opacity` обходятся дёшево, даже когда страница занята.

**Настройка «меньше движения»** включается в операционной системе людьми, у которых крупные перемещения на экране вызывают головокружение или тошноту, а также теми, кому они просто мешают. Сайт узнаёт о ней медиазапросом `prefers-reduced-motion`. Речь не о том, чтобы убрать любую обратную связь: смену цвета и мягкое появление обычно оставляют.

## Переход

```css
.cart-badge { transition: transform 200ms ease-out; }
.cart-badge.bump { transform: scale(1.4); }
```

Четыре части: свойство, длительность, функция времени (timing function), задержка. Функция времени задаёт темп: `linear` — равномерно, `ease-out` — быстро в начале и мягко в конце (хорошо для отклика на действие), `steps(5)` — скачками.

## Анимация по кадрам

```css
@keyframes pulse { from { opacity: 1; } to { opacity: 0.2; } }
.dot.on { animation: pulse 100ms linear 2 alternate; }
```

`2` — число повторов (`infinite` — бесконечно), `alternate` — туда и обратно, `animation-fill-mode: forwards` — оставить последний кадр.

## Что видит скрипт

```html
<!doctype html>
<meta charset="utf-8">
<style>
  #box { width: 100px; transition: width 200ms linear, opacity 200ms; }
  #box.wide { width: 300px; }
  @keyframes pulse { from { opacity: 1; } to { opacity: 0.2; } }
  #dot.on { animation: pulse 100ms linear 2 alternate; }
</style>
<div id="box">box</div><div id="dot">dot</div>
<script>
const box = document.querySelector('#box'), dot = document.querySelector('#dot');
const w = () => Math.round(parseFloat(getComputedStyle(box).width));
for (const t of ['transitionrun', 'transitionend']) box.addEventListener(t, e => console.log(`${t} ${e.propertyName} width=${w()}`));
for (const t of ['animationstart', 'animationiteration', 'animationend']) dot.addEventListener(t, () => console.log(t));
box.offsetWidth; // the starting style must be computed first
box.classList.add('wide');
const [a] = box.getAnimations();
console.log(`animations=${box.getAnimations().length} ${a.constructor.name} state=${a.playState} width=${w()}`);
a.pause(); a.currentTime = 100;
console.log(`at 100ms: width=${w()}`);
a.play();
a.finished.then(() => { console.log('finished promise'); dot.classList.add('on'); });
</script>
```

```text
animations=1 CSSTransition state=running width=100
at 100ms: width=200
transitionrun width width=200
finished promise
transitionend width width=300
animationstart
animationiteration
animationend
```

Разбор:

- Сразу после добавления класса ширина ещё 100: переход только начался.
- Переход — это объект анимации: его можно остановить и перемотать. На середине (100 из 200 мс) ширина 200.
- События приходят асинхронно, отдельно от строки кода, которая их вызвала.
- `opacity` объявлена в `transition`, но не менялась — перехода нет.
- Две итерации дают одно событие `animationiteration`.
- Строка `box.offsetWidth` обязательна: без неё у элемента ещё нет вычисленного начального стиля, переход не возникает и `a` остаётся `undefined`.

## Что анимировать

Один и тот же видимый эффект можно получить сдвигом и изменением ширины. Счётчик раскладок за односекундный переход:

```text
transform transition: layouts=1
width transition: layouts on every frame (more than 10)
```

`transform` и `opacity` не требуют [раскладки](../09-browser-rendering/basics.ru.md) и выполняются композитором. `width`, `height`, `top`, `margin` пересчитывают раскладку на каждом кадре.

## Меньше движения

```css
@media (prefers-reduced-motion: reduce) {
  .cart-badge { transition: none; }
}
```

Крупные перемещения и масштабирование заменяют плавным изменением прозрачности или убирают.

## Когда что использовать

| Задача | Подходит |
|---|---|
| отклик на наведение, открытие панели | `transition` |
| индикатор загрузки, повторяющееся движение | `@keyframes` |
| управление из скрипта, расчётные значения | `element.animate()` |
| смена вида страницы | View Transitions |
| физика, игра, рисование | `requestAnimationFrame` и canvas |

Отклик на действие обычно занимает 100–300 мс: дольше — кажется медленным.

## Попробуйте сами

<details>
<summary>Удалите строку <code>box.offsetWidth</code>.</summary>

Ширина станет 300 сразу, без перехода, а обращение `a.constructor` вызовет ошибку.

</details>

<details>
<summary>Замените <code>linear</code> на <code>ease-out</code> и посмотрите ширину на 100 мс.</summary>

Она будет больше 200: большая часть пути проходится в начале.

</details>

<details>
<summary>Добавьте <code>animation-fill-mode: forwards</code>.</summary>

При чётном числе повторов с `alternate` последний кадр совпадает с `from`, точка останется непрозрачной.

</details>

## Ошибки новичка

- ❌ `transition: all` — анимируется и то, что не задумано.
- ❌ Движение через `left` и `width`.
- ❌ Ждать конца через `setTimeout` с длительностью, продублированной в скрипте.
- ❌ Забыть о `prefers-reduced-motion`.

## Итоги

- Переход реагирует на изменение, анимация играет сценарий.
- `transform` и `opacity` — самые дешёвые.
- `getAnimations()` и `finished` дают управление.
- Движение — по желанию пользователя.

**Дальше:** стилей стало много, и они начали мешать друг другу, — [модуль 13](../13-css-architecture/overview.ru.md). Переходы видов — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Доступность](../08-accessibility/overview.ru.md)

## Источники

- [MDN: Using CSS transitions](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Transitions/Using)
- [MDN: Web Animations API](https://developer.mozilla.org/en-US/docs/Web/API/Web_Animations_API)
- [web.dev: Animations guide](https://web.dev/articles/animations-guide)
