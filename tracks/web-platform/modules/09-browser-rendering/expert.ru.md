---
title: "Рендеринг в браузере: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Рендеринг в браузере: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Процессы и потоки

Chromium разделяет процесс браузера, процессы отрисовки (по сайтам), сетевой и графический. Внутри процесса отрисовки: главный поток, поток композиции, потоки растеризации и воркеры. Отсюда: бесконечный цикл вешает вкладку, но не браузер.

## Кадр изнутри

Ввод → обработчики → `requestAnimationFrame` → стиль → раскладка → `ResizeObserver` → отрисовка → передача композитору. Браузер может пропустить кадр, если вкладка скрыта: в фоне `requestAnimationFrame` не вызывается, а таймеры замедляются.

## Что вызывает принудительный пересчёт

`offset*`, `client*`, `scroll*`, `getBoundingClientRect()`, `getComputedStyle()` для зависящих от раскладки свойств, `innerText`, `focus()`, `scrollIntoView()`.

## Инвалидация стилей

Изменение класса у корня может пересчитать тысячи элементов. Дорогие селекторы — те, что заставляют проверять много узлов; на практике важнее количество затронутых элементов.

## Подвохи

- `innerText` учитывает стили и вызывает раскладку, `textContent` — нет.
- Чтобы начать переход из только что созданного состояния, нужен вычисленный стиль — см. [анимации](../12-animations/overview.ru.md).
- Изменения в одной задаче пользователь не видит по отдельности.
- Два `rAF` подряд — приём «после отрисовки», но не гарантия.

## Компромиссы и альтернативы

Виртуализация уменьшает DOM, но ломает поиск по странице и программы чтения; `content-visibility` сохраняет узлы. Canvas рисует быстро тысячи объектов, но теряет доступность.

## Code review

Плохо:

```js
window.addEventListener('scroll', () => {
  document.querySelectorAll('.card').forEach(c => {
    if (c.getBoundingClientRect().top < innerHeight) c.style.marginTop = '0px';
  });
});
```

Замечания: чтение и запись вперемешку на каждое событие; перебор всех карточек; свойство вызывает раскладку.

Лучше:

```js
const observer = new IntersectionObserver(entries => {
  for (const e of entries) if (e.isIntersecting) { e.target.classList.add('visible'); observer.unobserve(e.target); }
});
document.querySelectorAll('.card').forEach(c => observer.observe(c));
```

## Чек-лист code review

- Нет ли чтения раскладки в цикле с записью?
- Анимируются ли `transform` и `opacity`?
- Делится ли долгая работа?
- Используются ли наблюдатели вместо `scroll`?
- Есть ли замеры до и после?

## Вопросы с собеседований

**1. Этапы конвейера?**

<details><summary>Ответ</summary>

Стиль, раскладка, отрисовка, композиция.

</details>

**2. Reflow против repaint?**

<details><summary>Ответ</summary>

Пересчёт геометрии против перерисовки пикселей.

</details>

**3. Что такое layout thrashing?**

<details><summary>Ответ</summary>

Чередование записи и чтения с принудительной раскладкой.

</details>

**4. Почему `transform` дешевле?**

<details><summary>Ответ</summary>

Нужна только композиция.

</details>

**5. Что такое длинная задача?**

<details><summary>Ответ</summary>

Дольше 50 мс.

</details>

**6. Где выполняется `requestAnimationFrame`?**

<details><summary>Ответ</summary>

Перед стилем и раскладкой очередного кадра.

</details>

**7. Почему не `Promise` для уступки?**

<details><summary>Ответ</summary>

Микрозадачи не пропускают кадр.

</details>

**8. Что делает `content-visibility: auto`?**

<details><summary>Ответ</summary>

Пропускает работу для невидимого.

</details>

**9. Зачем Web Worker?**

<details><summary>Ответ</summary>

Считать вне главного потока.

</details>

**10. Чем вреден `will-change` везде?**

<details><summary>Ответ</summary>

Память под слои.

</details>

**11. `innerText` против `textContent`?**

<details><summary>Ответ</summary>

Первый зависит от раскладки.

</details>

## Шпаргалка

- Читай, потом пиши.
- Двигай `transform`.
- Задачи короче 50 мс.

## Связанные материалы

- [Диагностика производительности](../15-performance-diagnostics/overview.ru.md)

## Источники

- [Chrome: RenderingNG architecture](https://developer.chrome.com/docs/chromium/renderingng-architecture)
- [MDN: Scheduler.yield](https://developer.mozilla.org/en-US/docs/Web/API/Scheduler/yield)
