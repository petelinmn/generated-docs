---
title: "Vue"
lang: ru
track: vue
kind: track
doc: overview
slug: vue
tags: [vue, javascript, typescript, frontend, reactivity]
versions: "Vue 3.5, Vite, Pinia, Vue Router"
default_level: 4
status: draft
updated: 2026-12-31
---

# Vue

🌐 **Русский** · [English](overview.en.md)

## Коротко

Vue — фреймворк пользовательских интерфейсов на [JavaScript](../javascript/overview.ru.md) и [TypeScript](../typescript/overview.ru.md): шаблоны, компоненты и реактивное состояние. Трек использует Composition API и однофайловые компоненты. Версия 3.6 с режимом Vapor на конец 2026 года ещё в статусе release candidate.

**Пререквизиты:** JavaScript и основы TypeScript, HTML и CSS.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — витрина и корзина интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Среда | Node.js LTS |
| Проект | `npm create vue@latest`, Vite |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первое приложение](modules/01-first-app/overview.ru.md) — проект, однофайловый компонент, шаблон
- [02 · Реактивность](modules/02-reactivity/overview.ru.md) — `ref`, `reactive`, `computed`, наблюдатели
- [03 · Шаблоны](modules/03-templates/overview.ru.md) — директивы, списки и `key`, события, классы и стили
- [04 · Компоненты](modules/04-components/overview.ru.md) — props, события, слоты, `v-model`
- [05 · Жизненный цикл и composables](modules/05-lifecycle-and-composables/overview.ru.md) — хуки, ссылки на элементы, повторное использование логики

### Часть 2. Продвинутые темы

- [06 · Формы](modules/06-forms/overview.ru.md) — привязка, проверка ввода, свои поля
- [07 · Маршрутизация](modules/07-routing/overview.ru.md) — Vue Router, параметры, охранники, ленивая загрузка
- [08 · Общее состояние](modules/08-state/overview.ru.md) — `provide` и `inject`, Pinia
- [09 · Данные с сервера](modules/09-data-and-async/overview.ru.md) — запросы, состояния загрузки и ошибки, отмена
- [10 · TypeScript](modules/10-typescript/overview.ru.md) — типы props и событий, обобщённые компоненты
- [11 · Тестирование](modules/11-testing/overview.ru.md) — Vitest, Vue Test Utils, сквозные тесты

### Часть 3. Темы для опытных

- [12 · Устройство реактивности](modules/12-reactivity-internals/overview.ru.md) — proxy, отслеживание зависимостей, планировщик
- [13 · Рендеринг и производительность](modules/13-rendering-and-performance/overview.ru.md) — виртуальный DOM, компилятор шаблонов, Vapor Mode
- [14 · SSR и Nuxt](modules/14-ssr-and-nuxt/overview.ru.md) — серверный рендеринг, гидратация, Nuxt
- [15 · Архитектура и безопасность](modules/15-architecture-and-security/overview.ru.md) — структура большого приложения, XSS, поставка

## Связанные треки

- [JavaScript](../javascript/overview.ru.md)
- [TypeScript](../typescript/overview.ru.md)
- [React](../react/overview.ru.md)
- [Angular](../angular/overview.ru.md)

## Источники

- [Vue: Introduction](https://vuejs.org/guide/introduction.html)
- [Reactivity in Depth](https://vuejs.org/guide/extras/reactivity-in-depth.html)
