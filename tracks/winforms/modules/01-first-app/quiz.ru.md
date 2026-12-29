---
title: "Квиз: Первое приложение"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 01-first-app
part: 1
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Первое приложение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда возвращается `Application.Run(form)`?

- A) сразу после показа окна
- B) после закрытия формы

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что нужно, чтобы кнопка появилась на форме?

<details><summary>Ответ</summary>

Добавить её в `Controls`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что наступает раньше: `Load` или `Shown`?

<details><summary>Ответ</summary>

`Load`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что увидит пользователь, если обработчик выполняет `Thread.Sleep(5000)`?

<details><summary>Ответ</summary>

Замёрзшее окно на 5 секунд. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что выведет `IsHandleCreated` в конструкторе обычной формы?

<details><summary>Ответ</summary>

`False`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как не дать закрыть окно с несохранёнными данными?

<details><summary>Ответ</summary>

`e.Cancel = true` в `OnFormClosing`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Приложение должно жить, пока открыто любое из двух окон. Что использовать?

<details><summary>Ответ</summary>

`ApplicationContext`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает WinForms по умолчанию с исключением в обработчике?

<details><summary>Ответ</summary>

Показывает диалог с предложением продолжить. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какой режим DPI задаётся по умолчанию?

<details><summary>Ответ</summary>

`SystemAware`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Фоновый поток меняет `Label.Text` без отладчика. Что произойдёт?

<details><summary>Ответ</summary>

Скорее всего исключения не будет, но это гонка и возможные сбои. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что происходит при чтении свойства `Handle`?

<details><summary>Ключевые пункты ответа</summary>

- окно Windows создаётся немедленно, если его не было;
- приходит `HandleCreated`.

</details>
