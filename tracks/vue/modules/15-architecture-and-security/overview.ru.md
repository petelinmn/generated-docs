---
title: "15 · Архитектура и безопасность"
lang: ru
track: vue
kind: module
doc: overview
slug: 15-architecture-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [vue, architecture, security, xss, csp, deployment, code-review]
versions: "Vue 3.5; Vite 8; DOMPurify 3"
status: draft
updated: 2027-01-01
---

# 15 · Архитектура и безопасность

🌐 **Русский** · [English](overview.en.md)

> Делите приложение по областям магазина, а не по видам файлов. Не доверяйте ничему, что пришло снаружи.

## Коротко

Модуль о большом приложении: как разложить код, обработать сбои, не пустить чужой скрипт и выложить сборку.

## Ключевые идеи

- Папка области содержит всё своё и открывает наружу только `index.ts`.
- Правила — в обычных функциях, без Vue.
- `{{ }}` экранирует текст; `v-html`, адреса ссылок и шаблоны из данных — нет.
- Всё, что попало в сборку, видно каждому: секретов там быть не может.
- Права проверяет сервер.

## Минимальный пример

```vue
<script setup lang="ts">
const review = '<img src=x onerror="alert(1)"> Good tea'
</script>

<template><p>{{ review }}</p></template>
```

```text
<p>&lt;img src=x onerror="alert(1)"&gt; Good tea</p>
```

## Когда использовать и когда нет

| Приложение | Устройство |
|---|---|
| несколько экранов | `components`, `composables`, `pages` |
| десятки экранов, команда | папки по областям |
| несколько команд и продуктов | отдельные пакеты в одном репозитории |
| независимый выпуск частей | микрофронтенды — только при явной нужде |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | папки по областям, слои, что Vue экранирует, а что нет |
| [2. Продвинутая теория](advanced.ru.md) | работа с API, ошибки, `v-html` и ссылки, сборка и выкладка |
| [3. Экспертная теория](expert.ru.md) | границы модулей, CSP, токены, обновления, три разбора кода, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn vue 15-architecture-and-security level 5` |
| 6. Тесты | пока не создан — `/learn vue 15-architecture-and-security level 6` |

## Связанные материалы

- [08 · Общее состояние](../08-state/overview.ru.md)
- [React: архитектура](../../../react/modules/16-architecture/overview.ru.md)
- [React: безопасность](../../../react/modules/15-security/overview.ru.md)
- [Веб-платформа: безопасность браузера](../../../web-platform/modules/17-browser-security/overview.ru.md)
