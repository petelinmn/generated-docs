---
title: "Квиз: Тестирование"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что тестировать в первую очередь?

<details><summary>Ответ</summary>

View model. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 В каком потоке создавать элементы WPF?

<details><summary>Ответ</summary>

STA. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Нужно ли окно для проверки привязок `UserControl`?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как получить элемент по `x:Name` из тестового проекта?

<details><summary>Ответ</summary>

`FindName`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как дать отработать очереди?

<details><summary>Ответ</summary>

`Dispatcher.Invoke` с низким приоритетом. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что ловит слушатель `DataBindingSource`?

<details><summary>Ответ</summary>

Сообщения об ошибках привязки. → [Базовая](basics.ru.md)

</details>

## 7. 🟡 Как проверить ширину после компоновки без окна?

<details><summary>Ответ</summary>

`Measure`, `Arrange`, `ActualWidth`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Почему view model не должна вызывать `MessageBox`?

<details><summary>Ответ</summary>

Тест зависнет на модальном окне. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 По какому свойству UI-тест ищет элемент?

<details><summary>Ответ</summary>

`AutomationId`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Сколько `Application` можно создать за процесс?

<details><summary>Ответ</summary>

Один. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как выполнить async-тело в STA?

<details><summary>Ключевые пункты ответа</summary>

- установить `DispatcherSynchronizationContext`;
- запустить `Dispatcher.Run`;
- по завершении задачи вызвать `InvokeShutdown`.

</details>
