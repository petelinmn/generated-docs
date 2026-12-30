---
title: "Анимации и переходы: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Анимации и переходы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Место в каскаде

Значения анимаций сильнее обычных объявлений, но слабее `!important`. Переходы сильнее всего, включая `!important`: пока переход идёт, действует промежуточное значение.

## Интерполяция

Числа, длины и цвета интерполируются; `display`, `font-family` переключаются скачком. `height: auto` не интерполируется без `interpolate-size: allow-keywords`; приём с `grid-template-rows: 0fr → 1fr` работает шире.

## Композитор

`transform` и `opacity` могут выполняться вне главного потока и не замирают при долгой задаче. Анимация из `requestAnimationFrame` замирает.

## Справочник

| Свойство | Значения |
|---|---|
| `transition-behavior` | `normal`, `allow-discrete` |
| `animation-direction` | `normal`, `reverse`, `alternate`, `alternate-reverse` |
| `animation-fill-mode` | `none`, `forwards`, `backwards`, `both` |
| `animation-play-state` | `running`, `paused` |
| `animation-composition` | `replace`, `add`, `accumulate` |

| Объект `Animation` | Назначение |
|---|---|
| `play/pause/reverse/cancel/finish` | управление |
| `currentTime`, `playbackRate` | время и скорость |
| `finished`, `ready` | промисы |

## Подвохи

- `finished` отклоняется при `cancel()`.
- Анимации в фоновой вкладке не продвигают `requestAnimationFrame`.
- `transform` на строчном элементе не действует.
- Повторный запуск той же CSS-анимации требует снять класс и заставить пересчитать стиль — или использовать `animate()`.
- Мигание чаще трёх раз в секунду опасно.

## Компромиссы и альтернативы

CSS проще и декларативнее; WAAPI даёт управление; библиотеки добавляют физику и оркестровку ценой веса. Видео и Lottie подходят для сложной графики.

## Code review

Плохо:

```css
.panel { transition: all 1s; left: -300px; }
.panel.open { left: 0; }
```

```js
panel.classList.add('open');
setTimeout(() => panel.querySelector('input').focus(), 1000);
```

Замечания: `all`; анимация `left`; секунда слишком долго; задержка фокуса зашита числом; нет учёта настройки движения.

Лучше:

```css
.panel { transform: translateX(-100%); transition: transform 200ms ease-out; }
.panel.open { transform: none; }
@media (prefers-reduced-motion: reduce) { .panel { transition: none; } }
```

```js
panel.classList.add('open');
Promise.allSettled(panel.getAnimations().map(a => a.finished)).then(() => panel.querySelector('input').focus());
```

## Чек-лист code review

- Анимируются ли `transform`/`opacity`?
- Перечислены ли свойства?
- Как код узнаёт о конце?
- Учтено ли `reduced-motion`?
- Не блокирует ли анимация действия пользователя?

## Вопросы с собеседований

**1. `transition` против `animation`?**

<details><summary>Ответ</summary>

Реакция на изменение против заранее описанных кадров.

</details>

**2. Какие свойства дешёвые?**

<details><summary>Ответ</summary>

`transform`, `opacity`.

</details>

**3. Почему переход не запускается для нового элемента?**

<details><summary>Ответ</summary>

Нет начального вычисленного состояния.

</details>

**4. Как дождаться конца?**

<details><summary>Ответ</summary>

`animation.finished` или событие.

</details>

**5. Что делает `fill-mode: forwards`?**

<details><summary>Ответ</summary>

Оставляет конечный кадр.

</details>

**6. Что сильнее: анимация или `!important`?**

<details><summary>Ответ</summary>

`!important`.

</details>

**7. Почему `height: auto` трудно анимировать?**

<details><summary>Ответ</summary>

Ключевое слово не интерполируется.

</details>

**8. Зачем `allow-discrete`?**

<details><summary>Ответ</summary>

Переход для дискретных свойств вроде `display`.

</details>

**9. Что такое View Transitions?**

<details><summary>Ответ</summary>

Плавная смена состояний DOM по снимкам.

</details>

**10. Как уважать настройку движения?**

<details><summary>Ответ</summary>

`prefers-reduced-motion`.

</details>

**11. Что происходит с CSS-анимацией при занятом потоке?**

<details><summary>Ответ</summary>

`transform`/`opacity` обычно продолжаются на композиторе.

</details>

## Шпаргалка

- Отклик: `transition: transform 150ms ease-out`.
- Конец: `animation.finished`.

## Связанные материалы

- [Core Web Vitals](../14-web-vitals/overview.ru.md)

## Источники

- [CSS Transitions](https://www.w3.org/TR/css-transitions-1/)
- [Web Animations](https://www.w3.org/TR/web-animations-1/)
