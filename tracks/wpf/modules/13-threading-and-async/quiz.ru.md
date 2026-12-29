---
title: "Квиз: Потоки и async"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 13-threading-and-async
part: 2
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Потоки и async

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Откуда можно менять `TextBlock.Text`?

<details><summary>Ответ</summary>

Только из потока, создавшего элемент. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где продолжится код после `await` в обработчике?

<details><summary>Ответ</summary>

В UI-потоке. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает `ConfigureAwait(false)`?

<details><summary>Ответ</summary>

Не требует возврата в захваченный контекст. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какое исключение при отмене?

<details><summary>Ответ</summary>

`OperationCanceledException`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что использовать для долгого расчёта?

- A) `Task.Run`
- B) `Thread.Sleep`

<details><summary>Ответ</summary>

**A.** → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Таймер 50 мс, обработчик спит 400 мс. Сколько тиков за это время?

<details><summary>Ответ</summary>

Ноль. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Порядок `Background`, `Normal`, `Send`?

<details><summary>Ответ</summary>

`Send`, `Normal`, `Background`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему `work.Wait()` в обработчике зависает?

<details><summary>Ответ</summary>

Продолжение ждёт занятый UI-поток. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Где создавать `Progress<T>`?

<details><summary>Ответ</summary>

В UI-потоке. → [Базовая](basics.ru.md)

</details>

## 10. 🔴 Что захватывает `await` в WPF?

<details><summary>Ответ</summary>

`DispatcherSynchronizationContext`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как отменить предыдущий поиск при новом вводе?

<details><summary>Ключевые пункты ответа</summary>

- хранить `CancellationTokenSource`;
- отменять и создавать новый перед запросом;
- игнорировать `OperationCanceledException`.

</details>
