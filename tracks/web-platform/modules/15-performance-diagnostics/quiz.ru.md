---
title: "Квиз: Диагностика производительности"
lang: ru
track: web-platform
kind: module
doc: quiz
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Квиз: Диагностика производительности

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какая вкладка покажет, кто занял поток?

- A) Network
- B) Performance
- C) Application
- D) Sources

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Порог долгой задачи?

<details><summary>Ответ</summary>

50 мс.

</details>

## 3. 🟢 Где смотреть неиспользуемый код?

<details><summary>Ответ</summary>

Coverage.

</details>

## 4. 🟢 Зачем мерить повторно после изменения?

<details><summary>Ответ</summary>

Чтобы убедиться, что стало лучше.

</details>

## 5. 🟡 Почему узлы, удалённые со страницы, остаются в памяти?

<details><summary>Ответ</summary>

На них есть ссылка.

</details>

## 6. 🟡 Выберите частые причины утечек

- [ ] A) неснятый обработчик на `window`
- [ ] B) локальная переменная в завершившейся функции
- [ ] C) кэш без предела
- [ ] D) таймер `setInterval` без остановки

<details><summary>Ответ</summary>

**A, C, D.**

</details>

## 7. 🟡 Что назовёт запись долгого кадра?

<details><summary>Ответ</summary>

Длительность, блокирующее время и сценарии с вызвавшей стороной и функцией.

</details>

## 8. 🟡 Найдите ошибку: один замер `console.time` до и после

<details><summary>Ответ</summary>

Разброс велик; нужны повторы и медиана.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что нужно для `measureUserAgentSpecificMemory`?

<details><summary>Ответ</summary>

Изоляция источника.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Приложение «толстеет» за день работы. План?

<details><summary>Ключевые пункты ответа</summary>

- воспроизвести повторяющимся действием;
- сравнить снимки кучи;
- по Retainers найти ссылку и убрать её;
- повторить замер.

</details>
