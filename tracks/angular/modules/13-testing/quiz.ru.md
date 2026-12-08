---
title: "Квиз: 13 · Тестирование"
lang: ru
track: angular
kind: module
doc: quiz
slug: 13-testing
part: 2
tags: [angular, testing, testbed, vitest]
versions: "Angular 22.3; Angular CDK 22; Vitest 5.1"
status: draft
updated: 2026-12-08
---

# Квиз: 13 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Раннер тестов в новом проекте Angular 22:

- A) Mocha
- B) Vitest
- C) Karma
- D) Jest

<details><summary>Ответ</summary>

**B.** По умолчанию в `ng test`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 После `button.click()` проверка DOM падает: старое значение. Чего не хватает?

- A) `vi.restoreAllMocks()`
- B) Второго клика
- C) `await fixture.whenStable()`
- D) `TestBed.resetTestingModule()`

<details><summary>Ответ</summary>

**C.** Экран обновляется позже.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как подменить сервис в тесте?

- A) Переписать импорт в файле
- B) Изменить исходный класс
- C) Никак
- D) Провайдером в `configureTestingModule`

<details><summary>Ответ</summary>

**D.** Это и даёт DI.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Компонент сам объявляет `providers: [Clock]`, тест подменяет `Clock` на уровне модуля. Что получит компонент?

- A) Настоящий `Clock`
- B) Подмену
- C) Ошибку
- D) `null`

<details><summary>Ответ</summary>

**A.** Ближайший провайдер важнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой порядок провайдеров верен?

- A) Порядок не важен
- B) `provideHttpClient()`, `provideHttpClientTesting()`
- C) `provideHttpClientTesting()`, `provideHttpClient()`
- D) Только `provideHttpClient()`

<details><summary>Ответ</summary>

**B.** Тестовый заменяет backend.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сервис с `effect`: когда эффект выполнится в тесте без компонента?

- A) Никогда
- B) После `expect`
- C) После `TestBed.tick()`
- D) Сразу в конструкторе

<details><summary>Ответ</summary>

**C.** Эффекты асинхронны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем проверять `setTimeout` на 3 секунды?

- A) Реальным ожиданием
- B) `fakeAsync` без zone.js
- C) `TestBed.tick(3000)`
- D) `vi.useFakeTimers` и `advanceTimersByTime`

<details><summary>Ответ</summary>

**D.** Быстро и детерминированно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Главная польза component harness:

- A) Разметку знает только harness
- B) Тесты идут в браузере
- C) Не нужен `TestBed`
- D) Автогенерация проверок

<details><summary>Ответ</summary>

**A.** Меняется разметка — меняется один класс.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что нельзя надёжно проверить в jsdom?

- A) Вызовы выходов
- B) Размеры и расположение элементов
- C) Текст в DOM
- D) Атрибуты

<details><summary>Ответ</summary>

**B.** Нет движка вёрстки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как увидеть состояние `@loading` блока `defer`?

- A) Подождать секунду
- B) Вызвать `detectChanges` дважды
- C) Отрендерить вручную через `getDeferBlocks`
- D) Прокрутить окно jsdom

<details><summary>Ответ</summary>

**C.** Поведение `Manual`.
→ [Экспертная теория](expert.ru.md)

</details>
