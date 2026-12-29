---
title: "Квиз: Архитектура приложения"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Архитектура приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где собирается граф объектов?

<details><summary>Ответ</summary>

В корне композиции (`App`). → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что убрать из `App.xaml` при DI?

<details><summary>Ответ</summary>

`StartupUri`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как называется команда из метода `LoadAsync` с `[RelayCommand]`?

<details><summary>Ответ</summary>

`LoadCommand`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `[NotifyCanExecuteChangedFor]`?

<details><summary>Ответ</summary>

Перепроверяет команду при смене свойства. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Как view model получает репозиторий?

<details><summary>Ответ</summary>

Через конструктор. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Удерживает ли `WeakReferenceMessenger` получателя?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какое время жизни у диалогового окна?

<details><summary>Ответ</summary>

`Transient`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 В каком потоке выполняется получатель сообщения?

<details><summary>Ответ</summary>

В потоке отправителя. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что будет без `try/catch` при ошибке в `async void OnStartup`?

<details><summary>Ответ</summary>

Приложение упадёт, окна нет. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что получит поздно созданный получатель?

<details><summary>Ответ</summary>

Ничего из прошлых сообщений. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как открыть экран из view model, не зная о видах?

<details><summary>Ключевые пункты ответа</summary>

- сервис навигации задаёт «текущую view model»;
- вид выбирает неявный `DataTemplate`.

</details>
