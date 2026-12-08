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

## 1. 🟢 После `button.click()` проверка DOM падает: старое значение. Чего не хватает?

- A) Второго клика
- B) `await fixture.whenStable()`
- C) `TestBed.resetTestingModule()`
- D) `vi.restoreAllMocks()`

<details><summary>Ответ</summary>

**B.** Экран обновляется позже.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как подменить сервис в тесте?

- A) Изменить исходный класс
- B) Никак
- C) Провайдером в `configureTestingModule`
- D) Переписать импорт в файле

<details><summary>Ответ</summary>

**C.** Это и даёт DI.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Компонент сам объявляет `providers: [Clock]`, тест подменяет `Clock` на уровне модуля. Что получит компонент?

- A) Подмену
- B) Ошибку
- C) `null`
- D) Настоящий `Clock`

<details><summary>Ответ</summary>

**D.** Ближайший провайдер важнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Какой порядок провайдеров верен?

- A) `provideHttpClient()`, `provideHttpClientTesting()`
- B) `provideHttpClientTesting()`, `provideHttpClient()`
- C) Только `provideHttpClient()`
- D) Порядок не важен

<details><summary>Ответ</summary>

**A.** Тестовый заменяет backend.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Сервис с `effect`: когда эффект выполнится в тесте без компонента?

- A) После `expect`
- B) После `TestBed.tick()`
- C) Сразу в конструкторе
- D) Никогда

<details><summary>Ответ</summary>

**B.** Эффекты асинхронны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем проверять `setTimeout` на 3 секунды?

- A) `fakeAsync` без zone.js
- B) `TestBed.tick(3000)`
- C) `vi.useFakeTimers` и `advanceTimersByTime`
- D) Реальным ожиданием

<details><summary>Ответ</summary>

**C.** Быстро и детерминированно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Главная польза component harness:

- A) Тесты идут в браузере
- B) Не нужен `TestBed`
- C) Автогенерация проверок
- D) Разметку знает только harness

<details><summary>Ответ</summary>

**D.** Меняется разметка — меняется один класс.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что нельзя надёжно проверить в jsdom?

- A) Размеры и расположение элементов
- B) Текст в DOM
- C) Атрибуты
- D) Вызовы выходов

<details><summary>Ответ</summary>

**A.** Нет движка вёрстки.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как увидеть состояние `@loading` блока `defer`?

- A) Вызвать `detectChanges` дважды
- B) Отрендерить вручную через `getDeferBlocks`
- C) Прокрутить окно jsdom
- D) Подождать секунду

<details><summary>Ответ</summary>

**B.** Поведение `Manual`.
→ [Экспертная теория](expert.ru.md)

</details>
