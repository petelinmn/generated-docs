---
title: "Квиз: 07 · Статус и события"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Статус и события

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Условие `Ready` осталось `False`, но сменилась причина. Что с `lastTransitionTime`?

- A) обновится
- B) не изменится
- C) станет пустым
- D) увеличится на интервал прохода

<details>
<summary>Ответ</summary>


**B.** Время связано со сменой `status`, а не `reason`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `metadata.generation` равно 5, `observedGeneration` — 4. Что это значит?

<details>
<summary>Ответ</summary>


Оператор ещё не обработал последнее изменение `spec`; статус относится к прежнему. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему статус записывают только при изменении?

<details>
<summary>Ответ</summary>


Запись порождает событие и новый проход: получится бесконечный цикл. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где искать историю сбоев за прошлую неделю?

<details>
<summary>Ответ</summary>


Не в событиях: они удаляются примерно через час. Нужны журналы или метрики. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как скрипту дождаться готовности магазина?

<details>
<summary>Ответ</summary>


`kubectl wait --for=condition=Ready teashop/main --timeout=…` и проверить код завершения. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Два контроллера пишут условия через `Patch` с `MergeFrom`. Что может пойти не так?

<details>
<summary>Ответ</summary>


Список заменяется целиком, и запись одного сотрёт условие другого. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вернуть, если в `spec` недопустимый образ?

<details>
<summary>Ответ</summary>


`reconcile.TerminalError(err)`, а причину записать в условие. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем ставить условие `Unknown` на первом проходе?

<details>
<summary>Ответ</summary>


Чтобы отличить «ещё не знаю» от «оператор не работает». → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 У оператора нет права создавать события. Что произойдёт с проходом?

<details>
<summary>Ответ</summary>


Он завершится как обычно: отправка асинхронна, событие потеряется. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему нельзя оставить `reason` пустой?

<details>
<summary>Ответ</summary>


Схема требует хотя бы один символ, и сервер отклонит запись статуса. → [Экспертная теория](expert.ru.md)


</details>
