---
title: "Блочная модель и поток: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Блочная модель и поток: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Контекст наложения

Кто окажется сверху, решает не только `z-index`.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  div { position: absolute; width: 100px; height: 100px; }
  #header { z-index: 1; top: 0; left: 0; background: #ccc; }
  #menu { z-index: 9999; top: 0; left: 0; background: #900; width: 50px; height: 50px; }
  #modal { z-index: 2; top: 0; left: 0; background: #090; }
</style>
<div id="header"><div id="menu">menu</div></div>
<div id="modal">modal</div>
<script>
const top1 = () => document.elementFromPoint(20, 20).id;
console.log('on top: ' + top1());
document.querySelector('#header').style.zIndex = 'auto';
console.log('header z-index auto, on top: ' + top1());
document.querySelector('#header').style.opacity = '0.99';
console.log('header opacity .99, on top: ' + top1());
</script>
```

```text
on top: modal
header z-index auto, on top: menu
header opacity .99, on top: modal
```

`#header` с `z-index: 1` создаёт контекст наложения (stacking context): его дети сравниваются между собой, а наружу выходит единица. 9999 у меню не помогает. Без `z-index` контекста нет, и меню соревнуется с окном напрямую. `opacity` меньше единицы снова создаёт контекст.

Контекст создают, среди прочего: позиционированный элемент с `z-index` не `auto`, `fixed` и `sticky`, `opacity < 1`, `transform`, `filter`, `will-change`, `isolation: isolate`. Последнее — способ создать контекст намеренно.

Модальные диалоги и popover попадают в верхний слой (top layer) и от `z-index` не зависят — см. [модуль 02](../02-html-semantics/overview.ru.md).

## Контекст форматирования и float

Элемент с `float` выходит из потока, и родитель его высоту не учитывает.

```html
<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; }
  div { line-height: 20px; }
  .float { float: left; width: 50px; height: 60px; }
  #wrap2 { display: flow-root; }
</style>
<div id="wrap1"><div class="float"></div>text</div>
<div style="clear: both"></div>
<div id="wrap2"><div class="float"></div>text</div>
<script>
const r = s => document.querySelector(s).getBoundingClientRect();
console.log(`float parent heights: ${r('#wrap1').height} and ${r('#wrap2').height}`);
</script>
```

```text
float parent heights: 20 and 60
```

`flow-root` создаёт блочный контекст форматирования (block formatting context): он содержит свои `float`, не схлопывает отступы с детьми и не обтекает чужие `float`.

## Переполнение

| `overflow` | Что происходит с лишним |
|---|---|
| `visible` | выходит за коробку |
| `hidden` | обрезается, прокрутить можно только из скрипта |
| `clip` | обрезается без прокрутки |
| `auto` | прокрутка при необходимости |
| `scroll` | прокрутка всегда |

`hidden`, `auto` и `scroll` делают элемент областью прокрутки; `sticky` внутри такой области прилипает к ней, а не к окну.

## Логические свойства

`margin-inline`, `padding-block`, `inset-inline-start`, `inline-size` отсчитываются от направления письма. В арабской вёрстке начало строки справа, и стили не приходится переписывать.

## Размеры по содержимому

`min-content` — самое длинное неразрывное слово, `max-content` — всё в одну строку, `fit-content` — по содержимому, но не шире доступного. `min-width`, `max-width` и `aspect-ratio` ограничивают результат.

## Лучшие практики

- `border-box` для всех элементов.
- Не задавать высоту текстовым блокам.
- Немного уровней `z-index`, заданных переменными; `isolation: isolate` у компонентов.

## Частые ошибки

- ❌ Поднимать `z-index` до 999999, не найдя контекст-родителя.
- ❌ `overflow: hidden` у предка `sticky`-элемента.

## Связанные материалы

- [Рендеринг в браузере](../09-browser-rendering/overview.ru.md)

## Источники

- [MDN: Stacking context](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Positioned_layout/Stacking_context)
- [MDN: Block formatting context](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Display/Block_formatting_context)
