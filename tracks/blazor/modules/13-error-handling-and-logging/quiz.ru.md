---
title: "Квиз: ошибки и логирование"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: ошибки и логирование

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что видит пользователь после необработанного исключения в кнопке при Interactive Server?

A. Страница перезагружается сама. B. Полоса ошибки, остальные кнопки не отвечают. C. Ничего не меняется.

<details><summary>Ответ</summary>

B. Circuit завершён, страница сама не перезагружается. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `Recover()`?

<details><summary>Ответ</summary>

Сбрасывает ошибку границы и снова показывает `ChildContent`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как правильно записать исключение в лог?

A. `LogError("Failed " + ex.Message)` B. `LogError(ex, "Failed for {Id}", id)` C. `LogError($"Failed {ex}")`

<details><summary>Ответ</summary>

B: сохраняются стек и структурные значения. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое `blazor-error-ui`?

<details><summary>Ответ</summary>

Уведомление о необработанной ошибке, а не её обработка. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Найдите ошибку: граница и кнопка с `@onclick="Fail"` написаны в одном компоненте, `Fail` бросает исключение.

<details><summary>Ответ</summary>

Обработчик принадлежит самому компоненту, граница его не ловит. Вынесите кнопку в дочерний компонент. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Таймер вызывает метод, который бросает исключение. Что нужно сделать?

<details><summary>Ответ</summary>

Поймать и передать в `DispatchExceptionAsync`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Граница в layout показывает ошибку и после перехода на другую страницу. Почему?

<details><summary>Ответ</summary>

Это тот же экземпляр; вызовите `Recover()` в `OnParametersSet`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что верно? (несколько) A. Исключение из `[JSInvokable]` завершает circuit. B. `async void` обходит обработку Blazor. C. Static SSR ошибки обрабатывает `UseExceptionHandler`.

<details><summary>Ответ</summary>

B и C. Для `[JSInvokable]` JavaScript получает отклонённый Promise. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что получит браузер в Development, если `DetailedErrors` не задан?

<details><summary>Ответ</summary>

Общий текст без типа и стека. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где посмотреть число открытых circuit-ов?

<details><summary>Ответ</summary>

Метрика `aspnetcore.components.circuit.active` измерителя `Microsoft.AspNetCore.Components.Server.Circuits`. → [Экспертная теория](expert.ru.md)

</details>
