---
title: "Диагностика производительности: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Диагностика производительности: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Лабораторные замеры в CI

Фиксируют версию браузера, замедление и сеть, делают несколько прогонов, сравнивают медиану с бюджетом. Разброс на общих агентах велик, поэтому порог берут с запасом, а надёжнее всего сравнивать «до» и «после» на одной машине.

## Выборочное профилирование

Заголовок `Document-Policy: js-profiling` разрешает `Profiler` API собирать стеки у пользователей (Chromium). Включают для доли посещений.

## Память

`performance.measureUserAgentSpecificMemory()` требует изоляции источника (COOP и COEP). `performance.memory` нестандартно и грубо.

## Справочник

| Инструмент | Для чего |
|---|---|
| Performance | процессор, кадры |
| Performance monitor | живые счётчики |
| Memory: Heap snapshot | что в памяти |
| Allocation timeline | когда выделено и не освобождено |
| Rendering: Paint flashing | лишняя отрисовка |
| Coverage | неиспользуемый код |

## Подвохи

- Открытый DevTools сам удерживает объекты, выведенные в `console.log`.
- Расширения добавляют задачи в профиль.
- Детализация таймеров ограничена из соображений безопасности.
- Фоновая вкладка замедляет таймеры.
- Первый прогон включает компиляцию кода.

## Компромиссы и альтернативы

Профилировщик даёт подробности на одной машине; полевые записи — картину по всем, но беднее. Синтетический мониторинг ловит регрессии, но не видит реальных действий.

## Code review

Плохо:

```js
const seen = new Map();
export function showProduct(id, node) {
  seen.set(id, node);
  window.addEventListener('resize', () => resize(node));
}
```

Замечания: `Map` растёт без предела и держит узлы; на каждый вызов новый обработчик, и его нельзя снять.

Лучше:

```js
export function showProduct(node) {
  const observer = new ResizeObserver(() => resize(node));
  observer.observe(node);
  return () => observer.disconnect();
}
```

## Чек-лист code review

- Снимаются ли обработчики, таймеры, наблюдатели?
- Есть ли предел у кэшей?
- Нет ли работы дольше 50 мс в обработчике?
- Нет ли чтения раскладки в цикле с записью?
- Есть ли замер, подтверждающий ускорение?

## Вопросы с собеседований

**1. С чего начать, если страница тормозит?**

<details><summary>Ответ</summary>

Воспроизвести и измерить.

</details>

**2. Что такое долгая задача?**

<details><summary>Ответ</summary>

Задача главного потока дольше 50 мс.

</details>

**3. Как читать flame chart?**

<details><summary>Ответ</summary>

Ширина — время, вложенность — стек.

</details>

**4. Что такое утечка в языке со сборщиком?**

<details><summary>Ответ</summary>

Ненужный объект остаётся достижимым.

</details>

**5. Что такое detached node?**

<details><summary>Ответ</summary>

Узел вне документа, на который есть ссылка.

</details>

**6. `WeakMap` помогает?**

<details><summary>Ответ</summary>

Не удерживает ключ: запись исчезает вместе с ним.

</details>

**7. Чем помогает Web Worker?**

<details><summary>Ответ</summary>

Переносит вычисления из главного потока.

</details>

**8. Зачем замедлять процессор?**

<details><summary>Ответ</summary>

Чтобы приблизиться к устройствам пользователей.

</details>

**9. Как найти неиспользуемый код?**

<details><summary>Ответ</summary>

Coverage.

</details>

**10. Почему `console.log` может мешать замеру памяти?**

<details><summary>Ответ</summary>

Консоль держит ссылки на выведенные объекты.

</details>

**11. Что сообщает Long Animation Frames?**

<details><summary>Ответ</summary>

Долгие кадры и сценарии, занявшие их.

</details>

## Шпаргалка

- Отклик — Performance; память — два снимка и `Detached`.

## Связанные материалы

- [Изображения и медиа](../11-images-fonts-media/overview.ru.md)

## Источники

- [W3C: Long Animation Frames](https://w3c.github.io/long-animation-frames/)
- [MDN: measureUserAgentSpecificMemory](https://developer.mozilla.org/en-US/docs/Web/API/Performance/measureUserAgentSpecificMemory)
